using System.Globalization;
using System.Windows;
using System.Windows.Media;

namespace KaraokeLyricsControl.Controls;

/// <summary>
/// 卡拉OK文字控件 - 逐字变色 + 描边效果
/// </summary>
public class KaraokeTextBlock : FrameworkElement
{
    #region Dependency Properties

    /// <summary>文本内容</summary>
    public static readonly DependencyProperty TextProperty =
        DependencyProperty.Register(nameof(Text), typeof(string), typeof(KaraokeTextBlock),
            new FrameworkPropertyMetadata(string.Empty, FrameworkPropertyMetadataOptions.AffectsRender | FrameworkPropertyMetadataOptions.AffectsMeasure,
                OnTextChanged));

    /// <summary>进度 (0-1)</summary>
    public static readonly DependencyProperty ProgressProperty =
        DependencyProperty.Register(nameof(Progress), typeof(double), typeof(KaraokeTextBlock),
            new FrameworkPropertyMetadata(0.0, FrameworkPropertyMetadataOptions.AffectsRender));

    /// <summary>未唱部分填充色</summary>
    public static readonly DependencyProperty NormalFillProperty =
        DependencyProperty.Register(nameof(NormalFill), typeof(Brush), typeof(KaraokeTextBlock),
            new FrameworkPropertyMetadata(Brushes.White, FrameworkPropertyMetadataOptions.AffectsRender));

    /// <summary>已唱部分填充色（高亮）</summary>
    public static readonly DependencyProperty HighlightFillProperty =
        DependencyProperty.Register(nameof(HighlightFill), typeof(Brush), typeof(KaraokeTextBlock),
            new FrameworkPropertyMetadata(Brushes.Yellow, FrameworkPropertyMetadataOptions.AffectsRender));

    /// <summary>描边画刷</summary>
    public static readonly DependencyProperty StrokeProperty =
        DependencyProperty.Register(nameof(Stroke), typeof(Brush), typeof(KaraokeTextBlock),
            new FrameworkPropertyMetadata(Brushes.Black, FrameworkPropertyMetadataOptions.AffectsRender));

    /// <summary>描边粗细</summary>
    public static readonly DependencyProperty StrokeThicknessProperty =
        DependencyProperty.Register(nameof(StrokeThickness), typeof(double), typeof(KaraokeTextBlock),
            new FrameworkPropertyMetadata(2.0, FrameworkPropertyMetadataOptions.AffectsRender));

    /// <summary>字体大小</summary>
    public static readonly DependencyProperty FontSizeProperty =
        DependencyProperty.Register(nameof(FontSize), typeof(double), typeof(KaraokeTextBlock),
            new FrameworkPropertyMetadata(48.0, FrameworkPropertyMetadataOptions.AffectsRender | FrameworkPropertyMetadataOptions.AffectsMeasure,
                OnTextChanged));

    /// <summary>字体</summary>
    public static readonly DependencyProperty FontFamilyProperty =
        DependencyProperty.Register(nameof(FontFamily), typeof(FontFamily), typeof(KaraokeTextBlock),
            new FrameworkPropertyMetadata(new FontFamily("Microsoft YaHei"), FrameworkPropertyMetadataOptions.AffectsRender | FrameworkPropertyMetadataOptions.AffectsMeasure,
                OnTextChanged));

    #endregion

    #region Properties

    public string Text
    {
        get => (string)GetValue(TextProperty);
        set => SetValue(TextProperty, value);
    }

    public double Progress
    {
        get => (double)GetValue(ProgressProperty);
        set => SetValue(ProgressProperty, value);
    }

    public Brush NormalFill
    {
        get => (Brush)GetValue(NormalFillProperty);
        set => SetValue(NormalFillProperty, value);
    }

    public Brush HighlightFill
    {
        get => (Brush)GetValue(HighlightFillProperty);
        set => SetValue(HighlightFillProperty, value);
    }

    public Brush Stroke
    {
        get => (Brush)GetValue(StrokeProperty);
        set => SetValue(StrokeProperty, value);
    }

    public double StrokeThickness
    {
        get => (double)GetValue(StrokeThicknessProperty);
        set => SetValue(StrokeThicknessProperty, value);
    }

    public double FontSize
    {
        get => (double)GetValue(FontSizeProperty);
        set => SetValue(FontSizeProperty, value);
    }

    public FontFamily FontFamily
    {
        get => (FontFamily)GetValue(FontFamilyProperty);
        set => SetValue(FontFamilyProperty, value);
    }

    #endregion

    #region Cached Geometry

    private Geometry? _cachedGeometry;
    private string _cachedText = string.Empty;
    private double _cachedFontSize;
    private FontFamily? _cachedFontFamily;
    private Size _cachedSize;

    #endregion

    private static void OnTextChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is KaraokeTextBlock control)
        {
            control.InvalidateGeometryCache();
        }
    }

    private void InvalidateGeometryCache()
    {
        _cachedGeometry = null;
        InvalidateMeasure();
        InvalidateVisual();
    }

    protected override Size MeasureOverride(Size availableSize)
    {
        EnsureGeometry();
        if (_cachedGeometry == null)
            return Size.Empty;

        var bounds = _cachedGeometry.Bounds;
        // 考虑描边的额外空间
        var stroke = StrokeThickness;
        return new Size(bounds.Width + stroke * 2 + bounds.X, bounds.Height + stroke * 2 + bounds.Y);
    }

    protected override void OnRender(DrawingContext dc)
    {
        if (string.IsNullOrEmpty(Text))
            return;

        EnsureGeometry();
        if (_cachedGeometry == null)
            return;

        var strokePen = new Pen(Stroke, StrokeThickness)
        {
            LineJoin = PenLineJoin.Round
        };
        strokePen.Freeze();

        var bounds = _cachedGeometry.Bounds;
        var totalWidth = bounds.Width;
        var clipWidth = totalWidth * Math.Clamp(Progress, 0, 1);

        // 平移到考虑描边的位置
        var offsetX = StrokeThickness - bounds.X;
        var offsetY = StrokeThickness - bounds.Y;
        dc.PushTransform(new TranslateTransform(offsetX, offsetY));

        // 1. 绘制描边
        dc.DrawGeometry(null, strokePen, _cachedGeometry);

        // 2. 绘制未唱部分（完整填充）
        dc.DrawGeometry(NormalFill, null, _cachedGeometry);

        // 3. 绘制已唱部分（裁剪区域）
        if (clipWidth > 0)
        {
            var clipRect = new RectangleGeometry(new Rect(bounds.X, bounds.Y - 10, clipWidth, bounds.Height + 20));
            dc.PushClip(clipRect);
            dc.DrawGeometry(HighlightFill, null, _cachedGeometry);
            dc.Pop();
        }

        dc.Pop(); // TranslateTransform
    }

    private void EnsureGeometry()
    {
        var text = Text ?? string.Empty;
        var fontSize = FontSize;
        var fontFamily = FontFamily;

        // 检查缓存是否有效
        if (_cachedGeometry != null &&
            _cachedText == text &&
            Math.Abs(_cachedFontSize - fontSize) < 0.01 &&
            _cachedFontFamily == fontFamily)
        {
            return;
        }

        // 重新创建几何图形
        if (string.IsNullOrEmpty(text))
        {
            _cachedGeometry = null;
            _cachedSize = Size.Empty;
        }
        else
        {
            var formattedText = new FormattedText(
                text,
                CultureInfo.CurrentCulture,
                FlowDirection.LeftToRight,
                new Typeface(fontFamily, FontStyles.Normal, FontWeights.Bold, FontStretches.Normal),
                fontSize,
                Brushes.Black,
                VisualTreeHelper.GetDpi(this).PixelsPerDip);

            _cachedGeometry = formattedText.BuildGeometry(new Point(0, 0));
            _cachedGeometry.Freeze();
            _cachedSize = new Size(formattedText.Width, formattedText.Height);
        }

        _cachedText = text;
        _cachedFontSize = fontSize;
        _cachedFontFamily = fontFamily;
    }
}
