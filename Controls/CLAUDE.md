# Controls - 控件层模块

[根目录](../CLAUDE.md) > **Controls**

---

## 模块职责

提供可复用的 WPF 自定义控件，实现 KTV 歌词的高级渲染效果：
- **主控件**：`KaraokeLyricsControl` - 管理歌词加载、播放、同步、双行显示逻辑
- **文字渲染控件**：`KaraokeTextBlock` - 实现逐字变色 + 描边效果的底层渲染

---

## 入口与启动

### 在 XAML 中使用

```xaml
<Window xmlns:controls="clr-namespace:KaraokeLyricsControl.Controls">
    <controls:KaraokeLyricsControl x:Name="LyricsControl"
                                   LyricsFontSize="48"
                                   NormalColor="White"
                                   HighlightColor="Yellow"
                                   StrokeColor="#333"
                                   SyncMode="Internal"/>
</Window>
```

### 在代码中使用

```csharp
var lyricsControl = new KaraokeLyricsControl();
lyricsControl.LoadKrcFile("song.krc");
lyricsControl.LoadAudio("song.mp3");
lyricsControl.Play();
```

---

## 对外接口

### `KaraokeLyricsControl`

#### 依赖属性

| 属性 | 类型 | 默认值 | 说明 |
|------|------|--------|------|
| `Position` | `int` | 0 | 当前播放位置（毫秒），支持双向绑定 |
| `Duration` | `int` | 0 | 总时长（毫秒），只读 |
| `SyncMode` | `SyncMode` | `Internal` | 同步模式（`Internal` / `External`） |
| `IsPlaying` | `bool` | false | 是否正在播放，只读 |
| `LyricsFontSize` | `double` | 48.0 | 歌词字体大小 |
| `LyricsStrokeThickness` | `double` | 2.0 | 描边粗细 |
| `NormalColor` | `Color` | White | 默认未唱颜色 |
| `HighlightColor` | `Color` | Yellow | 默认高亮颜色 |
| `StrokeColor` | `Color` | Black | 描边颜色 |

---

#### 公共方法

##### `void LoadKrcFile(string filePath)`
加载 KRC 歌词文件。

**参数**：
- `filePath`：KRC 文件的完整路径

**副作用**：
- 解析歌词后，自动设置 `Duration` 属性
- 重置 `Position` 为 0
- 触发界面更新

---

##### `void LoadKrcContent(string content)`
加载 KRC 歌词内容（支持加密或解密的文本）。

**参数**：
- `content`：KRC 内容字符串（如果以 `krc1` 开头，会自动解密）

---

##### `void LoadAudio(string filePath)`
加载音频文件（仅在 `SyncMode.Internal` 模式下有效）。

**参数**：
- `filePath`：音频文件路径（支持 mp3/wav/wma/m4a）

---

##### `void Play()` / `void Pause()` / `void Stop()`
播放控制方法。

**行为**：
- `SyncMode.Internal`：控制内置 MediaPlayer
- `SyncMode.External`：仅更新 `IsPlaying` 状态，外部需自行控制播放器

---

##### `void Seek(int positionMs)`
跳转到指定位置。

**参数**：
- `positionMs`：目标位置（毫秒）

**行为**：
- 更新 `Position` 属性
- `SyncMode.Internal`：同时更新 MediaPlayer 位置

---

##### `void Forward(int ms)` / `void Rewind(int ms)`
快进/快退。

**参数**：
- `ms`：偏移量（毫秒）

---

#### 事件

| 事件 | 签名 | 触发时机 |
|------|------|----------|
| `PositionChanged` | `EventHandler<int>` | `Position` 属性变化时 |
| `LineChanged` | `EventHandler<LyricLine>` | 当前歌词行切换时 |
| `PlaybackEnded` | `EventHandler` | 播放结束时（仅 `Internal` 模式） |

---

#### 公共属性

##### `KrcMetadata? Metadata { get; }`
当前加载的歌词元数据，只读。

##### `IReadOnlyList<LyricLine> Lines { get; }`
当前加载的歌词行列表，只读。

##### `Dictionary<string, LyricRole> Roles { get; set; }`
角色配置字典，默认包含 `M`/`F`/`D` 三个角色。

**示例**：自定义角色颜色
```csharp
lyricsControl.Roles["M"] = new LyricRole
{
    Id = "M",
    NormalColor = Colors.LightBlue,
    HighlightColor = Colors.Gold
};
```

---

### `KaraokeTextBlock`

#### 依赖属性

| 属性 | 类型 | 默认值 | 说明 |
|------|------|--------|------|
| `Text` | `string` | "" | 文本内容 |
| `Progress` | `double` | 0.0 | 高亮进度（0-1） |
| `NormalFill` | `Brush` | White | 未唱部分填充色 |
| `HighlightFill` | `Brush` | Yellow | 已唱部分填充色 |
| `Stroke` | `Brush` | Black | 描边画刷 |
| `StrokeThickness` | `double` | 2.0 | 描边粗细 |
| `FontSize` | `double` | 48.0 | 字体大小 |
| `FontFamily` | `FontFamily` | "Microsoft YaHei" | 字体族 |

---

#### 渲染原理

`KaraokeTextBlock` 继承自 `FrameworkElement`，使用 `OnRender` 方法直接绘制几何图形：

1. **文本转几何**：使用 `FormattedText.BuildGeometry` 将文本转为矢量路径
2. **几何缓存**：缓存 Geometry 对象，仅在 `Text`/`FontSize`/`FontFamily` 变化时重建
3. **三层绘制**：
   - 第一层：描边（`Pen`）
   - 第二层：未唱部分（`NormalFill`）
   - 第三层：已唱部分（使用裁剪区域 `Clip`，宽度 = `Progress * 总宽度`）

**性能优化**：
- Geometry 缓存避免重复计算
- 使用 `Freeze()` 冻结不可变对象
- 仅在必要时触发 `InvalidateVisual()`

---

## 关键依赖与配置

### 依赖项
- **Models**：消费 `KrcMetadata`、`LyricLine`、`LyricRole`
- **Services**：调用 `KrcParser.ParseFile` 和 `KrcDecryptor.Decrypt`
- **System.Windows.Media**：MediaPlayer、Geometry、FormattedText

### 模板部件
`KaraokeLyricsControl` 使用 ControlTemplate，定义在 `Themes/Generic.xaml`。

**必需的模板部件**：
- `PART_Line1`：第一行歌词（`KaraokeTextBlock`）
- `PART_Line2`：第二行歌词（`KaraokeTextBlock`）
- `PART_Indicator1`：第一行指示灯（`FrameworkElement`）
- `PART_Indicator2`：第二行指示灯（`FrameworkElement`）

---

## 核心算法

### 双行交替显示逻辑
```csharp
var isOddLine = _currentLineIndex % 2 == 0;
var activeLine = isOddLine ? _line1 : _line2;
var inactiveLine = isOddLine ? _line2 : _line1;

// 更新当前行（显示逐字进度）
activeLine.Text = currentLine.FullText;
activeLine.Progress = CalculateProgress(currentLine, position);

// 更新下一行（预览，进度为 0）
inactiveLine.Text = nextLine.FullText;
inactiveLine.Progress = 0;
```

**要点**：
- 奇数行使用 `_line1`，偶数行使用 `_line2`
- 当前行显示动态进度，下一行显示预览（未高亮）

---

### 逐字进度计算
```csharp
foreach (var word in line.Words)
{
    var wordWidth = word.Text.Length; // 简化：用字符数代替实际宽度

    if (position >= word.AbsoluteEndMs)
        highlightWidth += wordWidth;  // 已完全唱过
    else if (position >= word.AbsoluteStartMs)
    {
        var wordProgress = (position - word.AbsoluteStartMs) / (double)word.DurationMs;
        highlightWidth += wordWidth * wordProgress;  // 正在唱
    }

    totalWidth += wordWidth;
}

return totalWidth > 0 ? highlightWidth / totalWidth : 0;
```

**简化假设**：用字符数代替实际渲染宽度（未测量 FormattedText 的实际宽度）。

---

### 二分查找当前行
```csharp
int left = 0, right = _lines.Count - 1, result = -1;
while (left <= right)
{
    int mid = (left + right) / 2;
    if (position >= _lines[mid].StartTimeMs)
    {
        result = mid;
        left = mid + 1;
    }
    else
        right = mid - 1;
}
```

**要点**：查找最后一个 `StartTimeMs <= position` 的行。

---

## 测试与质量

**当前状态**：无单元测试

**建议测试用例**：
- 测试 `FindCurrentLineIndex` 的二分查找边界情况（空列表、首行、尾行）
- 测试 `CalculateProgress` 在无逐字信息时的线性插值
- 测试双行交替逻辑（连续播放 10 行，验证行切换正确性）
- 测试 `KaraokeTextBlock` 的几何缓存机制（验证不重复创建 Geometry）

---

## 常见问题 (FAQ)

### Q1: 为什么拖动进度条后歌词不同步？
**A**: 检查 `MainWindow` 中是否正确处理 `_isDraggingSlider` 标志：
```csharp
private void ProgressSlider_PreviewMouseUp(object sender, MouseButtonEventArgs e)
{
    _isDraggingSlider = false;
    LyricsControl.Seek((int)ProgressSlider.Value); // 必须调用 Seek
}
```

### Q2: 如何禁用内置播放器，仅显示歌词？
**A**: 设置 `SyncMode = SyncMode.External`，并在外部播放器回调中更新 `Position`：
```csharp
lyricsControl.SyncMode = SyncMode.External;
externalPlayer.OnPositionChanged += pos => lyricsControl.Position = pos;
```

### Q3: 如何自定义模板（如改为垂直滚动）？
**A**: 在项目中创建新 `ResourceDictionary`，覆盖 `KaraokeLyricsControl` 的默认样式，参考 `Themes/Generic.xaml`。

---

## 相关文件清单

| 文件 | 行数 | 职责 |
|------|------|------|
| `KaraokeLyricsControl.cs` | 553 | 主控件逻辑 |
| `KaraokeTextBlock.cs` | 232 | 文字渲染控件 |

---

## 变更记录 (Changelog)

### 2025-12-29 14:37:52
- 初始文档生成
- 扫描 2 个核心控件类
