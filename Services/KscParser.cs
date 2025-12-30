using KaraokeLyricsControl.Models;
using System.IO;
using System.Text.RegularExpressions;

namespace KaraokeLyricsControl.Services;

/// <summary>
/// KSC 歌词解析服务（酷我/派对歌词格式）
/// 格式: karaoke.add('开始时间', '结束时间', '[语言][字1][字2]...', '持续时间列表')
/// </summary>
public static class KscParser
{
    /// <summary>
    /// 歌词行正则：karaoke.add('00:09.526', '00:17.351', '[中][不][知][道]...', '0,145,145...')
    /// </summary>
    private static readonly Regex LineRegex = new(
        @"karaoke\.add\('(\d{2}:\d{2}\.\d{3})',\s*'(\d{2}:\d{2}\.\d{3})',\s*'([^']+)',\s*'([^']+)'\)",
        RegexOptions.Compiled);

    /// <summary>
    /// 逐字正则：[字] 或 [字带空格 ]
    /// </summary>
    private static readonly Regex WordRegex = new(@"\[([^\]]+)\]", RegexOptions.Compiled);

    /// <summary>
    /// 语言前缀：[中] [英] [粤] 等
    /// </summary>
    private static readonly HashSet<string> LanguagePrefixes = new() { "中", "英", "粤", "日", "韩", "法" };

    /// <summary>
    /// 解析 KSC 文件
    /// </summary>
    public static (KrcMetadata Metadata, List<LyricLine> Lines) ParseFile(string filePath)
    {
        var content = File.ReadAllText(filePath);
        return Parse(content);
    }

    /// <summary>
    /// 解析 KSC 内容
    /// </summary>
    public static (KrcMetadata Metadata, List<LyricLine> Lines) Parse(string content)
    {
        var metadata = new KrcMetadata();
        var lines = new List<LyricLine>();

        // 解析 TimeOffset
        var offsetMatch = Regex.Match(content, @"karaoke\.TimeOffset\s*:=\s*(\d+)");
        if (offsetMatch.Success)
        {
            metadata.Offset = int.Parse(offsetMatch.Groups[1].Value);
        }

        // // 固定延迟：所有歌词时间加 5 秒（5000ms）
        // const int FIXED_DELAY_MS = 5000;
        // metadata.Offset += FIXED_DELAY_MS;

        // 解析每行歌词
        var matches = LineRegex.Matches(content);
        foreach (Match match in matches)
        {
            var line = ParseLine(match, metadata.Offset);
            if (line != null)
            {
                lines.Add(line);
            }
        }

        // 计算总时长
        if (lines.Count > 0)
        {
            metadata.Total = lines.Max(l => l.EndTimeMs);
        }

        return (metadata, lines);
    }

    private static LyricLine? ParseLine(Match match, int offset)
    {
        var startTimeStr = match.Groups[1].Value;  // 00:09.526
        var endTimeStr = match.Groups[2].Value;    // 00:17.351
        var wordsStr = match.Groups[3].Value;       // [中][不][知][道]...
        var durationsStr = match.Groups[4].Value;   // 0,145,145...

        var startMs = ParseTime(startTimeStr) + offset;
        var endMs = ParseTime(endTimeStr) + offset;
        var lineDurationMs = endMs - startMs;  // 行的实际时长

        // 解析逐字
        var wordMatches = WordRegex.Matches(wordsStr);
        var rawDurations = durationsStr.Split(',').Select(s => int.TryParse(s.Trim(), out var v) ? v : 0).ToArray();

        // 计算 duration 总和（用于缩放）
        var durationSum = rawDurations.Sum();

        // 计算缩放因子：实际时长 / duration总和
        // 如果 durationSum 为 0，则使用 1.0 避免除零
        var scaleFactor = durationSum > 0 ? (double)lineDurationMs / durationSum : 1.0;

        var words = new List<LyricWord>();
        var fullText = new System.Text.StringBuilder();
        double currentOffset = 0;  // 使用 double 以保持精度
        int wordIndex = 0;
        string? language = null;

        foreach (Match wordMatch in wordMatches)
        {
            var text = wordMatch.Groups[1].Value;

            // 检查是否是语言/角色标识
            if (wordIndex == 0 && IsRolePrefix(text))
            {
                language = text;
                // 跳过角色标识，消耗第一个 duration (通常是 0)
                if (wordIndex < rawDurations.Length)
                {
                    currentOffset += rawDurations[wordIndex] * scaleFactor;
                }
                wordIndex++;
                continue;
            }

            // 获取原始持续时间并缩放
            int rawDuration = wordIndex < rawDurations.Length ? rawDurations[wordIndex] : 100;
            int scaledDuration = (int)Math.Round(rawDuration * scaleFactor);

            var word = new LyricWord
            {
                Text = text,
                OffsetMs = (int)Math.Round(currentOffset),
                DurationMs = scaledDuration,
                AbsoluteStartMs = startMs + (int)Math.Round(currentOffset)
            };

            words.Add(word);
            fullText.Append(text);
            currentOffset += rawDuration * scaleFactor;
            wordIndex++;
        }

        if (words.Count == 0)
            return null;

        return new LyricLine
        {
            StartTimeMs = startMs,
            DurationMs = lineDurationMs,
            Words = words,
            FullText = fullText.ToString(),
            RawText = wordsStr,
            Role = language // 用语言作为"角色"以便区分颜色
        };
    }

    /// <summary>
    /// 检查是否是角色/语言前缀
    /// </summary>
    private static bool IsRolePrefix(string text)
    {
        // 单字语言标识
        if (LanguagePrefixes.Contains(text))
            return true;

        // 角色标识，如 "男：" "女：" 等
        if (text.EndsWith("：") || text.EndsWith(":"))
            return true;

        return false;
    }

    /// <summary>
    /// 解析时间 "00:09.526" → 毫秒
    /// </summary>
    private static int ParseTime(string timeStr)
    {
        var parts = timeStr.Split(':');
        if (parts.Length != 2)
            return 0;

        var minutes = int.Parse(parts[0]);
        var secondsParts = parts[1].Split('.');
        var seconds = int.Parse(secondsParts[0]);
        var milliseconds = secondsParts.Length > 1 ? int.Parse(secondsParts[1]) : 0;

        return (minutes * 60 + seconds) * 1000 + milliseconds;
    }
}
