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

    /// <summary>默认高亮颜色</summary>
    public static readonly DependencyProperty HighlightColorProperty =
        DependencyProperty.Register(nameof(HighlightColor), typeof(Color), typeof(KaraokeLyricsControl),
            new PropertyMetadata(Colors.Yellow));

    /// <summary>描边颜色</summary>
    public static readonly DependencyProperty StrokeColorProperty =
        DependencyProperty.Register(nameof(StrokeColor), typeof(Color), typeof(KaraokeLyricsControl),
            new PropertyMetadata(Colors.Black));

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
        // 初始化默认角色
        _roles["M"] = LyricRole.Male;
        _roles["F"] = LyricRole.Female;
        _roles["D"] = LyricRole.Duet;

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
        var (metadata, lines) = KscParser.ParseFile(filePath);
        _metadata = metadata;
        _lines = lines;
        Duration = metadata.Total > 0 ? metadata.Total : (lines.LastOrDefault()?.EndTimeMs ?? 0);
        _currentLineIndex = -1;
        UpdateDisplay();
    }

    /// <summary>
    /// 加载 KRC 文件
    /// </summary>
    public void LoadKrcFile(string filePath)
    {
        var (metadata, lines) = KrcParser.ParseFile(filePath);
        _metadata = metadata;
        _lines = lines;
        Duration = metadata.Total > 0 ? metadata.Total : (lines.LastOrDefault()?.EndTimeMs ?? 0);
        _currentLineIndex = -1;
        UpdateDisplay();
    }

    /// <summary>
    /// 加载 KRC 内容
    /// </summary>
    public void LoadKrcContent(string content)
    {
        var decrypted = content;
        // 如果是加密内容，尝试解密
        if (content.StartsWith("krc1"))
        {
            decrypted = KrcDecryptor.Decrypt(System.Text.Encoding.UTF8.GetBytes(content));
        }

        var (metadata, lines) = KrcParser.Parse(decrypted);
        _metadata = metadata;
        _lines = lines;
        Duration = metadata.Total > 0 ? metadata.Total : (lines.LastOrDefault()?.EndTimeMs ?? 0);
        _currentLineIndex = -1;
        UpdateDisplay();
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

        var position = Position;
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

        // 确定当前行和下一行
        LyricLine? currentLine = null;
        LyricLine? nextLine = null;

        if (_currentLineIndex >= 0 && _currentLineIndex < _lines.Count)
        {
            currentLine = _lines[_currentLineIndex];
            if (_currentLineIndex + 1 < _lines.Count)
            {
                nextLine = _lines[_currentLineIndex + 1];
            }
        }

        // 双行交替显示逻辑
        var isOddLine = _currentLineIndex % 2 == 0;
        var activeLine = isOddLine ? _line1 : _line2;
        var inactiveLine = isOddLine ? _line2 : _line1;
        var activeIndicator = isOddLine ? _indicator1 : _indicator2;
        var inactiveIndicator = isOddLine ? _indicator2 : _indicator1;

        // 更新当前行
        if (currentLine != null)
        {
            var role = GetRole(currentLine.Role);
            activeLine.Text = currentLine.FullText;
            activeLine.NormalFill = new SolidColorBrush(role.NormalColor);
            activeLine.HighlightFill = new SolidColorBrush(role.HighlightColor);
            activeLine.Stroke = new SolidColorBrush(role.StrokeColor);
            activeLine.FontSize = LyricsFontSize;
            activeLine.StrokeThickness = LyricsStrokeThickness;
            activeLine.Progress = CalculateProgress(currentLine, position);

            if (activeIndicator != null)
                activeIndicator.Visibility = Visibility.Visible;
        }
        else
        {
            activeLine.Text = string.Empty;
            activeLine.Progress = 0;
            if (activeIndicator != null)
                activeIndicator.Visibility = Visibility.Collapsed;
        }

        // 更新下一行（预览）
        if (nextLine != null)
        {
            var role = GetRole(nextLine.Role);
            inactiveLine.Text = nextLine.FullText;
            inactiveLine.NormalFill = new SolidColorBrush(role.NormalColor);
            inactiveLine.HighlightFill = new SolidColorBrush(role.HighlightColor);
            inactiveLine.Stroke = new SolidColorBrush(role.StrokeColor);
            inactiveLine.FontSize = LyricsFontSize;
            inactiveLine.StrokeThickness = LyricsStrokeThickness;
            inactiveLine.Progress = 0;

            if (inactiveIndicator != null)
                inactiveIndicator.Visibility = Visibility.Collapsed;
        }
        else
        {
            inactiveLine.Text = string.Empty;
            inactiveLine.Progress = 0;
            if (inactiveIndicator != null)
                inactiveIndicator.Visibility = Visibility.Collapsed;
        }
    }

    private LyricRole GetRole(string? roleId)
    {
        if (string.IsNullOrEmpty(roleId))
        {
            return new LyricRole
            {
                NormalColor = NormalColor,
                HighlightColor = HighlightColor,
                StrokeColor = StrokeColor
            };
        }

        if (_roles.TryGetValue(roleId, out var role))
            return role;

        return LyricRole.Default;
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
