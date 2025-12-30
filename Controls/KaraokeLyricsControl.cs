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

    #region Template Parts

    private KaraokeTextBlock? _line1;
    private KaraokeTextBlock? _line2;
    private FrameworkElement? _indicator1;
    private FrameworkElement? _indicator2;

    #endregion

    #region Private Fields

    private readonly MediaPlayer _mediaPlayer = new();
    private readonly DispatcherTimer _timer;
    private List<LyricLine> _lines = new();
    private KrcMetadata? _metadata;
    private int _currentLineIndex = -1;
    private Dictionary<string, LyricRole> _roles = new();

    /// <summary>动态角色颜色分配（每次加载歌词重置）</summary>
    private Dictionary<string, LyricRole> _dynamicRoleCache = new();
    private int _dynamicColorIndex = 0;

    #endregion

    #region Dependency Properties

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
            new PropertyMetadata(48.0));

    /// <summary>描边粗细</summary>
    public static readonly DependencyProperty LyricsStrokeThicknessProperty =
        DependencyProperty.Register(nameof(LyricsStrokeThickness), typeof(double), typeof(KaraokeLyricsControl),
            new PropertyMetadata(2.0));

    /// <summary>默认未唱颜色</summary>
    public static readonly DependencyProperty NormalColorProperty =
        DependencyProperty.Register(nameof(NormalColor), typeof(Color), typeof(KaraokeLyricsControl),
            new PropertyMetadata(Colors.White));

    /// <summary>默认高亮颜色（KTV风格深蓝色）</summary>
    public static readonly DependencyProperty HighlightColorProperty =
        DependencyProperty.Register(nameof(HighlightColor), typeof(Color), typeof(KaraokeLyricsControl),
            new PropertyMetadata(Color.FromRgb(0x1E, 0x5A, 0xAF))); // #1E5AAF 深蓝色

    /// <summary>描边颜色</summary>
    public static readonly DependencyProperty StrokeColorProperty =
        DependencyProperty.Register(nameof(StrokeColor), typeof(Color), typeof(KaraokeLyricsControl),
            new PropertyMetadata(Colors.Black));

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

    #endregion

    #region Properties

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

    public double LyricsStrokeThickness
    {
        get => (double)GetValue(LyricsStrokeThicknessProperty);
        set => SetValue(LyricsStrokeThicknessProperty, value);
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

    #region Events

    public event EventHandler<int>? PositionChanged;
    public event EventHandler<LyricLine>? LineChanged;
    public event EventHandler? PlaybackEnded;

    #endregion

    #region Constructor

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

    #region Template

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

    #region Public Methods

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

    #endregion

    #region Private Methods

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

        var lineIndex = FindCurrentLineIndex(position);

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

        // 当前行 + 预览行 模式：
        // - 上方显示当前正在唱的行（带高亮进度）
        // - 下方显示下一行预览（不高亮）
        int currentIndex = _currentLineIndex >= 0 ? _currentLineIndex : 0;
        int nextIndex = currentIndex + 1;

        LyricLine? currentLine = (currentIndex >= 0 && currentIndex < _lines.Count) ? _lines[currentIndex] : null;
        LyricLine? nextLine = (nextIndex >= 0 && nextIndex < _lines.Count) ? _lines[nextIndex] : null;

        // 更新第一行（上方）- 当前正在唱的行
        if (currentLine != null)
        {
            var role = GetRole(currentLine.Role);
            _line1.Text = currentLine.FullText;
            _line1.NormalFill = new SolidColorBrush(role.NormalColor);
            _line1.HighlightFill = new SolidColorBrush(role.HighlightColor);
            _line1.Stroke = new SolidColorBrush(role.StrokeColor);
            _line1.FontSize = LyricsFontSize;
            _line1.StrokeThickness = LyricsStrokeThickness;

            // 计算当前行的高亮进度
            if (position < currentLine.StartTimeMs)
            {
                _line1.Progress = 0;  // 还没开始唱
            }
            else if (position >= currentLine.EndTimeMs)
            {
                _line1.Progress = 1.0;  // 已经唱完
            }
            else
            {
                _line1.Progress = CalculateProgress(currentLine, position);  // 正在唱
            }

            // 指示灯倒计时逻辑：
            // 只有当与上一行的间隔 >= IndicatorGapThresholdMs 时才显示指示灯
            // 第一行（没有上一行）视为间隔无限大，始终显示指示灯
            int msUntilStart = currentLine.StartTimeMs - position;
            bool shouldShowIndicator = ShouldShowIndicator(currentIndex);
            UpdateIndicator(_indicator1, shouldShowIndicator ? msUntilStart : 0);
        }
        else
        {
            _line1.Text = string.Empty;
            _line1.Progress = 0;
            UpdateIndicator(_indicator1, 0);
        }

        // 更新第二行（下方）- 下一行预览（不高亮）
        if (nextLine != null)
        {
            var role = GetRole(nextLine.Role);
            _line2.Text = nextLine.FullText;
            _line2.NormalFill = new SolidColorBrush(role.NormalColor);
            _line2.HighlightFill = new SolidColorBrush(role.HighlightColor);
            _line2.Stroke = new SolidColorBrush(role.StrokeColor);
            _line2.FontSize = LyricsFontSize;
            _line2.StrokeThickness = LyricsStrokeThickness;

            // 预览行：不高亮（Progress = 0）
            _line2.Progress = 0;

            // 预览行不显示指示灯
            UpdateIndicator(_indicator2, 0);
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
    /// </summary>
    private LyricRole GetRole(string? roleId)
    {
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

        LyricRole result = roleType switch
        {
            RoleType.Male => LyricRole.Male,
            RoleType.Female => LyricRole.Female,
            RoleType.Duet => LyricRole.Duet,
            RoleType.Dynamic => LyricRole.CreateDynamic(cleanId, _dynamicColorIndex++),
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
