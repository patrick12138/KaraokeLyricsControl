using System.Globalization;
using System.Windows;
using System.Windows.Media;

namespace KaraokeLyricsControl.Controls;

/// <summary>
/// 卡拉OK文字控件 - 逐字变色 + 描边变色 + 阴影效果
/// </summary>
public class KaraokeTextBlock : FrameworkElement
{
    #region 构造函数
    
    static KaraokeTextBlock()
    {
        // 默认启用边界裁剪，避免渲染内容超出控件范围造成残留
        ClipToBoundsProperty.OverrideMetadata(typeof(KaraokeTextBlock), 
            new FrameworkPropertyMetadata(true));
    }
    
    #endregion
    
    #region 依赖属性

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

    /// <summary>字间距（像素）</summary>
    public static readonly DependencyProperty LetterSpacingProperty =
        DependencyProperty.Register(nameof(LetterSpacing), typeof(double), typeof(KaraokeTextBlock),
            new FrameworkPropertyMetadata(0.0, FrameworkPropertyMetadataOptions.AffectsRender | FrameworkPropertyMetadataOptions.AffectsMeasure,
                OnTextChanged));

    #endregion

    #region 属性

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

    /// <summary>
    /// 字间距（像素）
    /// 设置歌词文字之间的额外间距，默认为0
    /// </summary>
    public double LetterSpacing
    {
        get => (double)GetValue(LetterSpacingProperty);
        set => SetValue(LetterSpacingProperty, value);
    }

    #endregion

    #region 几何缓存

    private Geometry? _cachedGeometry;
    private string _cachedText = string.Empty;
    private double _cachedFontSize;
    private FontFamily? _cachedFontFamily;
    private double _cachedLetterSpacing;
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
        // 直接重建几何，而不是设为 null
        // 这样可以确保在渲染时几何始终有效，避免闪烁
        RebuildGeometry();
        InvalidateMeasure();
        InvalidateVisual();
    }
    
    /// <summary>
    /// 强制重建几何缓存
    /// </summary>
    private void RebuildGeometry()
    {
        var text = Text ?? string.Empty;
        var fontSize = FontSize;
        var fontFamily = FontFamily;
        var letterSpacing = LetterSpacing;
        
        if (string.IsNullOrEmpty(text))
        {
            _cachedGeometry = null;
            _cachedSize = Size.Empty;
        }
        else
        {
            // 安全获取 DPI，如果控件未附加到可视化树则使用默认值
            double pixelsPerDip = 1.0;
            try
            {
                if (PresentationSource.FromVisual(this) != null)
                {
                    pixelsPerDip = VisualTreeHelper.GetDpi(this).PixelsPerDip;
                }
            }
            catch
            {
                // 忽略异常，使用默认 DPI
            }
            
            // 如果没有字间距，使用原来的简单方式
            if (Math.Abs(letterSpacing) < 0.01)
            {
                var formattedText = new FormattedText(
                    text,
                    CultureInfo.CurrentCulture,
                    FlowDirection.LeftToRight,
                    new Typeface(fontFamily, FontStyles.Normal, FontWeights.Bold, FontStretches.Normal),
                    fontSize,
                    Brushes.Black,
                    pixelsPerDip);

                _cachedGeometry = formattedText.BuildGeometry(new Point(0, 0));
                _cachedGeometry.Freeze();
                _cachedSize = new Size(formattedText.Width, formattedText.Height);
            }
            else
            {
                // 有字间距，逐字构建几何并应用偏移
                var geometryGroup = new GeometryGroup();
                double currentX = 0;
                double maxHeight = 0;
                var typeface = new Typeface(fontFamily, FontStyles.Normal, FontWeights.Bold, FontStretches.Normal);
                
                foreach (char c in text)
                {
                    var charText = new FormattedText(
                        c.ToString(),
                        CultureInfo.CurrentCulture,
                        FlowDirection.LeftToRight,
                        typeface,
                        fontSize,
                        Brushes.Black,
                        pixelsPerDip);
                    
                    var charGeometry = charText.BuildGeometry(new Point(currentX, 0));
                    if (!charGeometry.IsEmpty())
                    {
                        geometryGroup.Children.Add(charGeometry);
                    }
                    
                    currentX += charText.Width + letterSpacing;
                    maxHeight = Math.Max(maxHeight, charText.Height);
                }
                
                // 减去最后一个字符后的额外间距
                var totalWidth = currentX - letterSpacing;
                
                _cachedGeometry = geometryGroup;
                _cachedGeometry.Freeze();
                _cachedSize = new Size(totalWidth, maxHeight);
            }
        }

        _cachedText = text;
        _cachedFontSize = fontSize;
        _cachedFontFamily = fontFamily;
        _cachedLetterSpacing = letterSpacing;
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
        base.OnRender(dc);

        if (string.IsNullOrEmpty(Text))
            return;

        EnsureGeometry();
        if (_cachedGeometry == null)
            return;

        var bounds = _cachedGeometry.Bounds;
        var totalWidth = bounds.Width;
        var clipWidth = totalWidth * Math.Clamp(Progress, 0, 1);

        // 使用 DrawingGroup 将所有绘制内容封装在一起
        // 这样可以确保渲染边界正确，避免残留
        var drawingGroup = new DrawingGroup();
        using (var dgContext = drawingGroup.Open())
        {
            // 平移到考虑描边的位置
            var offsetX = StrokeThickness - bounds.X;
            var offsetY = StrokeThickness - bounds.Y;
            
            var transform = new TranslateTransform(offsetX, offsetY);
            dgContext.PushTransform(transform);

            // 1. 绘制阴影层（如果启用）
            if (EnableShadow && _cachedGeometry != null && !_cachedGeometry.IsEmpty())
            {
                DrawShadowToContext(dgContext, bounds);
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
            dgContext.DrawGeometry(null, normalStrokePen, _cachedGeometry);

            // 3. 绘制未唱部分填充（白色）- 完整绘制
            dgContext.DrawGeometry(NormalFill, null, _cachedGeometry);

            // 4. 绘制已唱部分（描边变白色 + 高亮填充）
            if (clipWidth > 0)
            {
                // 描边向外延伸 StrokeThickness/2，裁剪区域左右两侧都需扩展
                var halfStroke = StrokeThickness / 2;
                var clipRect = new RectangleGeometry(new Rect(
                    bounds.X - halfStroke, bounds.Y - 10, 
                    clipWidth + halfStroke * 2, bounds.Height + 20));
                dgContext.PushClip(clipRect);

                // 已唱部分描边（白色）
                dgContext.DrawGeometry(null, highlightStrokePen, _cachedGeometry);

                // 已唱部分填充（高亮色）
                dgContext.DrawGeometry(HighlightFill, null, _cachedGeometry);

                dgContext.Pop(); // clipRect
            }

            dgContext.Pop(); // TranslateTransform
        }

        // 冻结 DrawingGroup 以提高性能
        drawingGroup.Freeze();
        
        // 绘制整个 DrawingGroup
        dc.DrawDrawing(drawingGroup);
    }
    
    /// <summary>
    /// 将阴影绘制到指定的 DrawingContext（用于 DrawingGroup）
    /// </summary>
    private void DrawShadowToContext(DrawingContext dc, Rect bounds)
    {
        if (_cachedGeometry == null || _cachedGeometry.IsEmpty())
            return;
            
        var blurRadius = ShadowBlurRadius;
        
        // 如果模糊半径太小，简化为单层阴影绘制
        if (blurRadius < 0.5)
        {
            var shadowBrush = new SolidColorBrush(ShadowColor);
            shadowBrush.Freeze();
            dc.PushTransform(new TranslateTransform(ShadowOffsetX, ShadowOffsetY));
            dc.DrawGeometry(shadowBrush, null, _cachedGeometry);
            dc.Pop();
            return;
        }
        
        var layers = (int)Math.Max(1, blurRadius);

        for (int i = layers; i >= 0; i--)
        {
            // 计算当前层的透明度（外层更透明）
            var alpha = (byte)(ShadowColor.A * (1.0 - (double)i / (layers + 1)));
            var layerColor = Color.FromArgb(alpha, ShadowColor.R, ShadowColor.G, ShadowColor.B);
            var shadowBrush = new SolidColorBrush(layerColor);
            shadowBrush.Freeze();

            // 计算偏移（外层偏移更大），避免除零
            var layerOffset = 1.0 + (double)i / layers * blurRadius;
            var offsetX = ShadowOffsetX * layerOffset / Math.Max(blurRadius, 0.1);
            var offsetY = ShadowOffsetY * layerOffset / Math.Max(blurRadius, 0.1);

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
        var letterSpacing = LetterSpacing;

        // 检查缓存是否有效
        if (_cachedGeometry != null &&
            _cachedText == text &&
            Math.Abs(_cachedFontSize - fontSize) < 0.01 &&
            Math.Abs(_cachedLetterSpacing - letterSpacing) < 0.01 &&
            _cachedFontFamily == fontFamily)
        {
            return;
        }

        // 缓存无效，重建几何
        RebuildGeometry();
    }
}