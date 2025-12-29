namespace KaraokeLyricsControl.Models;

/// <summary>
/// KRC 文件元数据
/// </summary>
public class KrcMetadata
{
    /// <summary>歌曲 ID</summary>
    public string? Id { get; set; }

    /// <summary>歌手名</summary>
    public string? Artist { get; set; }

    /// <summary>歌曲标题</summary>
    public string? Title { get; set; }

    /// <summary>总时长（毫秒）</summary>
    public int Total { get; set; }

    /// <summary>时间偏移（毫秒）</summary>
    public int Offset { get; set; }

    /// <summary>歌词作者</summary>
    public string? By { get; set; }
}
