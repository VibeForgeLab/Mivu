<h1 align="center"><img src="src/Assets/mivu-logo.png" width="56" alt=""><br>Mivu</h1>
<p align="center"><b>Small breaks. Lasting knowledge.</b></p>
<p align="center"><a href="https://github.com/VibeForgeLab/Mivu/releases/latest/download/MivuSetup.exe"><img alt="Download for Windows · Windows 10 / 11 x64" src="https://img.shields.io/badge/Windows-10%20%2F%2011%20x64-3574d4?style=for-the-badge" title="Download for Windows"></a></p>
<p align="center"><a href="https://boosty.to/vibeforgelab/single-payment/donation/852294/target?share=target_link"><strong>💜 Support Mivu on Boosty</strong></a></p>

[English](./README.md) · [Русский](./README.ru.md) · [Español](./README.es.md) · [简体中文](./README.zh.md) · [日本語](./README.ja.md) · **[Releases](https://github.com/VibeForgeLab/Mivu/releases)** · **[♡ Sponsors](./SPONSORS.md)**

https://github.com/user-attachments/assets/3e93a49d-522e-4a34-84f0-8e837fed8b5b

<p align="center"><a href="https://vibeforgelab.github.io/films/Mivu-Promo-EN.mp4">Download video · Full HD · 1:06 · EN</a></p>

Spend a lot of time at your computer but struggle to find time to study? Mivu helps you make room for learning with short questions throughout the day. Pick your own topics, set how often questions appear, and build a routine that fits your work or studies.

## What’s new in Mivu 1.8.0

- Choose the installation folder or keep the suggested path. Settings → About Mivu shows the version, VibeForgeLab and the GitHub link. Already using 1.8.0? Run the updated installer manually.
- **Cover every question first.** Mivu works through the active pool without repeats and remembers your place after a restart. Mistakes and skipped cards return sooner. Correct streaks space reviews further apart.
- **See your progress.** Compare topics or combine them on a chart for today, 7 days or 30 days. Track cards shown, answers, accuracy and mistakes. Closing a card does not count as a mistake.
- **Choose when to study.** Start in the tray with Windows, set local active hours across midnight and choose how often one question appears. Manual practice is always available.
- **Understand each picture.** Choose a hint language independently of the interface. Hints that reveal an option wait until you answer. Color-coded categories make the offline catalog easier to scan.

![Mivu 1.8.0](docs/images/Mivu18.png)

<details>
<summary>Previous versions</summary>

## What’s new in Mivu 1.7

- Manage topics in the sidebar and review answers side by side. To remove a topic, open **⋯** beside its name and confirm. No more scrolling to the last question.
- Choose from six themes in Settings. Question pop-ups follow your theme too. The new settings panel brings together language, sound, auto-close, card size and updates.
- The offline catalog now previews each set with a short description or example in all eight interface languages. Refreshed icons, menus, switches and scrollbars. The installer assigns a dedicated icon to the desktop shortcut.

**Lavender · Midnight · Mint · Orchid · Terracotta · Forest**

![Mivu 1.7](docs/images/Mivu17.png)


### What's new in Mivu 1.6

**100 topics · 260 sets · 32,112 exercises per interface language.** Open the offline catalog, search for a subject, choose a level and add it to your rotation. Try country flags and capitals, physics, chemistry, Python, C#, Linux commands, music theory or art history.

- Eight languages with 711 picture cards each. Pick the word, then see the translation. A1–C2 are approximate difficulty bands. No grammar drills.
- Combine levels of the same subject. The tray reminder appears once per profile. Improved question rotation and expanded Bash practice.
- Start with one sample topic or import your own TXT. The new format guide includes a copyable template.

[All sets](catalog/inventory.tsv) · [1.6.0](https://github.com/VibeForgeLab/Mivu/releases/tag/v1.6.0) · [©](src/Assets/catalog-notices.txt)

</details>

## Download and run

**1. [Download for Windows · MivuSetup.exe](https://github.com/VibeForgeLab/Mivu/releases/latest/download/MivuSetup.exe)**

Run **MivuSetup.exe**. The installer includes .NET and installs for your account. Windows may show a SmartScreen warning because the installer has no publisher certificate.

Verified on Windows 11. Windows 10 version 1809 or later is targeted but untested.

<details>
<summary>2. Other option · ZIP</summary>

Download and extract [Mivu 1.8 ZIP](https://github.com/VibeForgeLab/Mivu/releases/latest/download/Mivu-1.8.zip), then run `Mivu.exe` inside the extracted folder. Keep the files together. Windows 10/11 x64 with .NET Desktop Runtime 10 is required. Get it from [Microsoft](https://dotnet.microsoft.com/download/dotnet/10.0).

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

## Sponsors

We’d be grateful for your support as we continue developing Mivu.

[💜 Support Mivu on Boosty](./SPONSORS.md)

## License

[English](LICENSE) · [Русский](LICENSE.ru.md) · [Español](LICENSE.es.md) · [简体中文](LICENSE.zh.md) · [日本語](LICENSE.ja.md)
