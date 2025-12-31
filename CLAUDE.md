# KaraokeLyricsControl - 卡拉OK歌词控制系统

## 变更记录 (Changelog)

### 2025-12-31 - v1.2.0
- 新增 **6 套主题配色方案**：经典 KTV、霓虹赛博、复古怀旧、清新自然、金属摇滚、梦幻糖果
- 新增 `ApplyTheme()` 方法一键切换主题
- 新增 `ThemeChanged` 事件监听主题切换
- 新增 `CurrentTheme` 属性获取当前主题
- 角色颜色自动跟随当前主题配色
- 更新使用文档和 API 快速参考

### 2025-12-30 17:40:00 - v1.1.0
- **v1.1.0 正式版发布**
- 新增时间控制系统：`GlobalDelayMs`（全局延迟）+ `LyricsOffset`（实时微调）
- 新增渐变高亮效果：`UseGradientHighlight`、`HighlightGradientStartColor`、`HighlightGradientEndColor`
- 新增指示灯智能配置：`IndicatorDurationMs`（倒计时时长）、`IndicatorGapThresholdMs`（间隔阈值）
- 新增智能角色识别系统：自动识别男/女/合唱，动态分配歌手颜色
- 新增前奏检测逻辑：歌词在指示灯倒计时范围内才显示
- 优化 KaraokeTextBlock 渲染：阴影效果、描边变色支持
- 完善使用文档和 API 快速参考

### 2025-12-29 14:52:00
- 完善项目文档，添加 KSC 格式支持说明
- 更新 Services 模块文档，详细描述 KscParser 功能
- 更新根级 CLAUDE.md，补充视频播放和歌词偏移功能说明
- 更新架构图，添加 KSC 解析流程

### 2025-12-29 14:37:52
- 初始化 AI 上下文文档
- 完成项目结构扫描（100% 覆盖率）
- 识别出 4 个功能模块：Models、Services、Controls、Themes

---

## 项目愿景

KaraokeLyricsControl 是一个基于 WPF 的专业级卡拉OK歌词显示控件，支持：

### 核心功能
- **多格式解析**：支持 KRC（酷狗加密）和 KSC（酷我/派对）两种歌词格式
- **KRC 自动解密**：自动识别并解密酷狗 KRC 加密歌词文件
- **逐字高亮**：精确到毫秒级的歌词逐字变色动画

### 显示特性
- **双行交替显示**：类似专业 KTV 系统的双行轮换效果（靠左/靠右布局）
- **渐变高亮效果**：支持从白色到高亮色的水平渐变
- **阴影与描边**：可配置文字阴影和描边效果
- **指示灯倒计时**：开唱前的蓝色圆点倒计时提示（4-3-2-1）

### 角色与颜色
- **智能角色识别**：自动识别男声/女声/合唱（固定关键词匹配）
- **动态颜色分配**：为歌手名字自动分配不同颜色（8色颜色池）
- **手动覆盖**：支持通过 Roles 字典自定义任意角色颜色
- **主题配色方案**：6 套预设主题（经典 KTV、霓虹赛博、复古怀旧、清新自然、金属摇滚、梦幻糖果）

### 同步与控制
- **内外部同步**：既可使用内置 MediaPlayer，也可对接外部视频播放器
- **全局延迟**：`GlobalDelayMs` 处理视频片头延迟
- **实时微调**：`LyricsOffset` 实时调整歌词同步偏移量
- **前奏检测**：歌词在指示灯范围内才显示，避免前奏期间干扰

**技术栈**：
- .NET 6 (Windows) + WPF
- C# 10 + Nullable 引用类型
- SharpZipLib（zlib 解压）

---

## 架构总览

本项目采用分层架构，核心流程为：

**KRC 格式流程**：
```
KRC 文件 → 解密 (KrcDecryptor) → 解析 (KrcParser) → 数据模型 (Models) → UI 渲染 (Controls)
```

**KSC 格式流程**：
```
KSC 文件 → 解析 (KscParser) → 数据模型 (Models) → UI 渲染 (Controls)
```

**核心组件**：
1. **数据层**：定义歌词元数据、行、字的数据结构
2. **服务层**：提供 KRC 解密与解析服务
3. **控件层**：提供可复用的 WPF 自定义控件
4. **主题层**：定义控件默认样式

---

## 模块结构图

```mermaid
graph TD
    Root["(根) KaraokeLyricsControl"] --> Models["Models 数据模型"];
    Root --> Services["Services 服务层"];
    Root --> Controls["Controls 控件层"];
    Root --> Themes["Themes 主题样式"];
    Root --> Demo["MainWindow 演示程序"];

    Models --> M1["KrcMetadata"];
    Models --> M2["LyricLine"];
    Models --> M3["LyricWord"];
    Models --> M4["LyricRole"];

    Services --> S1["KrcDecryptor 解密"];
    Services --> S2["KrcParser KRC解析"];
    Services --> S3["KscParser KSC解析"];

    Controls --> C1["KaraokeLyricsControl 主控件"];
    Controls --> C2["KaraokeTextBlock 文字渲染"];

    click Models "#models-数据模型模块" "查看 Models 模块文档"
    click Services "#services-服务层模块" "查看 Services 模块文档"
    click Controls "#controls-控件层模块" "查看 Controls 模块文档"
    click Themes "#themes-主题样式模块" "查看 Themes 模块文档"
```

---

## 模块索引

| 模块 | 路径 | 职责 | 关键文件 |
|------|------|------|----------|
| **Models** | `./Models/` | 数据模型定义 | [CLAUDE.md](./Models/CLAUDE.md) |
| **Services** | `./Services/` | 业务逻辑与解析服务 | [CLAUDE.md](./Services/CLAUDE.md) |
| **Controls** | `./Controls/` | WPF 自定义控件 | [CLAUDE.md](./Controls/CLAUDE.md) |
| **Themes** | `./Themes/` | 控件默认样式 | [CLAUDE.md](./Themes/CLAUDE.md) |
| **docs** | `./docs/` | 用户文档 | [使用文档.md](./docs/使用文档.md), [API快速参考.md](./docs/API快速参考.md) |

---

## 运行与开发

### 前置要求
- Visual Studio 2022 或更高版本
- .NET 6.0 SDK (Windows)

### 快速启动
```bash
# 打开解决方案
start KaraokeLyricsControl.sln

# 或使用命令行构建
dotnet build
dotnet run
```

### 核心功能演示
1. **加载歌词**：点击"加载歌词"按钮，选择 `.krc` 或 `.ksc` 文件
2. **加载视频**：点击"加载视频"按钮，选择视频文件（支持 mp4/avi/mkv/wmv）
3. **播放控制**：使用播放/暂停/停止按钮，或拖动进度条跳转
4. **歌词偏移调整**：如果歌词不同步，使用 `+100ms` / `-100ms` 按钮调整偏移量

### 依赖项
- **SharpZipLib 1.4.2**：用于 zlib 解压 KRC 文件

---

## 测试策略

**当前状态**：暂无自动化测试

**建议补充**：
- 单元测试：KrcDecryptor 解密逻辑
- 单元测试：KrcParser 正则解析边界情况
- 集成测试：完整的 KRC 文件加载流程
- UI 测试：控件的进度更新与行切换逻辑

---

## 编码规范

### 语言特性
- 启用 C# 10 隐式 using
- 启用 Nullable 引用类型（所有可空引用必须显式标注 `?`）

### 命名约定
- 类/接口：PascalCase
- 私有字段：`_camelCase`
- 常量：UPPER_CASE 或 PascalCase
- 依赖属性：`PropertyNameProperty`

### 注释规范
- 所有公共 API 必须包含 XML 文档注释（`/// <summary>`）
- 复杂算法（如二分查找、进度计算）需要行内注释

### WPF 特定
- 自定义控件使用 `[TemplatePart]` 特性标注模板元素
- 依赖属性使用 `FrameworkPropertyMetadata` 指定元数据
- 样式统一放在 `Themes/Generic.xaml`

---

## AI 使用指引

### 推荐提问模式

#### 功能增强
```
"如何为 KaraokeLyricsControl 添加垂直滚动模式（类似单行滚动字幕）？"
"如何支持 LRC 格式歌词（非加密）？"
```

#### 问题诊断
```
"为什么进度条拖动后歌词不同步？请检查 Seek 方法和 Position 绑定。"
"逐字高亮计算不准确，请分析 CalculateProgress 方法。"
```

#### 代码审查
```
"审查 KrcParser.ParseLyricLine 方法，是否正确处理了所有边界情况？"
"KaraokeTextBlock 的几何缓存策略是否合理？是否存在内存泄漏风险？"
```

### 上下文提供建议
在提问时，建议提供：
1. **具体文件路径**：如 `Services/KrcDecryptor.cs`
2. **期望行为**：清晰描述期望的功能或修复目标
3. **错误现象**：如有异常或 bug，提供完整错误信息

### 不建议的操作
- **不要**要求 AI 自动重构整个项目
- **不要**在未理解业务逻辑的情况下，批量修改核心算法（如 KRC 解密密钥）
- **不要**删除现有的 XML 注释或 Nullable 标注

---

## 常见问题 (FAQ)

### Q1: 如何对接外部播放器？
**A**: 将 `SyncMode` 设置为 `External`，然后在外部播放器的定时器回调中更新 `Position` 属性：
```csharp
lyricsControl.SyncMode = SyncMode.External;
externalPlayer.PositionChanged += (pos) => lyricsControl.Position = pos;
```

### Q2: 支持哪些歌词格式？
**A**: 目前支持两种格式：
1. **KRC（酷狗）**：加密的二进制格式，文件头为 `krc1`，需要解密后解析
2. **KSC（酷我/派对）**：纯文本 JavaScript 格式，使用 `karaoke.add()` 函数定义歌词

两种格式都会被解析为统一的数据模型（`KrcMetadata` + `List<LyricLine>`）。

### Q3: KRC 文件解密失败怎么办？
**A**: 检查以下几点：
1. 文件头是否为 `krc1`（使用十六进制编辑器查看）
2. 文件是否完整（大小 > 4 字节）
3. 是否使用了正确的解密密钥（`DecryptKey` 数组）

### Q4: 如何自定义角色颜色？
**A**: 在加载歌词后，修改 `Roles` 字典：
```csharp
lyricsControl.LoadLyricsFile("song.ksc");
lyricsControl.Roles["周杰伦"] = new LyricRole
{
    Id = "周杰伦",
    DisplayName = "周杰伦",
    NormalColor = Colors.White,
    HighlightColor = Colors.Gold,
    StrokeColor = Colors.Black
};
```

### Q5: 如何处理视频片头延迟？
**A**: 使用 `GlobalDelayMs` 在加载歌词前设置全局延迟：
```csharp
lyricsControl.GlobalDelayMs = 5000;  // 延迟5秒
lyricsControl.LoadLyricsFile("song.ksc");
```

### Q6: 歌词与音频不同步怎么办？
**A**: 使用 `LyricsOffset` 实时微调：
```csharp
// 歌词比音频快200ms（提前显示）
lyricsControl.LyricsOffset = -200;

// 歌词比音频慢200ms（延后显示）
lyricsControl.LyricsOffset = 200;
```

### Q7: 指示灯倒计时不显示？
**A**: 检查以下几点：
1. 确保当前时间在 `IndicatorDurationMs` 范围内（默认4秒）
2. 检查 `IndicatorGapThresholdMs` 设置，间隔不足可能导致不显示
3. 确认控件模板包含 `PART_Indicator1` 和 `PART_Indicator2`

### Q8: 如何让指示灯始终显示？
**A**: 将 `IndicatorGapThresholdMs` 设置为 0：
```csharp
lyricsControl.IndicatorGapThresholdMs = 0;  // 禁用间隔检测
```

### Q9: 角色颜色是如何分配的？
**A**: 智能角色识别系统按以下优先级分配：
1. **用户手动配置**：通过 `Roles` 字典覆盖
2. **固定关键词匹配**：`男`/`女`/`合` 等关键词自动映射到预设颜色
3. **动态分配**：歌手名字（如「周杰伦」）从8色颜色池中轮换分配

### Q10: 如何切换主题配色？
**A**: 使用 `ApplyTheme()` 方法：
```csharp
// 切换到霓虹赛博主题
lyricsControl.ApplyTheme(LyricRole.NeonCyberTheme);

// 可用主题：
// - ClassicKtvTheme    经典 KTV（默认）
// - NeonCyberTheme     霓虹赛博
// - VintageTheme       复古怀旧
// - NatureFreshTheme   清新自然
// - MetalRockTheme     金属摇滚
// - CandyDreamTheme    梦幻糖果
```

---

## 相关链接

- [使用文档](./docs/使用文档.md) - 完整使用指南
- [API 快速参考](./docs/API快速参考.md) - 简洁版 API 速查表
- [KRC 格式规范](https://github.com/zh-h/krc-parser)（第三方参考）
- [WPF 自定义控件开发指南](https://learn.microsoft.com/zh-cn/dotnet/desktop/wpf/controls/)

## 项目架构记录

### KaraokeLyricsControl - 卡拉OK歌词控件

**位置**：`C:\Users\Patrick\source\Workspaces\KaraokeLyricsControl`

**技术栈**：.NET 6 (Windows) + WPF + C# 10

#### 目录结构与文件职责

```
KaraokeLyricsControl/
├── App.xaml / App.xaml.cs              # WPF 应用入口
├── MainWindow.xaml / .xaml.cs          # 演示窗口（播放控制、进度条）
├── KaraokeLyricsControl.csproj         # 项目配置（依赖 SharpZipLib）
│
├── Controls/                           # 控件层
│   ├── KaraokeLyricsControl.cs         # 主控件：播放同步、双行交替、角色识别
│   └── KaraokeTextBlock.cs             # 文字渲染：逐字变色、描边、阴影
│
├── Models/                             # 数据模型
│   ├── KrcMetadata.cs                  # 歌词元数据（歌手、标题、时长）
│   ├── LyricLine.cs                    # 歌词行（时间范围、逐字列表、角色）
│   ├── LyricWord.cs                    # 逐字单元（偏移、时长、绝对时间）
│   └── LyricRole.cs                    # 角色配置（颜色方案、智能识别）
│
├── Services/                           # 服务层
│   ├── KrcDecryptor.cs                 # KRC 解密（XOR + zlib 解压）
│   ├── KrcParser.cs                    # KRC 解析（酷狗格式）
│   └── KscParser.cs                    # KSC 解析（酷我/派对格式）
│
├── Themes/
│   └── Generic.xaml                    # 控件默认样式（双行布局、指示灯）
│
└── docs/                               # 用户文档
    ├── 使用文档.md
    └── API快速参考.md
```

#### 核心数据流

```
KRC/KSC 文件 → 解密/解析 (Services) → 数据模型 (Models) → UI 渲染 (Controls)
```

#### 外部播放器对接方式

```csharp
// 1. 设置外部同步模式
lyricsControl.SyncMode = SyncMode.External;

// 2. 加载歌词
lyricsControl.LoadLyricsFile("song.ksc");

// 3. 外部播放器更新 Position 属性即可驱动歌词显示
externalPlayer.PositionChanged += (pos) => lyricsControl.Position = (int)pos.TotalMilliseconds;
```

#### 关键属性

| 属性 | 类型 | 用途 |
|------|------|------|
| `Position` | int | 当前位置（毫秒），外部控制入口 |
| `SyncMode` | enum | Internal（内置播放）/ External（外部控制）|
| `GlobalDelayMs` | int | 全局延迟（处理视频片头）|
| `LyricsOffset` | int | 实时偏移（微调同步）|
| `Roles` | Dictionary | 角色颜色配置 |