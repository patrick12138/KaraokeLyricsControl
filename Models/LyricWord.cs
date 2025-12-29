namespace KaraokeLyricsControl.Models;

/// <summary>
/// 逐字单元模型
/// </summary>
public class LyricWord
{
    /// <summary>文字内容</summary>
    public string Text { get; set; } = string.Empty;

    /// <summary>相对于行开始的偏移（毫秒）</summary>
    public int OffsetMs { get; set; }

    /// <summary>持续时间（毫秒）</summary>
    public int DurationMs { get; set; }

    /// <summary>绝对开始时间（毫秒）= 行开始时间 + 偏移</summary>
    public int AbsoluteStartMs { get; set; }

    /// <summary>绝对结束时间（毫秒）= 绝对开始时间 + 持续时间</summary>
    public int AbsoluteEndMs => AbsoluteStartMs + DurationMs;
}
