# Services - 服务层模块

[根目录](../CLAUDE.md) > **Services**

---

## 模块职责

提供多种歌词格式的核心业务逻辑：
- **KRC 解密服务**：解密酷狗 KRC 加密文件（`krc1` 格式）
- **KRC 解析服务**：解析 KRC 格式歌词为结构化数据模型
- **KSC 解析服务**：解析酷我/派对 KSC 格式歌词（JavaScript 格式）

---

## 入口与启动

此模块为静态工具类，无需实例化。典型调用流程：

```csharp
// 方式 1：直接从文件解析
var (metadata, lines) = KrcParser.ParseFile("song.krc");

// 方式 2：分步操作
var decryptedText = KrcDecryptor.DecryptFile("song.krc");
var (metadata, lines) = KrcParser.Parse(decryptedText);
```

---

## 对外接口

### `KrcDecryptor`（静态类）

#### 公共方法

##### `string DecryptFile(string filePath)`
从文件路径解密 KRC 文件。

**参数**：
- `filePath`：KRC 文件的完整路径

**返回**：解密后的 UTF-8 歌词文本

**异常**：
- `ArgumentException`：文件头不是 `krc1` 或文件太短（< 4 字节）

**示例**：
```csharp
var lyrics = KrcDecryptor.DecryptFile(@"C:\Music\song.krc");
```

---

##### `string Decrypt(byte[] encryptedData)`
解密内存中的 KRC 数据。

**参数**：
- `encryptedData`：包含 `krc1` 文件头的完整字节数组

**返回**：解密后的 UTF-8 歌词文本

**解密流程**：
1. 验证文件头（前 4 字节必须为 `krc1`）
2. XOR 解密（使用 16 字节密钥循环异或）
3. zlib 解压（使用 SharpZipLib）
4. UTF-8 解码

---

### `KrcParser`（静态类）

#### 公共方法

##### `(KrcMetadata, List<LyricLine>) ParseFile(string filePath)`
从 KRC 文件路径解析歌词。

**参数**：
- `filePath`：KRC 文件的完整路径

**返回**：元组包含元数据和歌词行列表

**示例**：
```csharp
var (metadata, lines) = KrcParser.ParseFile("song.krc");
Console.WriteLine($"{metadata.Artist} - {metadata.Title}");
```

---

##### `(KrcMetadata, List<LyricLine>) Parse(string krcContent)`
解析解密后的 KRC 文本。

**参数**：
- `krcContent`：解密后的 KRC 歌词文本

**返回**：元组包含元数据和歌词行列表

**解析规则**：
- **元数据行**：匹配正则 `^\[(\w+):(.+)\]$`，如 `[ar:周杰伦]`
- **歌词行**：匹配正则 `^\[(\d+),(\d+)\](.+)$`，如 `[1000,2000]<0,500,0>你<500,500,0>好`
- **逐字标签**：匹配正则 `<(\d+),(\d+),\d+>([^<]+)`
- **角色前缀**：匹配正则 `^([A-Z]+):$`，如 `M:`、`F:`

---

## 关键依赖与配置

### 依赖项
- **SharpZipLib 1.4.2**：用于 zlib 解压（`InflaterInputStream`）
- **System.Text.RegularExpressions**：用于正则解析

### 解密密钥（硬编码）
```csharp
private static readonly byte[] DecryptKey =
{
    0x40, 0x47, 0x61, 0x77, 0x5e, 0x32, 0x74, 0x47,
    0x51, 0x36, 0x31, 0x2d, 0xce, 0xd2, 0x6e, 0x69
};
```

**警告**：此密钥适用于酷狗 KRC v1 格式。如果酷狗更新加密方案，需要更新此密钥。

---

### `KscParser`（静态类）

#### 公共方法

##### `(KrcMetadata, List<LyricLine>) ParseFile(string filePath)`
从 KSC 文件路径解析歌词。

**参数**：
- `filePath`：KSC 文件的完整路径

**返回**：元组包含元数据和歌词行列表

**示例**：
```csharp
var (metadata, lines) = KscParser.ParseFile("song.ksc");
Console.WriteLine($"{lines.Count} 行歌词");
```

---

##### `(KrcMetadata, List<LyricLine>) Parse(string content)`
解析 KSC 文本内容。

**参数**：
- `content`：KSC 文件的完整文本内容

**返回**：元组包含元数据和歌词行列表

**KSC 格式说明**：
- **函数调用格式**：`karaoke.add('开始时间', '结束时间', '[语言][字1][字2]...', '持续时间列表')`
- **时间格式**：`MM:SS.mmm`（如 `00:09.526`）
- **逐字格式**：`[字]` 或 `[英文单词 ]`（方括号包裹）
- **语言前缀**：`[中]`、`[英]`、`[粤]` 等（在第一个位置）
- **持续时间**：逗号分隔的毫秒列表（如 `0,145,145,167`）
- **时间偏移**：`karaoke.TimeOffset := 整数`（可选）

**示例 KSC 内容**：
```javascript
karaoke.TimeOffset := 0
karaoke.add('00:09.526', '00:17.351', '[中][不][知][道][你][在][想][什][么]', '0,145,145,167,200,134,123,189,201')
```

**解析规则**：
- 语言前缀（如 `[中]`）会被识别并移除，存储在 `LyricLine.Role`
- 时间偏移会自动应用到所有行的 `StartTimeMs` 和 `EndTimeMs`
- `Total` 时长自动计算为最后一行的 `EndTimeMs`

---

## 核心算法

### XOR 解密流程
```csharp
for (int i = 0; i < dataLength; i++)
{
    xorDecrypted[i] = (byte)(encryptedData[i + 4] ^ DecryptKey[i % DecryptKey.Length]);
}
```

**要点**：
- 跳过前 4 字节文件头（`krc1`）
- 密钥循环使用（16 字节循环）

---

### 角色前缀检测
```csharp
// 仅检测第一个字
if (isFirstWord)
{
    var roleMatch = RolePrefixRegex.Match(text);
    if (roleMatch.Success)
    {
        detectedRole = roleMatch.Groups[1].Value;
        continue; // 跳过角色前缀，不加入歌词
    }
}
```

**要点**：
- 角色前缀必须是第一个逐字标签
- 检测到后，不将其加入 `LyricLine.Words`，仅记录在 `LyricLine.Role`

---

## 测试与质量

**当前状态**：无单元测试

**建议测试用例**：
- 测试 `KrcDecryptor` 对无效文件头的处理（期望抛出 `ArgumentException`）
- 测试 `KrcParser` 对空行、纯元数据文件的解析
- 测试角色前缀检测（包含 `M:`、`F:`、`D:` 的歌词行）
- 测试边界情况：没有逐字标签的歌词行

---

## 常见问题 (FAQ)

### Q1: 如果 KRC 文件已经是解密的怎么办？
**A**: `KrcParser.Parse` 直接接受纯文本，如果文件已解密，可以跳过 `KrcDecryptor`：
```csharp
var text = File.ReadAllText("decrypted.krc");
var (metadata, lines) = KrcParser.Parse(text);
```

### Q2: 如何判断文件是否为 KRC 格式？
**A**: 检查文件扩展名（`.krc`）或文件头（前 4 字节为 `krc1`）：
```csharp
var header = File.ReadAllBytes("file.krc").Take(4).ToArray();
bool isKrc = Encoding.ASCII.GetString(header) == "krc1";
```

### Q3: 解析失败时会抛出异常吗？
**A**: `KrcDecryptor` 会在文件头错误时抛出 `ArgumentException`；`KrcParser` 不会抛出异常，而是静默跳过无法解析的行。

---

## 相关文件清单

| 文件 | 行数 | 职责 |
|------|------|------|
| `KrcDecryptor.cs` | 75 | XOR 解密 + zlib 解压 |
| `KrcParser.cs` | 167 | 正则解析 KRC 歌词 |
| `KscParser.cs` | 159 | 正则解析 KSC 歌词（酷我/派对格式） |

---

## 变更记录 (Changelog)

### 2025-12-29 14:37:52
- 初始文档生成
- 扫描 2 个核心服务类
