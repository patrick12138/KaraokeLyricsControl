# KaraokeLyricsControl

一个基于 .NET 6.0 WPF 的 KTV 歌词显示控件库。

## 功能特性

- 支持解析和显示 KRC (逐字歌词) 和 KSC 格式歌词。
- 自定义歌词渲染控件 `KaraokeLyricsControl` 和 `KaraokeTextBlock`。
- 支持歌词加解密 (`KrcDecryptor`)。
- 高度可定制的 WPF 样式。

## 环境要求

- .NET 6.0
- Windows Presentation Foundation (WPF)

## 快速开始

1. 克隆本项目:
   ```bash
   git clone https://github.com/patrick12138/KaraokeLyricsControl.git
   ```

2. 使用 Visual Studio 打开 `KaraokeLyricsControl.sln`。

3. 编译并运行项目。

## 目录结构

- `Controls/`: 核心控件实现。
- `Models/`: 歌词数据模型 (KrcMetadata, LyricLine, LyricWord 等)。
- `Services/`: 歌词解析与解密服务。
- `Themes/`: 控件样式定义。

## 依赖

- SharpZipLib

## 许可证

MIT License
