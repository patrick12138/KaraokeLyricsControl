namespace KaraokeLyricsControl.Models;

/// <summary>
/// 歌词行模型
/// </summary>
public class LyricLine
{
    /// <summary>行开始时间（毫秒）</summary>
    public int StartTimeMs { get; set; }

    /// <summary>行持续时间（毫秒）</summary>
    public int DurationMs { get; set; }

    /// <summary>行结束时间（毫秒）</summary>
    public int EndTimeMs => StartTimeMs + DurationMs;

    /// <summary>逐字列表</summary>
    public List<LyricWord> Words { get; set; } = new();

    /// <summary>角色标识（如 M, F, D 等）</summary>
    public string? Role { get; set; }

    /// <summary>完整歌词文本（不含角色前缀）</summary>
    public string FullText { get; set; } = string.Empty;

    /// <summary>原始歌词文本（含角色前缀）</summary>
    public string RawText { get; set; } = string.Empty;
}
