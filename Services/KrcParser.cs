using KaraokeLyricsControl.Models;
using System.Text.RegularExpressions;

namespace KaraokeLyricsControl.Services;

/// <summary>
/// KRC 歌词解析服务
/// </summary>
public static class KrcParser
{
    /// <summary>元数据正则：[key:value]</summary>
    private static readonly Regex MetadataRegex = new(@"^\[(\w+):(.+)\]$", RegexOptions.Compiled);

    /// <summary>歌词行正则：[startMs,durationMs]content</summary>
    private static readonly Regex LyricLineRegex = new(@"^\[(\d+),(\d+)\](.+)$", RegexOptions.Compiled);

    /// <summary>逐字正则：<offsetMs,durationMs,0>text</summary>
    private static readonly Regex WordRegex = new(@"<(\d+),(\d+),\d+>([^<]+)", RegexOptions.Compiled);

    /// <summary>角色前缀正则：M: F: D: 等</summary>
    private static readonly Regex RolePrefixRegex = new(@"^([A-Z]+):$", RegexOptions.Compiled);

    /// <summary>
    /// 解析 KRC 歌词内容
    /// </summary>
    /// <param name="krcContent">解密后的 KRC 文本</param>
    /// <returns>元数据和歌词行列表</returns>
    public static (KrcMetadata Metadata, List<LyricLine> Lines) Parse(string krcContent)
    {
        var metadata = new KrcMetadata();
        var lines = new List<LyricLine>();

        var textLines = krcContent.Split(new[] { "\r\n", "\n" }, StringSplitOptions.RemoveEmptyEntries);

        foreach (var line in textLines)
        {
            var trimmed = line.Trim();
            if (string.IsNullOrEmpty(trimmed))
                continue;

            // 尝试解析元数据
            var metaMatch = MetadataRegex.Match(trimmed);
            if (metaMatch.Success)
            {
                var key = metaMatch.Groups[1].Value.ToLower();
                var value = metaMatch.Groups[2].Value;
                ParseMetadata(metadata, key, value);
                continue;
            }

            // 尝试解析歌词行
            var lyricMatch = LyricLineRegex.Match(trimmed);
            if (lyricMatch.Success)
            {
                var lyricLine = ParseLyricLine(lyricMatch);
                if (lyricLine != null)
                    lines.Add(lyricLine);
            }
        }

        return (metadata, lines);
    }

    /// <summary>
    /// 从文件解析
    /// </summary>
    public static (KrcMetadata Metadata, List<LyricLine> Lines) ParseFile(string filePath)
    {
        var content = KrcDecryptor.DecryptFile(filePath);
        return Parse(content);
    }

    /// <summary>
    /// 解析元数据
    /// </summary>
    private static void ParseMetadata(KrcMetadata metadata, string key, string value)
    {
        switch (key)
        {
            case "id":
                metadata.Id = value;
                break;
            case "ar":
                metadata.Artist = value;
                break;
            case "ti":
                metadata.Title = value;
                break;
            case "total":
                if (int.TryParse(value, out var total))
                    metadata.Total = total;
                break;
            case "offset":
                if (int.TryParse(value, out var offset))
                    metadata.Offset = offset;
                break;
            case "by":
                metadata.By = value;
                break;
        }
    }

    /// <summary>
    /// 解析歌词行
    /// </summary>
    private static LyricLine? ParseLyricLine(Match match)
    {
        if (!int.TryParse(match.Groups[1].Value, out var startMs))
            return null;
        if (!int.TryParse(match.Groups[2].Value, out var durationMs))
            return null;

        var content = match.Groups[3].Value;
        var line = new LyricLine
        {
            StartTimeMs = startMs,
            DurationMs = durationMs,
            RawText = content
        };

        // 解析逐字
        var wordMatches = WordRegex.Matches(content);
        var fullTextBuilder = new System.Text.StringBuilder();
        string? detectedRole = null;
        bool isFirstWord = true;

        foreach (Match wordMatch in wordMatches)
        {
            if (!int.TryParse(wordMatch.Groups[1].Value, out var offsetMs))
                continue;
            if (!int.TryParse(wordMatch.Groups[2].Value, out var wordDurationMs))
                continue;

            var text = wordMatch.Groups[3].Value;

            // 检测角色前缀（仅第一个字）
            if (isFirstWord)
            {
                var roleMatch = RolePrefixRegex.Match(text);
                if (roleMatch.Success)
                {
                    detectedRole = roleMatch.Groups[1].Value;
                    isFirstWord = false;
                    continue; // 跳过角色前缀，不加入歌词
                }
                isFirstWord = false;
            }

            var word = new LyricWord
            {
                Text = text,
                OffsetMs = offsetMs,
                DurationMs = wordDurationMs,
                AbsoluteStartMs = startMs + offsetMs
            };

            line.Words.Add(word);
            fullTextBuilder.Append(text);
        }

        line.Role = detectedRole;
        line.FullText = fullTextBuilder.ToString();

        return line;
    }
}
