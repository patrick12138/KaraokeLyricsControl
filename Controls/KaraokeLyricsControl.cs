using KaraokeLyricsControl.Models;
using KaraokeLyricsControl.Services;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Threading;

namespace KaraokeLyricsControl.Controls;

/// <summary>
/// 同步模式
/// </summary>
public enum SyncMode
{
    /// <summary>外部同步 - 由外部播放器控制 Position</summary>
    External,
    /// <summary>内置播放 - 使用内置 MediaPlayer</summary>
    Internal
}

/// <summary>
/// KTV 字幕主控件
/// </summary>
[TemplatePart(Name = PART_Line1, Type = typeof(KaraokeTextBlock))]
[TemplatePart(Name = PART_Line2, Type = typeof(KaraokeTextBlock))]
[TemplatePart(Name = PART_Indicator1, Type = typeof(FrameworkElement))]
[TemplatePart(Name = PART_Indicator2, Type = typeof(FrameworkElement))]
public class KaraokeLyricsControl : Control
{
    private const string PART_Line1 = "PART_Line1";
    private const string PART_Line2 = "PART_Line2";
    private const string PART_Indicator1 = "PART_Indicator1";
    private const string PART_Indicator2 = "PART_Indicator2";

    #region 模板部件

    private KaraokeTextBlock? _line1;
    private KaraokeTextBlock? _line2;
    private FrameworkElement? _indicator1;
    private FrameworkElement? _indicator2;

    #endregion

    #region 私有字段

    private readonly MediaPlayer _mediaPlayer = new();
    private readonly DispatcherTimer _timer;
    private List<LyricLine> _lines = new();
    private KrcMetadata? _metadata;
    private int _currentLineIndex = -1;
    private Dictionary<string, LyricRole> _roles = new();

    /// <summary>动态角色颜色分配（每次加载歌词重置）</summary>
    private Dictionary<string, LyricRole> _dynamicRoleCache = new();
    private int _dynamicColorIndex = 0;
    
    /// <summary>显示交换模式：当进入单行模式后，后续pair需要交换line1/line2的显示位置</summary>
    private bool _displaySwapped = false;

    #endregion

    #region 依赖属性

    /// <summary>当前位置（毫秒）</summary>
    public static readonly DependencyProperty PositionProperty =
        DependencyProperty.Register(nameof(Position), typeof(int), typeof(KaraokeLyricsControl),
            new FrameworkPropertyMetadata(0, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault, OnPositionChanged));

    /// <summary>总时长（毫秒）</summary>
    public static readonly DependencyProperty DurationProperty =
        DependencyProperty.Register(nameof(Duration), typeof(int), typeof(KaraokeLyricsControl),
            new PropertyMetadata(0));

    /// <summary>同步模式</summary>
    public static readonly DependencyProperty SyncModeProperty =
        DependencyProperty.Register(nameof(SyncMode), typeof(SyncMode), typeof(KaraokeLyricsControl),
            new PropertyMetadata(SyncMode.Internal));

    /// <summary>是否正在播放</summary>
    public static readonly DependencyProperty IsPlayingProperty =
        DependencyProperty.Register(nameof(IsPlaying), typeof(bool), typeof(KaraokeLyricsControl),
            new PropertyMetadata(false));

    /// <summary>歌词字体大小</summary>
    public static readonly DependencyProperty LyricsFontSizeProperty =
        DependencyProperty.Register(nameof(LyricsFontSize), typeof(double), typeof(KaraokeLyricsControl),
            new PropertyMetadata(52.0)); // 增大默认字号

    /// <summary>歌词字体（推荐思源黑体 Heavy）</summary>
    public static readonly DependencyProperty LyricsFontFamilyProperty =
        DependencyProperty.Register(nameof(LyricsFontFamily), typeof(FontFamily), typeof(KaraokeLyricsControl),
            new PropertyMetadata(new FontFamily("Source Han Sans SC Heavy, Source Han Sans SC, Noto Sans CJK SC, Microsoft YaHei")));

    /// <summary>描边粗细</summary>
    public static readonly DependencyProperty LyricsStrokeThicknessProperty =
        DependencyProperty.Register(nameof(LyricsStrokeThickness), typeof(double), typeof(KaraokeLyricsControl),
            new PropertyMetadata(3.0)); // 增加默认描边

    /// <summary>字间距（像素）</summary>
    public static readonly DependencyProperty LyricsLetterSpacingProperty =
        DependencyProperty.Register(nameof(LyricsLetterSpacing), typeof(double), typeof(KaraokeLyricsControl),
            new PropertyMetadata(0.0));

    /// <summary>默认未唱颜色</summary>
    public static readonly DependencyProperty NormalColorProperty =
        DependencyProperty.Register(nameof(NormalColor), typeof(Color), typeof(KaraokeLyricsControl),
            new PropertyMetadata(Colors.White));

    /// <summary>默认高亮颜色（KTV风格宝蓝色）</summary>
    public static readonly DependencyProperty HighlightColorProperty =
        DependencyProperty.Register(nameof(HighlightColor), typeof(Color), typeof(KaraokeLyricsControl),
            new PropertyMetadata(Color.FromRgb(0x1B, 0x19, 0xBA))); // #1B19BA 宝蓝色

    /// <summary>描边颜色</summary>
    public static readonly DependencyProperty StrokeColorProperty =
        DependencyProperty.Register(nameof(StrokeColor), typeof(Color), typeof(KaraokeLyricsControl),
            new PropertyMetadata(Colors.Black));

    /// <summary>是否使用渐变高亮效果</summary>
    public static readonly DependencyProperty UseGradientHighlightProperty =
        DependencyProperty.Register(nameof(UseGradientHighlight), typeof(bool), typeof(KaraokeLyricsControl),
            new PropertyMetadata(false)); // 默认禁用渐变，使用纯色

    /// <summary>渐变高亮起始颜色（通常是白色/浅色，代表即将唱的部分）</summary>
    public static readonly DependencyProperty HighlightGradientStartColorProperty =
        DependencyProperty.Register(nameof(HighlightGradientStartColor), typeof(Color), typeof(KaraokeLyricsControl),
            new PropertyMetadata(Colors.White));

    /// <summary>渐变高亮结束颜色（高亮主色，代表已唱部分）</summary>
    public static readonly DependencyProperty HighlightGradientEndColorProperty =
        DependencyProperty.Register(nameof(HighlightGradientEndColor), typeof(Color), typeof(KaraokeLyricsControl),
            new PropertyMetadata(Color.FromRgb(0x1B, 0x19, 0xBA))); // #1B19BA 宝蓝色

    /// <summary>歌词时间偏移（毫秒）：负值=歌词提前，正值=歌词延后</summary>
    public static readonly DependencyProperty LyricsOffsetProperty =
        DependencyProperty.Register(nameof(LyricsOffset), typeof(int), typeof(KaraokeLyricsControl),
            new PropertyMetadata(0));

    /// <summary>全局延迟（毫秒）：所有歌词时间整体后移</summary>
    public static readonly DependencyProperty GlobalDelayMsProperty =
        DependencyProperty.Register(nameof(GlobalDelayMs), typeof(int), typeof(KaraokeLyricsControl),
            new PropertyMetadata(0));

    /// <summary>指示灯倒计时时长（毫秒）：默认4000ms，即4秒倒计时</summary>
    public static readonly DependencyProperty IndicatorDurationMsProperty =
        DependencyProperty.Register(nameof(IndicatorDurationMs), typeof(int), typeof(KaraokeLyricsControl),
            new PropertyMetadata(4000));

    /// <summary>指示灯间隔阈值（毫秒）：歌词行之间停顿超过此值才显示指示灯，默认5000ms</summary>
    public static readonly DependencyProperty IndicatorGapThresholdMsProperty =
        DependencyProperty.Register(nameof(IndicatorGapThresholdMs), typeof(int), typeof(KaraokeLyricsControl),
            new PropertyMetadata(5000));

    /// <summary>下一句提前预览阈值（毫秒）：当第二行剩余时间少于此值时，提前在第一行显示下一句，默认2000ms</summary>
    public static readonly DependencyProperty NextLinePreviewMsProperty =
        DependencyProperty.Register(nameof(NextLinePreviewMs), typeof(int), typeof(KaraokeLyricsControl),
            new PropertyMetadata(2000));

    /// <summary>空闲间隔阈值（毫秒）：歌词行之间停顿超过此值时隐藏歌词，默认5000ms（5秒）</summary>
    public static readonly DependencyProperty IdleGapThresholdMsProperty =
        DependencyProperty.Register(nameof(IdleGapThresholdMs), typeof(int), typeof(KaraokeLyricsControl),
            new PropertyMetadata(5000));

    /// <summary>歌曲结束延迟（毫秒）：最后一行歌词唱完后，延迟此时间再清空歌词显示，默认2000ms（2秒）</summary>
    public static readonly DependencyProperty EndDelayMsProperty =
        DependencyProperty.Register(nameof(EndDelayMs), typeof(int), typeof(KaraokeLyricsControl),
            new PropertyMetadata(2000));

    #endregion

    #region 属性

    public int Position
    {
        get => (int)GetValue(PositionProperty);
        set => SetValue(PositionProperty, value);
    }

    public int Duration
    {
        get => (int)GetValue(DurationProperty);
        private set => SetValue(DurationProperty, value);
    }

    public SyncMode SyncMode
    {
        get => (SyncMode)GetValue(SyncModeProperty);
        set => SetValue(SyncModeProperty, value);
    }

    public bool IsPlaying
    {
        get => (bool)GetValue(IsPlayingProperty);
        private set => SetValue(IsPlayingProperty, value);
    }

    public double LyricsFontSize
    {
        get => (double)GetValue(LyricsFontSizeProperty);
        set => SetValue(LyricsFontSizeProperty, value);
    }

    /// <summary>
    /// 歌词字体
    /// 推荐使用：思源黑体 (Source Han Sans SC) 或 Noto Sans CJK SC
    /// </summary>
    public FontFamily LyricsFontFamily
    {
        get => (FontFamily)GetValue(LyricsFontFamilyProperty);
        set => SetValue(LyricsFontFamilyProperty, value);
    }

    public double LyricsStrokeThickness
    {
        get => (double)GetValue(LyricsStrokeThicknessProperty);
        set => SetValue(LyricsStrokeThicknessProperty, value);
    }

    /// <summary>
    /// 字间距（像素）
    /// 设置歌词文字之间的额外间距，默认为0
    /// </summary>
    public double LyricsLetterSpacing
    {
        get => (double)GetValue(LyricsLetterSpacingProperty);
        set => SetValue(LyricsLetterSpacingProperty, value);
    }

    public Color NormalColor
    {
        get => (Color)GetValue(NormalColorProperty);
        set => SetValue(NormalColorProperty, value);
    }

    public Color HighlightColor
    {
        get => (Color)GetValue(HighlightColorProperty);
        set => SetValue(HighlightColorProperty, value);
    }

    public Color StrokeColor
    {
        get => (Color)GetValue(StrokeColorProperty);
        set => SetValue(StrokeColorProperty, value);
    }

    /// <summary>
    /// 是否使用渐变高亮效果
    /// 启用后高亮部分会从起始颜色渐变到结束颜色，更具专业 KTV 效果
    /// </summary>
    public bool UseGradientHighlight
    {
        get => (bool)GetValue(UseGradientHighlightProperty);
        set => SetValue(UseGradientHighlightProperty, value);
    }

    /// <summary>
    /// 渐变高亮起始颜色（通常是白色/浅色）
    /// 代表即将唱到的部分，营造"流动感"
    /// </summary>
    public Color HighlightGradientStartColor
    {
        get => (Color)GetValue(HighlightGradientStartColorProperty);
        set => SetValue(HighlightGradientStartColorProperty, value);
    }

    /// <summary>
    /// 渐变高亮结束颜色（高亮主色）
    /// 代表已经唱过的部分
    /// </summary>
    public Color HighlightGradientEndColor
    {
        get => (Color)GetValue(HighlightGradientEndColorProperty);
        set => SetValue(HighlightGradientEndColorProperty, value);
    }

    /// <summary>
    /// 歌词时间偏移（毫秒）
    /// 负值 = 歌词提前显示高亮（音频比歌词慢时使用）
    /// 正值 = 歌词延后显示高亮（音频比歌词快时使用）
    /// </summary>
    public int LyricsOffset
    {
        get => (int)GetValue(LyricsOffsetProperty);
        set => SetValue(LyricsOffsetProperty, value);
    }

    /// <summary>
    /// 全局延迟（毫秒）：所有歌词时间整体后移
    /// 例如设置5000，则歌词会延迟5秒开始
    /// </summary>
    public int GlobalDelayMs
    {
        get => (int)GetValue(GlobalDelayMsProperty);
        set => SetValue(GlobalDelayMsProperty, value);
    }

    /// <summary>
    /// 指示灯倒计时时长（毫秒）
    /// 默认4000ms，即4秒倒计时（4个点逐个消失）
    /// </summary>
    public int IndicatorDurationMs
    {
        get => (int)GetValue(IndicatorDurationMsProperty);
        set => SetValue(IndicatorDurationMsProperty, value);
    }

    /// <summary>
    /// 指示灯间隔阈值（毫秒）
    /// 歌词行之间停顿超过此值才显示指示灯，默认5000ms
    /// 设置为 0 表示始终显示指示灯（只要在倒计时范围内）
    /// </summary>
    public int IndicatorGapThresholdMs
    {
        get => (int)GetValue(IndicatorGapThresholdMsProperty);
        set => SetValue(IndicatorGapThresholdMsProperty, value);
    }

    /// <summary>
    /// 下一句提前预览阈值（毫秒）
    /// 当第二行剩余时间少于此值时，提前在第一行显示下一对的第一行歌词
    /// 默认 2000ms，即快唱完第二句的最后2秒时，上面开始显示下一句
    /// 设置为 0 表示禁用此功能
    /// </summary>
    public int NextLinePreviewMs
    {
        get => (int)GetValue(NextLinePreviewMsProperty);
        set => SetValue(NextLinePreviewMsProperty, value);
    }

    /// <summary>
    /// 空闲间隔阈值（毫秒）
    /// 当最后唱完的歌词行与下一行之间的间隔超过此值时，歌词会自动隐藏
    /// 歌曲结束后也会自动隐藏歌词
    /// 默认 5000ms（5秒），设置为 0 表示禁用此功能（歌词始终可见）
    /// </summary>
    public int IdleGapThresholdMs
    {
        get => (int)GetValue(IdleGapThresholdMsProperty);
        set => SetValue(IdleGapThresholdMsProperty, value);
    }

    /// <summary>
    /// 歌曲结束延迟（毫秒）
    /// 最后一行歌词唱完后，延迟此时间再清空歌词显示
    /// 默认 2000ms（2秒）
    /// </summary>
    public int EndDelayMs
    {
        get => (int)GetValue(EndDelayMsProperty);
        set => SetValue(EndDelayMsProperty, value);
    }

    /// <summary>角色配置</summary>
    public Dictionary<string, LyricRole> Roles
    {
        get => _roles;
        set => _roles = value ?? new Dictionary<string, LyricRole>();
    }

    /// <summary>歌词元数据</summary>
    public KrcMetadata? Metadata => _metadata;

    /// <summary>歌词行列表</summary>
    public IReadOnlyList<LyricLine> Lines => _lines.AsReadOnly();

    #endregion

    #region 事件

    public event EventHandler<int>? PositionChanged;
    public event EventHandler<LyricLine>? LineChanged;
    public event EventHandler? PlaybackEnded;
    public event EventHandler<LyricRole.ColorTheme>? ThemeChanged;

    #endregion

    #region 构造函数

    static KaraokeLyricsControl()
    {
        DefaultStyleKeyProperty.OverrideMetadata(typeof(KaraokeLyricsControl),
            new FrameworkPropertyMetadata(typeof(KaraokeLyricsControl)));
    }

    public KaraokeLyricsControl()
    {
        // 角色通过智能识别自动分配，无需预设
        // 用户可以通过 Roles 属性手动覆盖

        // 初始化计时器（约 60fps）
        _timer = new DispatcherTimer(DispatcherPriority.Render)
        {
            Interval = TimeSpan.FromMilliseconds(16)
        };
        _timer.Tick += Timer_Tick;

        // 监听播放器结束
        _mediaPlayer.MediaEnded += MediaPlayer_MediaEnded;
    }

    #endregion

    #region 模板

    public override void OnApplyTemplate()
    {
        base.OnApplyTemplate();

        _line1 = GetTemplateChild(PART_Line1) as KaraokeTextBlock;
        _line2 = GetTemplateChild(PART_Line2) as KaraokeTextBlock;
        _indicator1 = GetTemplateChild(PART_Indicator1) as FrameworkElement;
        _indicator2 = GetTemplateChild(PART_Indicator2) as FrameworkElement;

        UpdateDisplay();
    }

    #endregion

    #region 公共方法

    /// <summary>
    /// 加载歌词文件（自动检测格式：KRC/KSC）
    /// </summary>
    public void LoadLyricsFile(string filePath)
    {
        var ext = System.IO.Path.GetExtension(filePath).ToLowerInvariant();
        
        switch (ext)
        {
            case ".krc":
                LoadKrcFile(filePath);
                break;
            case ".ksc":
                LoadKscFile(filePath);
                break;
            default:
                // 尝试按 KSC 格式解析（因为 KSC 是纯文本）
                try
                {
                    LoadKscFile(filePath);
                }
                catch
                {
                    LoadKrcFile(filePath);
                }
                break;
        }
    }

    /// <summary>
    /// 加载 KSC 文件（酷我/派对格式）
    /// </summary>
    public void LoadKscFile(string filePath)
    {
        ResetDynamicRoles();  // 重置动态角色缓存
        var (metadata, lines) = KscParser.ParseFile(filePath);
        _metadata = metadata;
        _lines = lines;
        ApplyGlobalDelay();  // 应用全局延迟
        Duration = metadata.Total > 0 ? metadata.Total + GlobalDelayMs : (lines.LastOrDefault()?.EndTimeMs ?? 0);
        _currentLineIndex = -1;
        _displaySwapped = false;
        UpdateDisplay();
    }

    /// <summary>
    /// 加载 KRC 文件
    /// </summary>
    public void LoadKrcFile(string filePath)
    {
        ResetDynamicRoles();  // 重置动态角色缓存
        var (metadata, lines) = KrcParser.ParseFile(filePath);
        _metadata = metadata;
        _lines = lines;
        ApplyGlobalDelay();  // 应用全局延迟
        Duration = metadata.Total > 0 ? metadata.Total + GlobalDelayMs : (lines.LastOrDefault()?.EndTimeMs ?? 0);
        _currentLineIndex = -1;
        _displaySwapped = false;
        UpdateDisplay();
    }

    /// <summary>
    /// 加载 KRC 内容
    /// </summary>
    public void LoadKrcContent(string content)
    {
        ResetDynamicRoles();  // 重置动态角色缓存
        var decrypted = content;
        // 如果是加密内容，尝试解密
        if (content.StartsWith("krc1"))
        {
            decrypted = KrcDecryptor.Decrypt(System.Text.Encoding.UTF8.GetBytes(content));
        }

        var (metadata, lines) = KrcParser.Parse(decrypted);
        _metadata = metadata;
        _lines = lines;
        ApplyGlobalDelay();  // 应用全局延迟
        Duration = metadata.Total > 0 ? metadata.Total + GlobalDelayMs : (lines.LastOrDefault()?.EndTimeMs ?? 0);
        _currentLineIndex = -1;
        UpdateDisplay();
    }

    /// <summary>
    /// 应用全局延迟到所有歌词行
    /// </summary>
    private void ApplyGlobalDelay()
    {
        if (GlobalDelayMs == 0)
            return;

        foreach (var line in _lines)
        {
            line.StartTimeMs += GlobalDelayMs;
            // DurationMs 不变，EndTimeMs 是计算属性会自动更新

            foreach (var word in line.Words)
            {
                word.AbsoluteStartMs += GlobalDelayMs;
                // AbsoluteEndMs 是计算属性会自动更新
            }
        }
    }

    /// <summary>
    /// 加载音频文件（仅 Internal 模式）
    /// </summary>
    public void LoadAudio(string filePath)
    {
        _mediaPlayer.Open(new Uri(filePath, UriKind.RelativeOrAbsolute));
    }

    /// <summary>
    /// 播放
    /// </summary>
    public void Play()
    {
        if (SyncMode == SyncMode.Internal)
        {
            _mediaPlayer.Play();
        }
        IsPlaying = true;
        _timer.Start();
    }

    /// <summary>
    /// 暂停
    /// </summary>
    public void Pause()
    {
        if (SyncMode == SyncMode.Internal)
        {
            _mediaPlayer.Pause();
        }
        IsPlaying = false;
        _timer.Stop();
    }

    /// <summary>
    /// 停止
    /// </summary>
    public void Stop()
    {
        if (SyncMode == SyncMode.Internal)
        {
            _mediaPlayer.Stop();
        }
        IsPlaying = false;
        _timer.Stop();
        Position = 0;
        _currentLineIndex = -1;
        UpdateDisplay();
    }

    /// <summary>
    /// 定位到指定位置
    /// </summary>
    public void Seek(int positionMs)
    {
        Position = positionMs;
        if (SyncMode == SyncMode.Internal)
        {
            _mediaPlayer.Position = TimeSpan.FromMilliseconds(positionMs);
        }
    }

    /// <summary>
    /// 快进
    /// </summary>
    public void Forward(int ms)
    {
        Seek(Position + ms);
    }

    /// <summary>
    /// 快退
    /// </summary>
    public void Rewind(int ms)
    {
        Seek(Math.Max(0, Position - ms));
    }

    /// <summary>
    /// 应用主题配色方案
    /// </summary>
    /// <param name="theme">主题配色（传 null 使用当前主题）</param>
    public void ApplyTheme(LyricRole.ColorTheme? theme = null)
    {
        var targetTheme = theme ?? LyricRole.CurrentTheme;

        // 更新全局当前主题
        LyricRole.CurrentTheme = targetTheme;

        // 清除动态角色缓存，以便使用新主题的颜色池
        ResetDynamicRoles();

        // 触发重新渲染
        UpdateDisplay();

        // 触发主题变更事件
        ThemeChanged?.Invoke(this, targetTheme);
    }

    /// <summary>
    /// 获取所有可用主题
    /// </summary>
    /// <returns>主题列表</returns>
    public static LyricRole.ColorTheme[] GetAvailableThemes()
    {
        return LyricRole.AvailableThemes;
    }

    /// <summary>
    /// 获取当前主题
    /// </summary>
    public LyricRole.ColorTheme CurrentTheme => LyricRole.CurrentTheme;

    #endregion

    #region 私有方法

    private static void OnPositionChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is KaraokeLyricsControl control)
        {
            control.PositionChanged?.Invoke(control, (int)e.NewValue);
            control.UpdateDisplay();
        }
    }

    private void Timer_Tick(object? sender, EventArgs e)
    {
        if (SyncMode == SyncMode.Internal && _mediaPlayer.NaturalDuration.HasTimeSpan)
        {
            Position = (int)_mediaPlayer.Position.TotalMilliseconds;
        }
        UpdateDisplay();
    }

    private void MediaPlayer_MediaEnded(object? sender, EventArgs e)
    {
        IsPlaying = false;
        _timer.Stop();
        PlaybackEnded?.Invoke(this, EventArgs.Empty);
    }

    private void UpdateDisplay()
    {
        if (_line1 == null || _line2 == null)
            return;

        // 应用歌词偏移量：position + offset
        // 如果 offset 为负，相当于歌词时间轴提前（适用于音频比歌词慢的情况）
        var position = Position + LyricsOffset;

        // 如果没有歌词，清空显示
        if (_lines.Count == 0)
        {
            _line1.Text = string.Empty;
            _line1.Progress = 0;
            _line2.Text = string.Empty;
            _line2.Progress = 0;
            UpdateIndicator(_indicator1, 0);
            UpdateIndicator(_indicator2, 0);
            return;
        }

        // 前奏期间检测：如果还没进入指示灯倒计时范围，不显示歌词
        // 只有当 position >= 第一行开始时间 - IndicatorDurationMs 时才开始显示
        var firstLineStart = _lines[0].StartTimeMs;
        if (position < firstLineStart - IndicatorDurationMs)
        {
            // 前奏期间，清空显示
            _line1.Text = string.Empty;
            _line1.Progress = 0;
            _line2.Text = string.Empty;
            _line2.Progress = 0;
            UpdateIndicator(_indicator1, 0);
            UpdateIndicator(_indicator2, 0);
            _currentLineIndex = -1;
            return;
        }

        // 歌曲结束检测：最后一行歌词已唱完
        var lastLine = _lines[_lines.Count - 1];
        if (position >= lastLine.EndTimeMs)
        {
            // 歌曲已结束，延迟 EndDelayMs 后再清空歌词显示
            int timeSinceEnd = position - lastLine.EndTimeMs;
            if (timeSinceEnd >= EndDelayMs)
            {
                _line1.Text = string.Empty;
                _line1.Progress = 0;
                _line2.Text = string.Empty;
                _line2.Progress = 0;
                UpdateIndicator(_indicator1, 0);
                UpdateIndicator(_indicator2, 0);
                return;
            }
            // 否则继续显示最后的歌词（已唱完状态）
        }

        var lineIndex = FindCurrentLineIndex(position);

        // 中间间隔（间奏）检测：如果启用了空闲隐藏功能
        // 同时检测是否应该提前进入"下一对歌词"模式
        bool isInInterlude = false;       // 是否处于间奏期间（应隐藏歌词）
        bool shouldShowNextPair = false;  // 是否应该显示下一对歌词（间奏结束前的指示灯期间）
        int nextPairLine1Index = -1;      // 下一对歌词的第一行索引
        
        // 隐藏延迟时间：歌词唱完后延迟一段时间再消失，避免突兀
        const int HideDelayMs = 2000;  // 2秒延迟
        
        if (IdleGapThresholdMs > 0 && lineIndex >= 0 && lineIndex < _lines.Count - 1)
        {
            var currentLine = _lines[lineIndex];
            var nextLine = _lines[lineIndex + 1];

            // 如果当前行已唱完
            if (position >= currentLine.EndTimeMs)
            {
                int timeSinceEnd = position - currentLine.EndTimeMs;  // 唱完后已过去的时间
                int gapToNext = nextLine.StartTimeMs - position;
                int totalGap = nextLine.StartTimeMs - currentLine.EndTimeMs;

                // 判断间隔是否超过阈值
                if (totalGap >= IdleGapThresholdMs)
                {
                    if (gapToNext > IndicatorDurationMs)
                    {
                        // 间奏期间（不在指示灯范围内）
                        // 但要等待 HideDelayMs 后才隐藏，避免突兀
                        if (timeSinceEnd >= HideDelayMs)
                        {
                            isInInterlude = true;
                        }
                        // 否则继续显示当前歌词（延迟隐藏期间）
                    }
                    else if (gapToNext > 0)
                    {
                        // 进入指示灯倒计时范围，应该显示下一对歌词
                        shouldShowNextPair = true;
                        nextPairLine1Index = lineIndex + 1;
                    }
                }
            }
        }

        // 如果处于间奏期间，隐藏歌词
        if (isInInterlude)
        {
            _line1.Text = string.Empty;
            _line1.Progress = 0;
            _line2.Text = string.Empty;
            _line2.Progress = 0;
            UpdateIndicator(_indicator1, 0);
            UpdateIndicator(_indicator2, 0);
            return;
        }

        // 检测行变化
        if (lineIndex != _currentLineIndex && lineIndex >= 0 && lineIndex < _lines.Count)
        {
            _currentLineIndex = lineIndex;
            LineChanged?.Invoke(this, _lines[lineIndex]);
        }
        else if (lineIndex >= 0)
        {
            _currentLineIndex = lineIndex;
        }

        // 成对显示模式 + 提前预览：
        // - 每两行为一组，同时显示在第一行和第二行位置
        // - 第一行唱完后，第二行在原位置继续唱
        // - 关键优化：当第二行剩余时间少于 NextLinePreviewMs 时，第一行提前显示下一句
        
        // 如果间奏结束后进入指示灯范围，强制使用下一对歌词
        int effectiveLineIndex = _currentLineIndex;
        if (shouldShowNextPair && nextPairLine1Index >= 0)
        {
            effectiveLineIndex = nextPairLine1Index;
        }
        
        int pairIndex = effectiveLineIndex >= 0 ? effectiveLineIndex / 2 : 0;
        int positionInPair = effectiveLineIndex >= 0 ? effectiveLineIndex % 2 : 0;

        int line1Index = pairIndex * 2;      // 组内第一行（上方，靠左）
        int line2Index = pairIndex * 2 + 1;  // 组内第二行（下方，靠右）
        int nextLine1Index = (pairIndex + 1) * 2;  // 下一对的第一行
        int prevLine2Index = pairIndex * 2 - 1;   // 上一对的第二行

        LyricLine? topLine = (line1Index >= 0 && line1Index < _lines.Count) ? _lines[line1Index] : null;
        LyricLine? bottomLine = (line2Index >= 0 && line2Index < _lines.Count) ? _lines[line2Index] : null;
        LyricLine? nextTopLine = (nextLine1Index >= 0 && nextLine1Index < _lines.Count) ? _lines[nextLine1Index] : null;
        LyricLine? prevBottomLine = (prevLine2Index >= 0 && prevLine2Index < _lines.Count) ? _lines[prevLine2Index] : null;

        // 判断是否应该提前预览下一句
        // 条件1：正在唱第二行且剩余时间少于 NextLinePreviewMs
        // 条件2：第二行已唱完但下一对还没开始（间奏期间继续显示预览）
        // 注意：如果是间奏后显示下一对，则不需要再预览
        // 重要：如果当前pair与下一pair之间有长间奏，也不应该预览，避免歌词"跳"一下
        bool shouldPreviewNext = false;
        if (!shouldShowNextPair && NextLinePreviewMs > 0 && positionInPair == 1 && bottomLine != null && nextTopLine != null)
        {
            // 检查当前pair第二行与下一pair第一行之间的间隔
            int gapToNextPair = nextTopLine.StartTimeMs - bottomLine.EndTimeMs;
            
            // 如果间隔超过阈值，说明会进入间奏，不应该预览
            // 应该保持当前双行显示，然后同时消失进入间奏
            bool hasLongInterlude = IdleGapThresholdMs > 0 && gapToNextPair >= IdleGapThresholdMs;
            
            if (!hasLongInterlude)
            {
                int msRemainingLine2 = bottomLine.EndTimeMs - position;

                // 条件1：还在唱第二行，剩余时间少于阈值
                bool nearEnd = msRemainingLine2 > 0 && msRemainingLine2 <= NextLinePreviewMs;

                // 条件2：第二行已唱完，但下一对还没开始（短间隔期间继续预览）
                bool inGap = msRemainingLine2 <= 0 && position < nextTopLine.StartTimeMs;

                shouldPreviewNext = nearEnd || inGap;
            }
        }

        // 更新第一行（上方，靠左）
        // 智能单行模式：如果上下两句间隔太长，进入单行模式
        bool shouldHideTopLine = false;
        bool isSingleLineMode = false;  // 是否处于单行模式（上下句间隔太长）
        bool shouldPromoteBottomToTop = false;  // 是否应该将第二行"顶"到第一行位置
        
        if (topLine != null && bottomLine != null && IdleGapThresholdMs > 0)
        {
            int gapBetweenLines = bottomLine.StartTimeMs - topLine.EndTimeMs;
            // 如果上下两句间隔超过阈值，进入单行模式
            if (gapBetweenLines >= IdleGapThresholdMs)
            {
                isSingleLineMode = true;
                // 如果正在唱第二行（positionInPair == 1），将其"顶"到第一行位置
                if (positionInPair == 1)
                {
                    shouldHideTopLine = true;  // 隐藏原本的第一行
                    shouldPromoteBottomToTop = true;  // 将第二行顶到第一行位置
                }
            }
        }
        
        // 位置连续性检测（交换模式）：
        // 如果前一pair是单行模式（顶行），当前pair需要交换line1和line2的显示位置
        // 这样预览在line2的歌词开始唱后仍然保持在line2位置
        bool shouldSwapLines = _displaySwapped; // 默认继承之前的交换状态
        
        if (IdleGapThresholdMs > 0 && prevBottomLine != null)
        {
            // 检查当前Pair与上一Pair的间隔
            int gapFromPrev = (topLine?.StartTimeMs ?? 0) - prevBottomLine.EndTimeMs;
            
            // 优化重置逻辑：
            // 不需要等到 IdleGapThresholdMs (5秒) 才重置
            // 只要间隔足够长（例如3秒，或者上一句已经消失），就应该重置为正常顺序
            // 这样可以更好地匹配硬字幕在新段落的布局重置
            int resetThreshold = Math.Min(IdleGapThresholdMs, 3000); 
            
            // 如果间隔很大（间奏/新段落），重置交换状态
            if (gapFromPrev >= resetThreshold)
            {
                shouldSwapLines = false;
                _displaySwapped = false;
            }
            // 如果不在单行模式，且之前没有交换，检查是否需要开始交换（因为上一Pair是单行模式）
            else if (!isSingleLineMode && !_displaySwapped)
            {
                // 检查上一pair的第二行和第一行之间的间隔
                int prevPairLine1Index = (pairIndex - 1) * 2;
                if (prevPairLine1Index >= 0 && prevPairLine1Index < _lines.Count)
                {
                    var prevPairLine1 = _lines[prevPairLine1Index];
                    int prevPairGap = prevBottomLine.StartTimeMs - prevPairLine1.EndTimeMs;
                    
                    // 如果上一pair是单行模式（间隔超过阈值），则进入交换模式
                    if (prevPairGap >= IdleGapThresholdMs)
                    {
                        shouldSwapLines = true;
                        _displaySwapped = true; // 锁定交换模式
                    }
                }
            }
        }

        // 注意：移除了之前的"强制重置"逻辑
        // 原因：当处于交换模式时，到达最后一对歌词不应该立即重置，
        // 否则会导致歌词位置突然交换，造成"闪现"效果。
        // 交换模式应该保持到当前这对歌词唱完。

        // 确定要显示的第一行（上方）
        // 优先级：1. 交换模式 2. 交换模式下的最后单行 3. 单行模式下的"顶行" 4. 预览下一句 5. 正常的topLine
        LyricLine? displayTop;
        bool isPromotedLine = false;  // 标记是否是"顶行"的歌词
        bool isSwappedMode = false;  // 标记是否是交换模式
        bool isLastSingleLineInSwapMode = false;  // 最后一对单行且处于交换模式，需要保持在line2

        if (shouldSwapLines && bottomLine != null)
        {
            // 交换模式：line1显示bottomLine（原本应该在line2的）
            displayTop = bottomLine;
            isSwappedMode = true;
        }
        else if (shouldSwapLines && bottomLine == null && topLine != null)
        {
            // 修复：交换模式下的最后一对单行歌词
            // 为了保持位置连续性（因为在预览时它在line2显示），
            // 这个单行应该继续在line2显示，line1显示上一行（已唱完状态）或空
            isLastSingleLineInSwapMode = true;
            displayTop = prevBottomLine;  // line1显示上一行（可能为null，会显示空）
        }
        else if (shouldPromoteBottomToTop && bottomLine != null)
        {
            // 单行模式：将第二行"顶"到第一行位置显示
            displayTop = bottomLine;
            isPromotedLine = true;
        }
        else if (shouldPreviewNext && nextTopLine != null)
        {
            displayTop = nextTopLine;
        }
        else
        {
            displayTop = topLine;
        }
        
        // 显示第一行：
        // - 正常情况：displayTop不为空且不需要隐藏
        // - 顶行模式：isPromotedLine为true，显示被顶上来的底行
        if (displayTop != null && (!shouldHideTopLine || isPromotedLine))
        {
            var role = GetRole(displayTop.Role);
            _line1.Text = displayTop.FullText;
            _line1.NormalFill = new SolidColorBrush(role.NormalColor);
            _line1.HighlightFill = CreateHighlightBrush(role.HighlightColor);
            _line1.Stroke = new SolidColorBrush(role.StrokeColor);
            _line1.FontFamily = LyricsFontFamily;
            _line1.FontSize = LyricsFontSize;
            _line1.StrokeThickness = LyricsStrokeThickness;
            _line1.LetterSpacing = LyricsLetterSpacing;

            // 第一行进度
            if (position < displayTop.StartTimeMs)
            {
                _line1.Progress = 0;  // 还没开始唱（包括提前预览的情况）
            }
            else if (position >= displayTop.EndTimeMs)
            {
                _line1.Progress = 1.0;  // 已经唱完
            }
            else
            {
                _line1.Progress = CalculateProgress(displayTop, position);  // 正在唱
            }

            // 指示灯：只有当前正在唱第一行时才显示倒计时，预览时不显示指示灯
            // 预览只是提前显示歌词文本，不需要倒计时提示
            // 但是：间奏后重新显示歌词时，应该显示指示灯
            if (shouldPreviewNext)
            {
                // 预览状态：不显示指示灯
                UpdateIndicator(_indicator1, 0);
            }
            else
            {
                int msUntilStart = displayTop.StartTimeMs - position;
                // 间奏后重新显示时，始终显示指示灯（因为这是经过长间隔后的重新开唱）
                // 否则只有在第一行位置且满足间隔条件时才显示
                // 但如果是单行模式（上下句间隔太长），不显示指示灯
                bool shouldShowIndicator = !isSingleLineMode && (shouldShowNextPair || ((positionInPair == 0) && ShouldShowIndicator(line1Index)));
                UpdateIndicator(_indicator1, shouldShowIndicator && msUntilStart > 0 ? msUntilStart : 0);
            }
        }
        else
        {
            _line1.Text = string.Empty;
            _line1.Progress = 0;
            UpdateIndicator(_indicator1, 0);
        }

        // 更新第二行（下方，靠右）
        // 智能单行/双行模式：如果第二行与第一行间隔太长，只显示当前行
        
        // === 延迟保留上一对第二行的逻辑 ===
        // 当刚切换到新pair的第一行时，如果上一对的第二行刚唱完，继续显示它
        // 这样避免歌词突然消失，过渡更自然
        LyricLine? displayBottom = bottomLine;  // 默认显示当前pair的第二行
        bool showingPrevBottomLine = false;     // 是否正在显示上一对的第二行
        
        if (positionInPair == 0 && prevBottomLine != null)
        {
            int timeSincePrevEnd = position - prevBottomLine.EndTimeMs;
            // 如果上一对的第二行刚唱完（在延迟时间内），继续显示它
            if (timeSincePrevEnd >= 0 && timeSincePrevEnd < HideDelayMs)
            {
                displayBottom = prevBottomLine;
                showingPrevBottomLine = true;
            }
        }
        
        bool shouldHideBottomLine = false;
        bool showPreviewInLine2 = false;  // 是否在line2显示预览（顶行模式时）

        // 交换模式下最后一对单行：topLine 应该显示在 line2
        if (isLastSingleLineInSwapMode && topLine != null)
        {
            // 最后一对只有一行，且之前是交换模式
            // 为了保持位置连续性，将这个单行显示在 line2
            displayBottom = topLine;
            showingPrevBottomLine = false;  // 不是延迟保留，是正在唱的行
        }
        // 交换模式：line2显示topLine（原本应该在line1的）
        else if (isSwappedMode && topLine != null)
        {
            // 如果处于预览下一句的状态（通常是BottomLine快唱完了）
            // 且下一句距离不远，则在Line2预览NextTopLine
            if (shouldPreviewNext && nextTopLine != null && bottomLine != null)
            {
                int gapToNext = nextTopLine.StartTimeMs - bottomLine.EndTimeMs;
                if (IdleGapThresholdMs <= 0 || gapToNext < IdleGapThresholdMs)
                {
                    displayBottom = nextTopLine;
                    showPreviewInLine2 = true;
                }
                else
                {
                    displayBottom = topLine;
                }
            }
            else
            {
                displayBottom = topLine;
            }
        }
        // 如果第二行已经被"顶"到第一行位置显示了
        else if (isPromotedLine)
        {
            // 检查是否可以在line2预览下一句歌词
            // 下一句是 nextTopLine（下一pair的第一行）
            if (nextTopLine != null)
            {
                int gapToNextLine = nextTopLine.StartTimeMs - bottomLine!.EndTimeMs;
                // 如果下一句距离不太远（不超过间奏阈值），就预览显示
                if (IdleGapThresholdMs <= 0 || gapToNextLine < IdleGapThresholdMs)
                {
                    displayBottom = nextTopLine;
                    showPreviewInLine2 = true;
                }
                else
                {
                    shouldHideBottomLine = true;  // 下一句太远，不预览
                }
            }
            else
            {
                shouldHideBottomLine = true;  // 没有下一句，隐藏line2
            }
        }
        else if (displayBottom != null && topLine != null && IdleGapThresholdMs > 0 && !showingPrevBottomLine)
        {
            int gapBetweenLines = displayBottom.StartTimeMs - topLine.EndTimeMs;
            int msUntilBottomStart = displayBottom.StartTimeMs - position;

            // 如果上下两句间隔超过阈值，且还没进入第二行的指示灯倒计时范围
            if (gapBetweenLines >= IdleGapThresholdMs && msUntilBottomStart > IndicatorDurationMs)
            {
                // 单行模式：当前行与下一行间隔太长
                // 优化：如果上一对的第二行存在，继续保留显示它（与视频硬字幕保持一致）
                if (prevBottomLine != null)
                {
                    displayBottom = prevBottomLine;
                    showingPrevBottomLine = true;  // 标记为保留显示
                }
                else
                {
                    shouldHideBottomLine = true;
                }
            }
        }
        
        if (displayBottom != null && !shouldHideBottomLine)
        {
            var role = GetRole(displayBottom.Role);
            _line2.Text = displayBottom.FullText;
            _line2.NormalFill = new SolidColorBrush(role.NormalColor);
            _line2.HighlightFill = CreateHighlightBrush(role.HighlightColor);
            _line2.Stroke = new SolidColorBrush(role.StrokeColor);
            _line2.FontFamily = LyricsFontFamily;
            _line2.FontSize = LyricsFontSize;
            _line2.StrokeThickness = LyricsStrokeThickness;
            _line2.LetterSpacing = LyricsLetterSpacing;

            // 第二行进度
            if (position < displayBottom.StartTimeMs)
            {
                _line2.Progress = 0;  // 还没开始唱
            }
            else if (position >= displayBottom.EndTimeMs)
            {
                _line2.Progress = 1.0;  // 已经唱完
            }
            else
            {
                _line2.Progress = CalculateProgress(displayBottom, position);  // 正在唱
            }

            // 指示灯逻辑
            // 如果正在显示上一对的第二行（延迟保留期间），或者显示预览，不显示指示灯
            if (showingPrevBottomLine || showPreviewInLine2)
            {
                UpdateIndicator(_indicator2, 0);
            }
            else
            {
                // 正常情况：只有正在唱第二行且还没开始时显示
                // 但如果是单行模式（上下句间隔太长），不显示指示灯
                int msUntilStart = displayBottom.StartTimeMs - position;
                bool shouldShowIndicator = !isSingleLineMode && (positionInPair == 1) && ShouldShowIndicator(line2Index);
                UpdateIndicator(_indicator2, shouldShowIndicator ? msUntilStart : 0);
            }
        }
        else
        {
            _line2.Text = string.Empty;
            _line2.Progress = 0;
            UpdateIndicator(_indicator2, 0);
        }
    }

    /// <summary>
    /// 更新指示灯倒计时显示
    /// </summary>
    /// <param name="indicator">指示灯容器（StackPanel）</param>
    /// <param name="msUntilStart">距离开始唱的毫秒数（负数或0表示已开始）</param>
    private void UpdateIndicator(FrameworkElement? indicator, int msUntilStart)
    {
        if (indicator == null)
            return;

        // 根据 IndicatorDurationMs 计算每个点代表的时间
        // 默认4000ms，4个点，每个点1000ms
        int totalDots = 4;
        int msPerDot = IndicatorDurationMs / totalDots;

        int visibleDots;
        if (msUntilStart <= 0)
        {
            visibleDots = 0;  // 已开始唱，隐藏指示灯
        }
        else if (msUntilStart > IndicatorDurationMs)
        {
            visibleDots = 0;  // 超过倒计时时长，不显示指示灯
        }
        else
        {
            // 计算应该显示几个点（向上取整）
            visibleDots = (int)Math.Ceiling((double)msUntilStart / msPerDot);
            visibleDots = Math.Min(visibleDots, totalDots);
        }

        // 设置整个指示灯容器的可见性
        indicator.Visibility = visibleDots > 0 ? Visibility.Visible : Visibility.Collapsed;

        // 设置每个圆点的可见性（从右到左消失）
        if (indicator is System.Windows.Controls.Panel panel)
        {
            for (int i = 0; i < panel.Children.Count; i++)
            {
                // 从右到左消失：第4个点先消失，然后第3个，以此类推
                // i=0 是最左边，i=3 是最右边
                // visibleDots=4 时，所有可见
                // visibleDots=3 时，i=3 隐藏
                // visibleDots=2 时，i=2,3 隐藏
                // ...
                bool shouldShow = i < visibleDots;
                panel.Children[i].Visibility = shouldShow ? Visibility.Visible : Visibility.Collapsed;
            }
        }
    }

    /// <summary>
    /// 创建高亮画刷（支持渐变或纯色）
    /// </summary>
    /// <param name="highlightColor">角色的高亮颜色</param>
    /// <returns>画刷</returns>
    private Brush CreateHighlightBrush(Color highlightColor)
    {
        if (!UseGradientHighlight)
        {
            // 不使用渐变，返回纯色画刷
            return new SolidColorBrush(highlightColor);
        }

        // 创建水平渐变画刷（从左到右）
        // 渐变效果：白色 → 高亮色，营造"流动感"
        var gradientBrush = new LinearGradientBrush
        {
            StartPoint = new Point(0, 0.5),
            EndPoint = new Point(1, 0.5)
        };

        // 渐变色标：
        // 0% - 起始颜色（白色，代表刚唱到的部分）
        // 100% - 结束颜色（高亮色，代表已唱过的部分）
        gradientBrush.GradientStops.Add(new GradientStop(HighlightGradientStartColor, 0.0));
        gradientBrush.GradientStops.Add(new GradientStop(highlightColor, 1.0));

        return gradientBrush;
    }

    /// <summary>
    /// 判断当前行是否应该显示指示灯
    /// </summary>
    /// <param name="lineIndex">当前行索引</param>
    /// <returns>是否应该显示指示灯</returns>
    private bool ShouldShowIndicator(int lineIndex)
    {
        // IndicatorGapThresholdMs = 0 表示始终显示指示灯
        if (IndicatorGapThresholdMs <= 0)
            return true;

        // 无效索引
        if (lineIndex < 0 || lineIndex >= _lines.Count)
            return false;

        // 第一行：视为间隔无限大，始终显示指示灯
        if (lineIndex == 0)
            return true;

        // 计算与上一行的间隔
        var currentLine = _lines[lineIndex];
        var previousLine = _lines[lineIndex - 1];
        var gap = currentLine.StartTimeMs - previousLine.EndTimeMs;

        // 间隔 >= 阈值才显示指示灯
        return gap >= IndicatorGapThresholdMs;
    }

    /// <summary>
    /// 重置动态角色缓存（每次加载新歌词时调用）
    /// </summary>
    private void ResetDynamicRoles()
    {
        _dynamicRoleCache.Clear();
        _dynamicColorIndex = 0;
    }

    /// <summary>
    /// 智能获取角色配置
    /// 优先级：用户手动配置 > 固定关键词匹配 > 动态分配
    /// 使用当前主题的颜色
    /// </summary>
    private LyricRole GetRole(string? roleId)
    {
        var theme = LyricRole.CurrentTheme;

        // 空角色ID：使用控件默认颜色
        if (string.IsNullOrEmpty(roleId))
        {
            return new LyricRole
            {
                Type = RoleType.Default,
                NormalColor = NormalColor,
                HighlightColor = HighlightColor,
                StrokeColor = StrokeColor
            };
        }

        // 优先检查用户手动配置
        if (_roles.TryGetValue(roleId, out var customRole))
            return customRole;

        // 去掉冒号后的清洁ID（用于匹配和缓存）
        var cleanId = roleId.TrimEnd('：', ':').Trim();

        // 检查动态缓存（同一歌手保持同一颜色）
        if (_dynamicRoleCache.TryGetValue(cleanId, out var cachedRole))
            return cachedRole;

        // 智能识别角色类型
        var roleType = LyricRole.IdentifyRoleType(roleId);

        // 根据角色类型和当前主题创建角色
        LyricRole result = roleType switch
        {
            RoleType.Male => new LyricRole
            {
                Id = "M",
                DisplayName = "男声",
                Type = RoleType.Male,
                NormalColor = Colors.White,
                HighlightColor = theme.MaleHighlight,
                StrokeColor = Colors.Black
            },
            RoleType.Female => new LyricRole
            {
                Id = "F",
                DisplayName = "女声",
                Type = RoleType.Female,
                NormalColor = Colors.White,
                HighlightColor = theme.FemaleHighlight,
                StrokeColor = Colors.Black
            },
            RoleType.Duet => new LyricRole
            {
                Id = "D",
                DisplayName = "合唱",
                Type = RoleType.Duet,
                NormalColor = Colors.White,
                HighlightColor = theme.DuetHighlight,
                StrokeColor = Colors.Black
            },
            RoleType.Dynamic => new LyricRole
            {
                Id = cleanId,
                DisplayName = cleanId,
                Type = RoleType.Dynamic,
                NormalColor = Colors.White,
                HighlightColor = theme.DynamicPool[_dynamicColorIndex++ % theme.DynamicPool.Length],
                StrokeColor = Colors.Black
            },
            _ => new LyricRole
            {
                Type = RoleType.Default,
                NormalColor = NormalColor,
                HighlightColor = HighlightColor,
                StrokeColor = StrokeColor
            }
        };

        // 缓存动态角色（保证同一歌手颜色一致）
        if (roleType == RoleType.Dynamic)
        {
            _dynamicRoleCache[cleanId] = result;
        }

        return result;
    }

    private int FindCurrentLineIndex(int position)
    {
        if (_lines.Count == 0)
            return -1;

        // 二分查找
        int left = 0, right = _lines.Count - 1;
        int result = -1;

        while (left <= right)
        {
            int mid = (left + right) / 2;
            var line = _lines[mid];

            if (position >= line.StartTimeMs)
            {
                result = mid;
                left = mid + 1;
            }
            else
            {
                right = mid - 1;
            }
        }

        // 验证是否在行的时间范围内
        if (result >= 0)
        {
            var line = _lines[result];
            if (position > line.EndTimeMs)
            {
                // 已超过当前行，但还没到下一行
                if (result + 1 < _lines.Count && position < _lines[result + 1].StartTimeMs)
                {
                    return result; // 保持在当前行
                }
            }
        }

        return result;
    }

    private double CalculateProgress(LyricLine line, int position)
    {
        if (line.Words.Count == 0)
        {
            // 没有逐字信息，按时间线性计算
            var elapsed = position - line.StartTimeMs;
            return Math.Clamp((double)elapsed / line.DurationMs, 0, 1);
        }

        // 计算逐字进度
        double totalWidth = 0;
        double highlightWidth = 0;

        foreach (var word in line.Words)
        {
            var wordWidth = word.Text.Length; // 简化：用字符数代替实际宽度

            if (position >= word.AbsoluteEndMs)
            {
                // 已完全唱过
                highlightWidth += wordWidth;
            }
            else if (position >= word.AbsoluteStartMs)
            {
                // 正在唱
                var wordElapsed = position - word.AbsoluteStartMs;
                var wordProgress = Math.Clamp((double)wordElapsed / word.DurationMs, 0, 1);
                highlightWidth += wordWidth * wordProgress;
            }

            totalWidth += wordWidth;
        }

        return totalWidth > 0 ? highlightWidth / totalWidth : 0;
    }

    #endregion
}
