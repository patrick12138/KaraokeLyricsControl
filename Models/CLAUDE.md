# Models - 数据模型模块

[根目录](../CLAUDE.md) > **Models**

---

## 模块职责

定义 KRC 歌词系统的核心数据模型，包括：
- **元数据**：歌曲 ID、歌手、标题、时长等
- **歌词行**：每一行歌词的时间范围、文本内容、角色标识
- **逐字单元**：每个字的时间偏移、持续时间、绝对时间
- **角色定义**：男声/女声/对唱等角色的显示配置

---

## 入口与启动

此模块为纯数据模型，无入口文件。由 `Services` 层在解析时创建实例，由 `Controls` 层在渲染时消费。

---

## 对外接口

### 公共类型

#### `KrcMetadata`
歌词元数据，对应 KRC 文件头部的 `[key:value]` 标签。

**关键属性**：
```csharp
string? Id        // 歌曲 ID（如 "12345678"）
string? Artist    // 歌手名（对应 [ar:...]）
string? Title     // 歌曲标题（对应 [ti:...]）
int Total         // 总时长（毫秒，对应 [total:...]）
int Offset        // 时间偏移（毫秒，对应 [offset:...]）
string? By        // 歌词作者（对应 [by:...]）
```

---

#### `LyricLine`
单行歌词的完整信息。

**关键属性**：
```csharp
int StartTimeMs              // 行开始时间（毫秒）
int DurationMs               // 行持续时间（毫秒）
int EndTimeMs { get; }       // 行结束时间（计算属性）
List<LyricWord> Words        // 逐字列表
string? Role                 // 角色标识（"M"/"F"/"D"）
string FullText              // 完整歌词文本（不含角色前缀）
string RawText               // 原始歌词文本（含角色前缀）
```

**设计要点**：
- `Words` 列表按时间顺序排列
- `Role` 可能为 `null`（无角色标识的行）
- `FullText` 去除了 `M:`、`F:` 等前缀

---

#### `LyricWord`
逐字单元，表示一个字的时间信息。

**关键属性**：
```csharp
string Text                  // 文字内容（如 "你"）
int OffsetMs                 // 相对于行开始的偏移（毫秒）
int DurationMs               // 持续时间（毫秒）
int AbsoluteStartMs          // 绝对开始时间（行开始时间 + 偏移）
int AbsoluteEndMs { get; }   // 绝对结束时间（计算属性）
```

**注意**：KRC 格式中的逐字标签为 `<offsetMs,durationMs,0>`，第三个参数固定为 0，被解析时忽略。

---

#### `LyricRole`
角色显示配置，定义不同角色的颜色方案。

**关键属性**：
```csharp
string Id                    // 角色标识（"M"/"F"/"D"）
string DisplayName           // 显示名称（"男声"/"女声"/"对唱"）
Color NormalColor            // 未唱部分颜色
Color HighlightColor         // 已唱部分颜色（高亮）
Color StrokeColor            // 描边颜色
```

**预定义角色**：
- `LyricRole.Default`：默认角色（白色 + 黄色高亮）
- `LyricRole.Male`：男声（白色 + 青色高亮）
- `LyricRole.Female`：女声（白色 + 品红高亮）
- `LyricRole.Duet`：对唱（白色 + 橙色高亮）

---

## 关键依赖与配置

### 依赖项
- **仅依赖**：`System.Windows.Media`（仅 `LyricRole` 使用 `Color` 类型）

### 配置
无配置文件，所有默认值硬编码在 `LyricRole` 静态属性中。

---

## 数据模型设计

### 时间计算规则
1. **行级时间**：`LyricLine.StartTimeMs` 是从文件开始计算的绝对时间
2. **字级时间**：`LyricWord.OffsetMs` 是相对于 `LyricLine.StartTimeMs` 的偏移
3. **绝对时间**：`AbsoluteStartMs = LyricLine.StartTimeMs + LyricWord.OffsetMs`

### 角色识别逻辑
- KRC 文件中，角色前缀以独立的 `<...>M:<...>` 形式出现在第一个字
- `KrcParser` 检测到角色前缀后，将其从 `Words` 列表中移除，仅记录在 `LyricLine.Role`

---

## 测试与质量

**当前状态**：无单元测试

**建议测试用例**：
- 测试 `EndTimeMs` 和 `AbsoluteEndMs` 的计算正确性
- 测试 `LyricRole` 预定义角色的颜色值是否符合预期
- 测试边界情况：`DurationMs = 0` 的字，空 `Words` 列表的行

---

## 常见问题 (FAQ)

### Q1: 为什么 `FullText` 和 `RawText` 要分开？
**A**: `RawText` 保留原始 KRC 格式（含 `<...>` 标签和角色前缀），用于调试；`FullText` 是纯净的歌词文本，用于显示。

### Q2: `LyricWord.Text` 可能包含多个字符吗？
**A**: 可能。虽然通常是单字，但 KRC 格式允许一个 `<...>` 标签包含多个字符（如英文单词）。

### Q3: 如何添加新角色？
**A**: 在控件层设置 `KaraokeLyricsControl.Roles` 字典，添加新的 `LyricRole` 实例即可。

---

## 相关文件清单

| 文件 | 行数 | 职责 |
|------|------|------|
| `KrcMetadata.cs` | 26 | 元数据模型 |
| `LyricLine.cs` | 29 | 行级模型 |
| `LyricWord.cs` | 23 | 字级模型 |
| `LyricRole.cs` | 65 | 角色配置模型 |

---

## 变更记录 (Changelog)

### 2025-12-29 14:37:52
- 初始文档生成
- 扫描 4 个核心模型类
