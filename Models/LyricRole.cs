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

    /// <summary>男声高亮色 - 宝蓝</summary>
    public static readonly Color MaleHighlight = Color.FromRgb(0x1B, 0x19, 0xBA); // #1B19BA

    /// <summary>女声高亮色 - 粉红</summary>
    public static readonly Color FemaleHighlight = Color.FromRgb(0xF4, 0x8F, 0xB1); // #F48FB1

    /// <summary>合唱高亮色 - 橙黄</summary>
    public static readonly Color DuetHighlight = Color.FromRgb(0xFF, 0xB7, 0x4D); // #FFB74D

    /// <summary>KTV风格蓝色高亮（默认）</summary>
    public static readonly Color KtvBlue = Color.FromRgb(0x1B, 0x19, 0xBA); // #1B19BA

    #endregion

    #region 主题配色方案

    /// <summary>
    /// 主题配色方案：包含男声、女声、合唱、动态颜色池的完整配色
    /// </summary>
    public class ColorTheme
    {
        public string Name { get; init; } = "";
        public string Description { get; init; } = "";
        public Color MaleHighlight { get; init; }
        public Color FemaleHighlight { get; init; }
        public Color DuetHighlight { get; init; }
        public Color[] DynamicPool { get; init; } = Array.Empty<Color>();
    }

    /// <summary>经典 KTV 风格 - 高饱和度、明亮夺目（默认）</summary>
    public static readonly ColorTheme ClassicKtvTheme = new()
    {
        Name = "经典 KTV",
        Description = "高饱和度、明亮夺目的传统 KTV 风格",
        MaleHighlight = Color.FromRgb(0x1B, 0x19, 0xBA),   // 宝蓝 #1B19BA
        FemaleHighlight = Color.FromRgb(0xF4, 0x8F, 0xB1), // 粉红 #F48FB1
        DuetHighlight = Color.FromRgb(0xFF, 0xB7, 0x4D),   // 橙黄 #FFB74D
        DynamicPool = new[]
        {
            Color.FromRgb(0x4D, 0xB6, 0xAC), // 青绿
            Color.FromRgb(0xFF, 0xD5, 0x4F), // 金黄
            Color.FromRgb(0xBA, 0x68, 0xC8), // 淡紫
            Color.FromRgb(0x81, 0xC7, 0x84), // 草绿
            Color.FromRgb(0xFF, 0x8A, 0x65), // 珊瑚
            Color.FromRgb(0x4D, 0xD0, 0xE1), // 天青
            Color.FromRgb(0xAE, 0xD5, 0x81), // 青柠
            Color.FromRgb(0xFF, 0xAB, 0x91), // 浅橙
        }
    };

    /// <summary>霓虹赛博风 - 紫红青蓝、科技感十足</summary>
    public static readonly ColorTheme NeonCyberTheme = new()
    {
        Name = "霓虹赛博",
        Description = "紫红青蓝的科技霓虹风格",
        MaleHighlight = Color.FromRgb(0x00, 0xD4, 0xFF),   // 电光蓝 #00D4FF
        FemaleHighlight = Color.FromRgb(0xFF, 0x00, 0x80), // 霓虹粉 #FF0080
        DuetHighlight = Color.FromRgb(0xBF, 0x00, 0xFF),   // 电紫 #BF00FF
        DynamicPool = new[]
        {
            Color.FromRgb(0x00, 0xFF, 0x88), // 霓虹绿 #00FF88
            Color.FromRgb(0xFF, 0xF0, 0x00), // 激光黄 #FFF000
            Color.FromRgb(0xFF, 0x44, 0x44), // 警示红 #FF4444
            Color.FromRgb(0x00, 0xCC, 0xFF), // 天际蓝 #00CCFF
            Color.FromRgb(0xFF, 0x00, 0xCC), // 洋红 #FF00CC
            Color.FromRgb(0x88, 0xFF, 0x00), // 毒液绿 #88FF00
            Color.FromRgb(0xCC, 0x00, 0xFF), // 极光紫 #CC00FF
            Color.FromRgb(0x00, 0xFF, 0xCC), // 青霓虹 #00FFCC
        }
    };

    /// <summary>复古怀旧风 - 温暖柔和、怀旧情怀</summary>
    public static readonly ColorTheme VintageTheme = new()
    {
        Name = "复古怀旧",
        Description = "温暖柔和的复古风格",
        MaleHighlight = Color.FromRgb(0x5D, 0x8A, 0xA8),   // 牛仔蓝 #5D8AA8
        FemaleHighlight = Color.FromRgb(0xE8, 0x9D, 0xB3), // 老玫瑰 #E89DB3
        DuetHighlight = Color.FromRgb(0xD4, 0xA5, 0x74),   // 驼色 #D4A574
        DynamicPool = new[]
        {
            Color.FromRgb(0xC4, 0xB7, 0xA6), // 米色 #C4B7A6
            Color.FromRgb(0xB5, 0x83, 0x8D), // 藕粉 #B5838D
            Color.FromRgb(0x8F, 0xBC, 0x8F), // 暗海绿 #8FBC8F
            Color.FromRgb(0xCD, 0x85, 0x3F), // 秋橙 #CD853F
            Color.FromRgb(0x9A, 0x8B, 0x7A), // 灰褐 #9A8B7A
            Color.FromRgb(0xA0, 0x9E, 0x8C), // 暖灰 #A09E8C
            Color.FromRgb(0xB8, 0x96, 0x0B), // 暗金 #B8960B
            Color.FromRgb(0x8B, 0x7D, 0x7B), // 灰玫瑰 #8B7D7B
        }
    };

    /// <summary>清新自然风 - 绿色系、森林感</summary>
    public static readonly ColorTheme NatureFreshTheme = new()
    {
        Name = "清新自然",
        Description = "绿色系的自然清新风格",
        MaleHighlight = Color.FromRgb(0x26, 0xA6, 0x9A),   // 薄荷绿 #26A69A
        FemaleHighlight = Color.FromRgb(0xEC, 0x81, 0x7C), // 桃粉 #EC817C
        DuetHighlight = Color.FromRgb(0xFF, 0xCA, 0x28),   // 向日葵 #FFCA28
        DynamicPool = new[]
        {
            Color.FromRgb(0x66, 0xBB, 0x6A), // 草地绿 #66BB6A
            Color.FromRgb(0x42, 0xA5, 0xF5), // 天空蓝 #42A5F5
            Color.FromRgb(0xAB, 0x47, 0xBC), // 紫罗兰 #AB47BC
            Color.FromRgb(0xFF, 0xEE, 0x58), // 柠檬黄 #FFEE58
            Color.FromRgb(0x26, 0xC6, 0xDA), // 湖水青 #26C6DA
            Color.FromRgb(0x7E, 0x57, 0xC2), // 薰衣草 #7E57C2
            Color.FromRgb(0x9C, 0xCC, 0x65), // 嫩叶绿 #9CCC65
            Color.FromRgb(0xFF, 0x70, 0x43), // 橙红 #FF7043
        }
    };

    /// <summary>金属摇滚风 - 深沉、硬核、金属质感</summary>
    public static readonly ColorTheme MetalRockTheme = new()
    {
        Name = "金属摇滚",
        Description = "深沉硬核的金属摇滚风格",
        MaleHighlight = Color.FromRgb(0xB0, 0xBE, 0xC5),   // 钢铁灰 #B0BEC5
        FemaleHighlight = Color.FromRgb(0xE5, 0x39, 0x35), // 血红 #E53935
        DuetHighlight = Color.FromRgb(0xFF, 0xD7, 0x00),   // 金色 #FFD700
        DynamicPool = new[]
        {
            Color.FromRgb(0x78, 0x90, 0x9C), // 铅灰 #78909C
            Color.FromRgb(0xEF, 0x6C, 0x00), // 烈焰橙 #EF6C00
            Color.FromRgb(0x6A, 0x1B, 0x9A), // 深紫 #6A1B9A
            Color.FromRgb(0x00, 0x83, 0x8F), // 深青 #00838F
            Color.FromRgb(0xC6, 0x28, 0x28), // 暗红 #C62828
            Color.FromRgb(0x45, 0x8D, 0xB5), // 钢蓝 #458DB5
            Color.FromRgb(0x9E, 0x9E, 0x9E), // 银灰 #9E9E9E
            Color.FromRgb(0xFF, 0xB3, 0x00), // 琥珀 #FFB300
        }
    };

    /// <summary>梦幻糖果风 - 甜美、少女、粉嫩系</summary>
    public static readonly ColorTheme CandyDreamTheme = new()
    {
        Name = "梦幻糖果",
        Description = "甜美粉嫩的少女糖果风格",
        MaleHighlight = Color.FromRgb(0x7D, 0xCF, 0xFF),   // 天蓝 #7DCFFF
        FemaleHighlight = Color.FromRgb(0xFF, 0x8A, 0xD8), // 樱花粉 #FF8AD8
        DuetHighlight = Color.FromRgb(0xFF, 0xE0, 0x82),   // 奶油黄 #FFE082
        DynamicPool = new[]
        {
            Color.FromRgb(0xB3, 0x9D, 0xDB), // 香芋紫 #B39DDB
            Color.FromRgb(0x80, 0xDE, 0xEA), // 马卡龙蓝 #80DEEA
            Color.FromRgb(0xF4, 0x8F, 0xB1), // 草莓粉 #F48FB1
            Color.FromRgb(0xA5, 0xD6, 0xA7), // 抹茶绿 #A5D6A7
            Color.FromRgb(0xFF, 0xCC, 0xBC), // 蜜桃橙 #FFCCBC
            Color.FromRgb(0xCE, 0x93, 0xD8), // 葡萄紫 #CE93D8
            Color.FromRgb(0xFF, 0xF5, 0x9D), // 柠檬黄 #FFF59D
            Color.FromRgb(0xEF, 0x9A, 0x9A), // 西瓜红 #EF9A9A
        }
    };

    /// <summary>所有可用主题</summary>
    public static readonly ColorTheme[] AvailableThemes = new[]
    {
        ClassicKtvTheme,
        NeonCyberTheme,
        VintageTheme,
        NatureFreshTheme,
        MetalRockTheme,
        CandyDreamTheme
    };

    /// <summary>当前激活的主题（默认经典 KTV）</summary>
    public static ColorTheme CurrentTheme { get; set; } = ClassicKtvTheme;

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
