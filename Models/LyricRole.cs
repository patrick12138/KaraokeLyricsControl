using System.Windows.Media;

namespace KaraokeLyricsControl.Models;

/// <summary>
/// 角色类型枚举
/// </summary>
public enum RoleType
{
    /// <summary>默认（使用控件默认颜色）</summary>
    Default,
    /// <summary>男声</summary>
    Male,
    /// <summary>女声</summary>
    Female,
    /// <summary>合唱</summary>
    Duet,
    /// <summary>动态角色（歌手名字等）</summary>
    Dynamic
}

/// <summary>
/// 歌词角色定义
/// </summary>
public class LyricRole
{
    #region 固定角色关键词（精确匹配）

    /// <summary>男声关键词（精确匹配）</summary>
    public static readonly HashSet<string> MaleKeywords = new(StringComparer.OrdinalIgnoreCase)
    {
        "男", "男声", "先生", "男士", "M"
    };

    /// <summary>女声关键词（精确匹配）</summary>
    public static readonly HashSet<string> FemaleKeywords = new(StringComparer.OrdinalIgnoreCase)
    {
        "女", "女声", "女士", "小姐", "F"
    };

    /// <summary>合唱关键词（精确匹配）</summary>
    public static readonly HashSet<string> DuetKeywords = new(StringComparer.OrdinalIgnoreCase)
    {
        "合", "合唱", "齐唱", "D"
    };

    #endregion

    #region 预定义颜色

    /// <summary>男声高亮色 - 天蓝</summary>
    public static readonly Color MaleHighlight = Color.FromRgb(0x4F, 0xC3, 0xF7); // #4FC3F7

    /// <summary>女声高亮色 - 粉红</summary>
    public static readonly Color FemaleHighlight = Color.FromRgb(0xF4, 0x8F, 0xB1); // #F48FB1

    /// <summary>合唱高亮色 - 橙黄</summary>
    public static readonly Color DuetHighlight = Color.FromRgb(0xFF, 0xB7, 0x4D); // #FFB74D

    /// <summary>KTV风格深蓝色高亮（默认）</summary>
    public static readonly Color KtvBlue = Color.FromRgb(0x1E, 0x5A, 0xAF); // #1E5AAF

    #endregion

    #region 动态颜色池（KTV 风格协调色系）

    /// <summary>
    /// 动态角色颜色池（用于歌手名字等非固定角色）
    /// 选择高饱和度、KTV 风格的协调色
    /// </summary>
    public static readonly Color[] DynamicColorPool = new[]
    {
        Color.FromRgb(0x4D, 0xB6, 0xAC), // 青绿 #4DB6AC - 清爽
        Color.FromRgb(0xFF, 0xD5, 0x4F), // 金黄 #FFD54F - 温暖
        Color.FromRgb(0xBA, 0x68, 0xC8), // 淡紫 #BA68C8 - 优雅
        Color.FromRgb(0x81, 0xC7, 0x84), // 草绿 #81C784 - 活力
        Color.FromRgb(0xFF, 0x8A, 0x65), // 珊瑚 #FF8A65 - 热情
        Color.FromRgb(0x4D, 0xD0, 0xE1), // 天青 #4DD0E1 - 清新
        Color.FromRgb(0xAE, 0xD5, 0x81), // 青柠 #AED581 - 自然
        Color.FromRgb(0xFF, 0xAB, 0x91), // 浅橙 #FFAB91 - 柔和
    };

    #endregion

    #region 属性

    /// <summary>角色标识（如 M, F, D, 或歌手名字）</summary>
    public string Id { get; set; } = string.Empty;

    /// <summary>显示名称（如 男声, 女声, 对唱）</summary>
    public string DisplayName { get; set; } = string.Empty;

    /// <summary>角色类型</summary>
    public RoleType Type { get; set; } = RoleType.Default;

    /// <summary>未唱部分颜色</summary>
    public Color NormalColor { get; set; } = Colors.White;

    /// <summary>已唱部分颜色（高亮）</summary>
    public Color HighlightColor { get; set; } = KtvBlue;

    /// <summary>描边颜色</summary>
    public Color StrokeColor { get; set; } = Colors.Black;

    #endregion

    #region 静态方法

    /// <summary>
    /// 识别角色类型（根据角色ID精确匹配关键词）
    /// </summary>
    /// <param name="roleId">原始角色ID（可能带冒号）</param>
    /// <returns>角色类型</returns>
    public static RoleType IdentifyRoleType(string? roleId)
    {
        if (string.IsNullOrWhiteSpace(roleId))
            return RoleType.Default;

        // 去掉冒号（全角和半角）
        var cleanId = roleId.TrimEnd('：', ':').Trim();

        if (string.IsNullOrEmpty(cleanId))
            return RoleType.Default;

        // 精确匹配固定角色关键词
        if (MaleKeywords.Contains(cleanId))
            return RoleType.Male;

        if (FemaleKeywords.Contains(cleanId))
            return RoleType.Female;

        if (DuetKeywords.Contains(cleanId))
            return RoleType.Duet;

        // 其他视为动态角色（歌手名字等）
        return RoleType.Dynamic;
    }

    /// <summary>
    /// 从颜色池获取颜色（根据索引循环）
    /// </summary>
    /// <param name="index">索引</param>
    /// <returns>颜色</returns>
    public static Color GetDynamicColor(int index)
    {
        return DynamicColorPool[index % DynamicColorPool.Length];
    }

    #endregion

    #region 预定义角色

    /// <summary>创建默认角色</summary>
    public static LyricRole Default => new()
    {
        Id = "",
        DisplayName = "默认",
        Type = RoleType.Default,
        NormalColor = Colors.White,
        HighlightColor = KtvBlue,
        StrokeColor = Colors.Black
    };

    /// <summary>创建男声角色（天蓝高亮）</summary>
    public static LyricRole Male => new()
    {
        Id = "M",
        DisplayName = "男声",
        Type = RoleType.Male,
        NormalColor = Colors.White,
        HighlightColor = MaleHighlight,
        StrokeColor = Colors.Black
    };

    /// <summary>创建女声角色（粉红高亮）</summary>
    public static LyricRole Female => new()
    {
        Id = "F",
        DisplayName = "女声",
        Type = RoleType.Female,
        NormalColor = Colors.White,
        HighlightColor = FemaleHighlight,
        StrokeColor = Colors.Black
    };

    /// <summary>创建合唱角色（橙黄高亮）</summary>
    public static LyricRole Duet => new()
    {
        Id = "D",
        DisplayName = "合唱",
        Type = RoleType.Duet,
        NormalColor = Colors.White,
        HighlightColor = DuetHighlight,
        StrokeColor = Colors.Black
    };

    /// <summary>
    /// 创建动态角色（从颜色池分配颜色）
    /// </summary>
    /// <param name="id">角色ID（如歌手名字）</param>
    /// <param name="colorIndex">颜色池索引</param>
    /// <returns>角色实例</returns>
    public static LyricRole CreateDynamic(string id, int colorIndex)
    {
        return new LyricRole
        {
            Id = id,
            DisplayName = id,
            Type = RoleType.Dynamic,
            NormalColor = Colors.White,
            HighlightColor = GetDynamicColor(colorIndex),
            StrokeColor = Colors.Black
        };
    }

    #endregion
}
