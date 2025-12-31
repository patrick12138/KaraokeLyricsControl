# KaraokeLyricsControl API 快速参考

> 简洁版 API 速查表

---

## 播放控制

```csharp
LyricsControl.Play();           // 播放
LyricsControl.Pause();          // 暂停
LyricsControl.Stop();           // 停止
LyricsControl.Seek(30000);      // 跳转到30秒
LyricsControl.Forward(5000);    // 快进5秒
LyricsControl.Rewind(5000);     // 快退5秒
```

---

## 加载方法

```csharp
LyricsControl.LoadLyricsFile("song.ksc");  // 自动检测格式（推荐）
LyricsControl.LoadKscFile("song.ksc");     // 酷我/派对格式
LyricsControl.LoadKrcFile("song.krc");     // 酷狗格式
LyricsControl.LoadKrcContent(krcString);   // 从字符串加载
LyricsControl.LoadAudio("song.mp3");       // 加载音频（Internal模式）
```

---

## 外观属性

```csharp
// 字体
LyricsControl.LyricsFontSize = 52;                           // 字体大小
LyricsControl.LyricsFontFamily = new FontFamily("微软雅黑"); // 字体
LyricsControl.LyricsStrokeThickness = 3;                     // 描边粗细

// 颜色
LyricsControl.NormalColor = Colors.White;                    // 未唱颜色
LyricsControl.HighlightColor = Color.FromRgb(0x1B,0x19,0xBA);// 已唱颜色
LyricsControl.StrokeColor = Colors.Black;                    // 描边颜色
```

---

## 时间控制

```csharp
// 全局延迟（加载时）
LyricsControl.GlobalDelayMs = 5000;        // 歌词整体延迟5秒
LyricsControl.LoadLyricsFile("song.ksc");  // 加载后生效

// 实时微调（播放时）
LyricsControl.LyricsOffset = -200;         // 歌词提前200ms
LyricsControl.LyricsOffset = 200;          // 歌词延后200ms
```

---

## 指示灯配置

```csharp
LyricsControl.IndicatorDurationMs = 4000;      // 倒计时时长（4秒）
LyricsControl.IndicatorGapThresholdMs = 5000;  // 停顿超过5秒才显示指示灯
LyricsControl.IndicatorGapThresholdMs = 0;     // 始终显示指示灯
```

---

## 渐变效果

```csharp
LyricsControl.UseGradientHighlight = true;                      // 启用渐变
LyricsControl.HighlightGradientStartColor = Colors.White;       // 渐变起始色
LyricsControl.HighlightGradientEndColor = Colors.Blue;          // 渐变结束色
```

---

## 同步模式

```csharp
// 内置播放器（默认）
LyricsControl.SyncMode = SyncMode.Internal;

// 外部播放器同步
LyricsControl.SyncMode = SyncMode.External;
LyricsControl.Position = (int)VideoPlayer.Position.TotalMilliseconds;
```
// 1. 设置为外部模式
LyricsControl.SyncMode = SyncMode.External;

// 2. 加载歌词
LyricsControl.LoadLyricsFile("song.ksc");

// 3. 外部播放器在定时器/回调中更新 Position
externalVideoPlayer.PositionChanged += (sender, position) =>
{
    LyricsControl.Position = (int)position.TotalMilliseconds;
};

// 4. 调用 Play() 启动控件内部的刷新定时器
LyricsControl.Play();
---

## 状态属性（只读）

```csharp
int pos = LyricsControl.Position;          // 当前位置（毫秒）
int dur = LyricsControl.Duration;          // 总时长（毫秒）
bool playing = LyricsControl.IsPlaying;    // 是否播放中
var meta = LyricsControl.Metadata;         // 歌词元数据
var lines = LyricsControl.Lines;           // 歌词行列表
```

---

## 事件

```csharp
LyricsControl.PositionChanged += (s, pos) => { /* 位置变化 */ };
LyricsControl.LineChanged += (s, line) => { /* 行切换 */ };
LyricsControl.PlaybackEnded += (s, e) => { /* 播放结束 */ };
```

---

## 角色配置

```csharp
// 手动覆盖特定角色颜色
LyricsControl.Roles["周杰伦"] = new LyricRole
{
    NormalColor = Colors.White,
    HighlightColor = Colors.Gold,
    StrokeColor = Colors.Black
};
```

---

## XAML 示例

```xml
<karaoke:KaraokeLyricsControl
    x:Name="LyricsControl"
    LyricsFontSize="52"
    LyricsStrokeThickness="3"
    NormalColor="White"
    HighlightColor="#1B19BA"
    StrokeColor="Black"
    GlobalDelayMs="5000"
    IndicatorDurationMs="4000"
    VerticalAlignment="Bottom"
    Margin="20"/>
```
