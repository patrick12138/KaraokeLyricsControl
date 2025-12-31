using System.Globalization;
using System.Windows;
using System.Windows.Media;

namespace KaraokeLyricsControl.Controls;

/// <summary>
/// 卡拉OK文字控件 - 逐字变色 + 描边变色 + 阴影效果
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

    /// <summary>未唱部分描边画刷（默认黑色）</summary>
    public static readonly DependencyProperty StrokeProperty =
        DependencyProperty.Register(nameof(Stroke), typeof(Brush), typeof(KaraokeTextBlock),
            new FrameworkPropertyMetadata(Brushes.Black, FrameworkPropertyMetadataOptions.AffectsRender));

    /// <summary>已唱部分描边画刷（默认白色）</summary>
    public static readonly DependencyProperty HighlightStrokeProperty =
        DependencyProperty.Register(nameof(HighlightStroke), typeof(Brush), typeof(KaraokeTextBlock),
            new FrameworkPropertyMetadata(Brushes.White, FrameworkPropertyMetadataOptions.AffectsRender));

    /// <summary>描边粗细</summary>
    public static readonly DependencyProperty StrokeThicknessProperty =
        DependencyProperty.Register(nameof(StrokeThickness), typeof(double), typeof(KaraokeTextBlock),
            new FrameworkPropertyMetadata(3.0, FrameworkPropertyMetadataOptions.AffectsRender));

    /// <summary>字体大小</summary>
    public static readonly DependencyProperty FontSizeProperty =
        DependencyProperty.Register(nameof(FontSize), typeof(double), typeof(KaraokeTextBlock),
            new FrameworkPropertyMetadata(48.0, FrameworkPropertyMetadataOptions.AffectsRender | FrameworkPropertyMetadataOptions.AffectsMeasure,
                OnTextChanged));

    /// <summary>字体</summary>
    public static readonly DependencyProperty FontFamilyProperty =
        DependencyProperty.Register(nameof(FontFamily), typeof(FontFamily), typeof(KaraokeTextBlock),
            new FrameworkPropertyMetadata(new FontFamily("Source Han Sans SC Heavy, Source Han Sans SC, Noto Sans CJK SC, Microsoft YaHei"), FrameworkPropertyMetadataOptions.AffectsRender | FrameworkPropertyMetadataOptions.AffectsMeasure,
                OnTextChanged));

    /// <summary>是否启用阴影</summary>
    public static readonly DependencyProperty EnableShadowProperty =
        DependencyProperty.Register(nameof(EnableShadow), typeof(bool), typeof(KaraokeTextBlock),
            new FrameworkPropertyMetadata(true, FrameworkPropertyMetadataOptions.AffectsRender));

    /// <summary>阴影颜色</summary>
    public static readonly DependencyProperty ShadowColorProperty =
        DependencyProperty.Register(nameof(ShadowColor), typeof(Color), typeof(KaraokeTextBlock),
            new FrameworkPropertyMetadata(Color.FromArgb(220, 0, 0, 0), FrameworkPropertyMetadataOptions.AffectsRender));

    /// <summary>阴影X偏移</summary>
    public static readonly DependencyProperty ShadowOffsetXProperty =
        DependencyProperty.Register(nameof(ShadowOffsetX), typeof(double), typeof(KaraokeTextBlock),
            new FrameworkPropertyMetadata(4.0, FrameworkPropertyMetadataOptions.AffectsRender));

    /// <summary>阴影Y偏移</summary>
    public static readonly DependencyProperty ShadowOffsetYProperty =
        DependencyProperty.Register(nameof(ShadowOffsetY), typeof(double), typeof(KaraokeTextBlock),
            new FrameworkPropertyMetadata(4.0, FrameworkPropertyMetadataOptions.AffectsRender));

    /// <summary>阴影模糊半径（通过多层绘制模拟）</summary>
    public static readonly DependencyProperty ShadowBlurRadiusProperty =
        DependencyProperty.Register(nameof(ShadowBlurRadius), typeof(double), typeof(KaraokeTextBlock),
            new FrameworkPropertyMetadata(1.0, FrameworkPropertyMetadataOptions.AffectsRender));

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

    /// <summary>
    /// 已唱部分的描边颜色（默认白色）
    /// 当歌词高亮时，描边从黑色变为白色
    /// </summary>
    public Brush HighlightStroke
    {
        get => (Brush)GetValue(HighlightStrokeProperty);
        set => SetValue(HighlightStrokeProperty, value);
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

    /// <summary>是否启用阴影效果</summary>
    public bool EnableShadow
    {
        get => (bool)GetValue(EnableShadowProperty);
        set => SetValue(EnableShadowProperty, value);
    }

    /// <summary>阴影颜色（默认半透明黑色）</summary>
    public Color ShadowColor
    {
        get => (Color)GetValue(ShadowColorProperty);
        set => SetValue(ShadowColorProperty, value);
    }

    /// <summary>阴影X偏移（向右为正）</summary>
    public double ShadowOffsetX
    {
        get => (double)GetValue(ShadowOffsetXProperty);
        set => SetValue(ShadowOffsetXProperty, value);
    }

    /// <summary>阴影Y偏移（向下为正）</summary>
    public double ShadowOffsetY
    {
        get => (double)GetValue(ShadowOffsetYProperty);
        set => SetValue(ShadowOffsetYProperty, value);
    }

    /// <summary>阴影模糊半径</summary>
    public double ShadowBlurRadius
    {
        get => (double)GetValue(ShadowBlurRadiusProperty);
        set => SetValue(ShadowBlurRadiusProperty, value);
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
        // 考虑描边和阴影的额外空间
        var stroke = StrokeThickness;
        var shadowExtra = EnableShadow ? Math.Max(ShadowOffsetX, ShadowOffsetY) + ShadowBlurRadius : 0;
        return new Size(bounds.Width + stroke * 2 + bounds.X + shadowExtra, bounds.Height + stroke * 2 + bounds.Y + shadowExtra);
    }

    protected override void OnRender(DrawingContext dc)
    {
        if (string.IsNullOrEmpty(Text))
            return;

        EnsureGeometry();
        if (_cachedGeometry == null)
            return;

        var bounds = _cachedGeometry.Bounds;
        var totalWidth = bounds.Width;
        var clipWidth = totalWidth * Math.Clamp(Progress, 0, 1);

        // 平移到考虑描边的位置
        var offsetX = StrokeThickness - bounds.X;
        var offsetY = StrokeThickness - bounds.Y;
        dc.PushTransform(new TranslateTransform(offsetX, offsetY));

        // 1. 绘制阴影层（如果启用）
        if (EnableShadow)
        {
            DrawShadow(dc, bounds);
        }

        // 创建描边画笔
        var normalStrokePen = new Pen(Stroke, StrokeThickness)
        {
            LineJoin = PenLineJoin.Round
        };
        normalStrokePen.Freeze();

        var highlightStrokePen = new Pen(HighlightStroke, StrokeThickness)
        {
            LineJoin = PenLineJoin.Round
        };
        highlightStrokePen.Freeze();

        // 2. 绘制未唱部分描边（黑色）- 完整绘制
        dc.DrawGeometry(null, normalStrokePen, _cachedGeometry);

        // 3. 绘制未唱部分填充（白色）- 完整绘制
        dc.DrawGeometry(NormalFill, null, _cachedGeometry);

        // 4. 绘制已唱部分（描边变白色 + 高亮填充）
        if (clipWidth > 0)
        {
            // 描边向外延伸 StrokeThickness/2，裁剪区域左右两侧都需扩展
            var halfStroke = StrokeThickness / 2;
            var clipRect = new RectangleGeometry(new Rect(
                bounds.X - halfStroke, bounds.Y - 10, 
                clipWidth + halfStroke * 2, bounds.Height + 20));
            dc.PushClip(clipRect);

            // 已唱部分描边（白色）
            dc.DrawGeometry(null, highlightStrokePen, _cachedGeometry);

            // 已唱部分填充（高亮色）
            dc.DrawGeometry(HighlightFill, null, _cachedGeometry);

            dc.Pop(); // clipRect
        }

        dc.Pop(); // TranslateTransform
    }

    /// <summary>
    /// 绘制阴影效果（通过多层偏移绘制模拟模糊）
    /// </summary>
    private void DrawShadow(DrawingContext dc, Rect bounds)
    {
        var blurRadius = ShadowBlurRadius;
        var layers = (int)Math.Max(1, blurRadius);

        for (int i = layers; i >= 0; i--)
        {
            // 计算当前层的透明度（外层更透明）
            var alpha = (byte)(ShadowColor.A * (1.0 - (double)i / (layers + 1)));
            var layerColor = Color.FromArgb(alpha, ShadowColor.R, ShadowColor.G, ShadowColor.B);
            var shadowBrush = new SolidColorBrush(layerColor);
            shadowBrush.Freeze();

            // 计算偏移（外层偏移更大）
            var layerOffset = 1.0 + (double)i / layers * blurRadius;
            var offsetX = ShadowOffsetX * layerOffset / blurRadius;
            var offsetY = ShadowOffsetY * layerOffset / blurRadius;

            dc.PushTransform(new TranslateTransform(offsetX, offsetY));
            dc.DrawGeometry(shadowBrush, null, _cachedGeometry);
            dc.Pop();
        }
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
