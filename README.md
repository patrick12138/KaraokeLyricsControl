# KaraokeLyricsControl

**English** | [简体中文](README.zh-CN.md)

A WPF karaoke lyrics control library for .NET 6 that supports KRC and KSC lyric formats, per-word highlight timing, and customizable rendering.

## Features
- Parse and render `KRC` (word-timed lyrics) and `KSC` lyrics.
- Built-in reusable controls:
  - `KaraokeLyricsControl`
  - `KaraokeTextBlock`
- KRC decryption support through `KrcDecryptor`.
- Customizable lyric rendering styles (font, stroke, colors, gradients, timing offsets).

## Requirements
- .NET 6 (`net6.0-windows`)
- Windows Presentation Foundation (WPF)

## Quick Start
1. Clone the repository:
   ```bash
   git clone https://github.com/patrick12138/KaraokeLyricsControl.git
   ```
2. Open `KaraokeLyricsControl.sln` in Visual Studio.
3. Build and run the project.

## Project Structure
- `Controls/`: Core lyric rendering controls.
- `Models/`: Lyrics domain models such as `KrcMetadata`, `LyricLine`, and `LyricWord`.
- `Services/`: KRC/KSC parsing and KRC decryption.
- `Themes/`: WPF control styles and templates.

## Dependencies
- [SharpZipLib](https://www.nuget.org/packages/SharpZipLib)

## License
MIT License
