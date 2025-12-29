using System.Windows.Media;

namespace KaraokeLyricsControl.Models;

/// <summary>
/// 歌词角色定义
/// </summary>
public class LyricRole
{
    /// <summary>角色标识（如 M, F, D）</summary>
    public string Id { get; set; } = string.Empty;

    /// <summary>显示名称（如 男声, 女声, 对唱）</summary>
    public string DisplayName { get; set; } = string.Empty;

    /// <summary>未唱部分颜色</summary>
    public Color NormalColor { get; set; } = Colors.White;

    /// <summary>已唱部分颜色（高亮）</summary>
    public Color HighlightColor { get; set; } = Colors.Yellow;

    /// <summary>描边颜色</summary>
    public Color StrokeColor { get; set; } = Colors.Black;

    /// <summary>创建默认角色</summary>
    public static LyricRole Default => new()
    {
        Id = "",
        DisplayName = "默认",
        NormalColor = Colors.White,
        HighlightColor = Colors.Yellow,
        StrokeColor = Colors.Black
    };

    /// <summary>创建男声角色</summary>
    public static LyricRole Male => new()
    {
        Id = "M",
        DisplayName = "男声",
        NormalColor = Colors.White,
        HighlightColor = Colors.Cyan,
        StrokeColor = Colors.DarkBlue
    };

    /// <summary>创建女声角色</summary>
    public static LyricRole Female => new()
    {
        Id = "F",
        DisplayName = "女声",
        NormalColor = Colors.White,
        HighlightColor = Colors.Magenta,
        StrokeColor = Colors.DarkMagenta
    };

    /// <summary>创建对唱角色</summary>
    public static LyricRole Duet => new()
    {
        Id = "D",
        DisplayName = "对唱",
        NormalColor = Colors.White,
        HighlightColor = Colors.Orange,
        StrokeColor = Colors.DarkOrange
    };
}
