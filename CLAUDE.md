# KaraokeLyricsControl - 卡拉OK歌词控制系统

## 变更记录 (Changelog)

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

KaraokeLyricsControl 是一个基于 WPF 的卡拉OK歌词显示控件，支持：
- **多格式解析**：支持 KRC（酷狗加密）和 KSC（酷我/派对）两种歌词格式
- **KRC 解密**：自动解密酷狗 KRC 加密歌词文件
- **逐字高亮**：精确到毫秒级的歌词逐字变色动画
- **双行交替显示**：类似专业 KTV 系统的双行轮换效果
- **角色区分**：支持男声/女声/对唱等角色的差异化显示
- **内外部同步**：既可使用内置 MediaPlayer，也可对接外部播放器
- **歌词时间偏移**：支持实时调整歌词同步偏移量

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
lyricsControl.LoadKrcFile("song.krc");
lyricsControl.Roles["M"] = new LyricRole
{
    Id = "M",
    NormalColor = Colors.LightBlue,
    HighlightColor = Colors.Gold
};
```

---

## 相关链接

- [KRC 格式规范](https://github.com/zh-h/krc-parser)（第三方参考）
- [WPF 自定义控件开发指南](https://learn.microsoft.com/zh-cn/dotnet/desktop/wpf/controls/)
