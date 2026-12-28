<h1 align="center"><img src="src/Assets/mivu-logo.png" width="56" alt=""><br>Mivu</h1>
<p align="center"><b>Small breaks. Lasting knowledge.</b></p>
<p align="center"><a href="https://github.com/VibeForgeLab/Mivu/releases"><img alt="Releases" src="https://img.shields.io/github/v/release/VibeForgeLab/Mivu?color=8652ef"></a> <img alt="Windows x64" src="https://img.shields.io/badge/Windows-10%20%2F%2011%20x64-3574d4"> <a href="https://github.com/VibeForgeLab/Mivu/releases"><img alt="Downloads" src="https://img.shields.io/github/downloads/VibeForgeLab/Mivu/total?color=47856d"></a></p>

[English](./README.md) · [Русский](./README.ru.md) · [Español](./README.es.md) · [简体中文](./README.zh.md) · [日本語](./README.ja.md) · **[Releases](https://github.com/VibeForgeLab/Mivu/releases)**

[![Watch the demo · 30 s](docs/images/Watch.png)](https://github.com/VibeForgeLab/Mivu/releases/download/v1.5.0/Mivu.mp4)

<p align="center"><a href="https://github.com/VibeForgeLab/Mivu/releases/latest/download/MivuSetup.exe"><b>↓ Download for Windows</b></a>　·　<a href="https://github.com/VibeForgeLab/Mivu/releases/download/v1.5.0/Mivu.mp4">▶ Watch the demo · MP4</a>　·　<a href="https://github.com/VibeForgeLab/Mivu/releases">Releases</a></p>

Spend a lot of time at your computer but struggle to find time to study? Mivu helps you make room for learning with short questions throughout the day. Pick your own topics, set how often questions appear, and build a routine that fits your work or studies.

## Download and run

**1. [Download for Windows · MivuSetup.exe](https://github.com/VibeForgeLab/Mivu/releases/latest/download/MivuSetup.exe)**

Run **MivuSetup.exe**. The installer includes .NET and installs for your account. Windows may show a SmartScreen warning because the installer has no publisher certificate.

Verified on Windows 11. Windows 10 version 1809 or later is targeted but untested.

<details>
<summary>2. Other option · ZIP</summary>

Download and extract [Mivu 1.5 ZIP](https://github.com/VibeForgeLab/Mivu/releases/download/v1.5.0/Mivu-1.5.zip), then run `Mivu.exe` inside the extracted folder. Keep the files together. Windows 10/11 x64 with .NET Desktop Runtime 10 is required. Get it from [Microsoft](https://dotnet.microsoft.com/download/dotnet/10.0).

</details>

## Your own topics, on your schedule

Import your own TXT lists for vocabulary, exam prep, driving theory or any subject you care about. Choose a light, dark, neon, forest or warm theme, adjust the card size, and get instant feedback right beside your taskbar.

![Mivu · Windows 11](docs/images/Desktop.png)

### Updates

Mivu checks GitHub once a day. Choose **Yes** to download, verify and restart. Turn off **Check daily** for manual checks. Updating the ZIP edition installs Mivu in your user profile.

<details>
<summary>Mivu 1.5 · Updates</summary>

![Mivu](docs/images/Dark.png)

</details>

**Planned** — an in-app catalog of question topics to discover and add.

## Import questions

Choose **Import TXT** and select UTF-8 files. Each file becomes a topic. Use this format, or start with [example.txt](example.txt).

```text
1. Which planet is closest to the Sun?
A. Venus
B. Mercury
C. Mars
Answer: B
```

Number questions consecutively from 1. Use 2–5 options labeled A–E and mark the correct option with `Answer: B`. The interface language does not translate imported questions.

Close the main window to keep Mivu in the tray. Use the tray menu to exit.

## Build from source

Install the .NET 10 SDK on Windows. From the repository root run `dotnet build src/RecallBell.csproj -c Release`. The executable is in `src/bin/Release/net10.0-windows/`.

## License

[English](LICENSE) · [Русский](LICENSE.ru.md) · [Español](LICENSE.es.md) · [简体中文](LICENSE.zh.md) · [日本語](LICENSE.ja.md)
