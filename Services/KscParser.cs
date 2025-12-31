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
    /// 语言标识白名单（跳过但不识别为角色）
    /// </summary>
    private static readonly HashSet<string> LanguagePrefixes = new()
    {
        "中", "英", "粤", "日", "韩", "法", "西", "德", "俄", "泰", "越", "印", "意", "葡"
    };

    /// <summary>
    /// 预设角色关键词（无需冒号也能识别为角色）
    /// </summary>
    private static readonly HashSet<string> RoleKeywords = new()
    {
        "男", "女", "合", "男声", "女声", "合唱", "男1", "男2", "女1", "女2", "男士", "女士"
    };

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

        // 固定延迟：所有歌词时间加 5 秒（5000ms）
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
        string? role = null;  // 角色名（如果识别到）

        foreach (Match wordMatch in wordMatches)
        {
            var text = wordMatch.Groups[1].Value;

            // 检查第一个方括号是否是前缀（语言/角色标识）
            if (wordIndex == 0)
            {
                var (isPrefix, roleName) = CheckFirstBracket(text);
                if (isPrefix)
                {
                    role = roleName;  // 可能是角色名，也可能是 null（语言标识）
                    // 跳过前缀，消耗第一个 duration (通常是 0)
                    if (wordIndex < rawDurations.Length)
                    {
                        currentOffset += rawDurations[wordIndex] * scaleFactor;
                    }
                    wordIndex++;
                    continue;
                }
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
            Role = role  // 角色名（如果识别到）；语言标识则为 null
        };
    }

    /// <summary>
    /// 检查第一个方括号内容的类型
    /// </summary>
    /// <param name="text">方括号内的文本</param>
    /// <returns>(IsPrefix, RoleName) - IsPrefix 表示是否跳过这个方括号，RoleName 为角色名（如果识别到角色）</returns>
    /// <remarks>
    /// 识别优先级：
    /// 1. 有冒号 [xxx:] 或 [xxx：] → 明确是角色，去掉冒号作为角色名
    /// 2. 预设角色关键词 [男]/[女]/[合] → 角色
    /// 3. 语言白名单 [中]/[英]/[日] → 语言标识，不是角色
    /// 4. 多字内容 [周杰伦]/[MC小明] → 角色（动态分配）
    /// 5. 单字且不在任何列表 → 当作歌词内容
    /// </remarks>
    private static (bool IsPrefix, string? RoleName) CheckFirstBracket(string text)
    {
        // 1. 有冒号 → 明确是角色
        if (text.EndsWith(":") || text.EndsWith("："))
        {
            var roleName = text.TrimEnd(':', '：');
            return (true, roleName);
        }

        // 2. 预设角色关键词 → 角色
        if (RoleKeywords.Contains(text))
        {
            return (true, text);
        }

        // 3. 语言白名单 → 不是角色，但需要跳过
        if (LanguagePrefixes.Contains(text))
        {
            return (true, null);
        }

        // 4. 多字内容 → 当作角色（动态分配）
        if (text.Length > 1)
        {
            return (true, text);
        }

        // 5. 单字且不在任何列表 → 当作歌词内容
        return (false, null);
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
