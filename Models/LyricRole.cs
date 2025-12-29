using System.Windows.Media;

namespace KaraokeLyricsControl.Models;

/// <summary>
/// 歌词角色定义
/// </summary>
public class LyricRole
{
    /// <summary>KTV风格深蓝色高亮</summary>
    public static readonly Color KtvBlue = Color.FromRgb(0x1E, 0x5A, 0xAF); // #1E5AAF

    /// <summary>角色标识（如 M, F, D）</summary>
    public string Id { get; set; } = string.Empty;

    /// <summary>显示名称（如 男声, 女声, 对唱）</summary>
    public string DisplayName { get; set; } = string.Empty;

    /// <summary>未唱部分颜色</summary>
    public Color NormalColor { get; set; } = Colors.White;

    /// <summary>已唱部分颜色（高亮）</summary>
    public Color HighlightColor { get; set; } = KtvBlue;

    /// <summary>描边颜色</summary>
    public Color StrokeColor { get; set; } = Colors.Black;

    /// <summary>创建默认角色</summary>
    public static LyricRole Default => new()
    {
        Id = "",
        DisplayName = "默认",
        NormalColor = Colors.White,
        HighlightColor = KtvBlue,
        StrokeColor = Colors.Black
    };

    /// <summary>创建男声角色（蓝色高亮）</summary>
    public static LyricRole Male => new()
    {
        Id = "M",
        DisplayName = "男声",
        NormalColor = Colors.White,
        HighlightColor = KtvBlue,
        StrokeColor = Colors.Black
    };

    /// <summary>创建女声角色（粉色高亮）</summary>
    public static LyricRole Female => new()
    {
        Id = "F",
        DisplayName = "女声",
        NormalColor = Colors.White,
        HighlightColor = Color.FromRgb(0xE9, 0x1E, 0x63), // #E91E63 粉色
        StrokeColor = Colors.Black
    };

    /// <summary>创建对唱角色（紫色高亮）</summary>
    public static LyricRole Duet => new()
    {
        Id = "D",
        DisplayName = "对唱",
        NormalColor = Colors.White,
        HighlightColor = Color.FromRgb(0x9C, 0x27, 0xB0), // #9C27B0 紫色
        StrokeColor = Colors.Black
    };
}
