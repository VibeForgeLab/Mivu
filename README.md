<img src="./src/Assets/mivu-logo.png" width="72" alt="Mivu">

# Mivu

[English](./README.md) · [Русский](./README.ru.md) · [Español](./README.es.md) · [简体中文](./README.zh.md) · [日本語](./README.ja.md)

Spend a lot of time at your computer but struggle to find time to study? Mivu helps you make room for learning with short questions throughout the day. Pick your own topics, set how often questions appear, and build a routine that fits your work or studies.

Import your own TXT lists for vocabulary, exam prep, driving theory or any subject you care about. Choose a light, dark, neon, forest or warm theme, adjust the card size, and get instant feedback right beside your taskbar.

**Planned** — an in-app catalog of question topics to discover and add.

## Why Mivu?

Long study sessions are easy to postpone. Mivu brings short practice questions into your normal workday at an interval you choose. Answer directly in the popup and see the correct answer immediately.

## What makes it convenient

- **Your material** — turn simple TXT files into topics for vocabulary, exam preparation or general knowledge.
- **Your pace** — select the topics you want to practice and adjust the interval and card size.
- **Quick feedback** — correct and incorrect answers are clearly highlighted. Optional auto close keeps the card out of your way after answering.
- **Quiet operation** — Mivu stays in the tray, with optional soft sounds and five visual themes.
- **Local storage** — imported questions and preferences are saved on your computer. Practice does not require an account or internet access.

## Features

- Import TXT files as topics, select multiple topics and rename them.
- Set the question interval and choose the popup size.
- See immediate feedback, with optional three-second auto close and soft sounds.
- Choose from five themes and English, Russian, Spanish, Chinese or Japanese.

## Download and run

Download and extract [Mivu 1.4](https://github.com/VibeForgeLab/Mivu/releases/download/v1.4.0/Mivu-1.4.zip), then run `Mivu.exe` inside the extracted folder. Keep the files together. Windows 10/11 x64 with .NET Desktop Runtime 10 is required. Get it from [Microsoft](https://dotnet.microsoft.com/download/dotnet/10.0).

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

---

![Mivu](./docs/images/Mivu-1.png)

<details>
<summary> Mivu </summary>

![Mivu](./docs/images/Mivu-2.png)

![Mivu](./docs/images/Mivu-3.png)

</details>
