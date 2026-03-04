# KaraokeLyricsControl

[English](README.md) | **简体中文**

一个基于 .NET 6 的 WPF KTV 歌词控件库，支持 KRC 和 KSC 歌词格式、逐字高亮时序与可定制渲染。

## 功能特性
- 支持解析并渲染 `KRC`（逐字歌词）和 `KSC` 歌词。
- 内置可复用控件：
  - `KaraokeLyricsControl`
  - `KaraokeTextBlock`
- 提供 `KrcDecryptor` 用于 KRC 解密。
- 支持歌词渲染样式定制（字体、描边、颜色、渐变、时序偏移等）。

## 环境要求
- .NET 6（`net6.0-windows`）
- Windows Presentation Foundation (WPF)

## 快速开始
1. 克隆仓库：
   ```bash
   git clone https://github.com/patrick12138/KaraokeLyricsControl.git
   ```
2. 使用 Visual Studio 打开 `KaraokeLyricsControl.sln`。
3. 编译并运行项目。

## 目录结构
- `Controls/`：核心歌词渲染控件。
- `Models/`：歌词数据模型，如 `KrcMetadata`、`LyricLine`、`LyricWord`。
- `Services/`：KRC/KSC 解析与 KRC 解密服务。
- `Themes/`：WPF 控件样式与模板。

## 依赖
- [SharpZipLib](https://www.nuget.org/packages/SharpZipLib)

## 许可证
MIT License
