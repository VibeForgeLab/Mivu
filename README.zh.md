<img src="./src/Assets/mivu-logo.png" width="72" alt="Mivu">

# Mivu

[English](./README.md) · [Русский](./README.ru.md) · [Español](./README.es.md) · [简体中文](./README.zh.md) · [日本語](./README.ja.md)

经常使用电脑，却很难抽出时间学习？Mivu 在一天中定时显示简短问题，帮你建立适合工作或学习节奏的复习习惯。选择主题并调整问题出现的频率。

导入自己的 TXT 列表，复习词汇、备考、学习驾驶理论或其他感兴趣的内容。浅色、深色、霓虹、森林和暖色外观可选，卡片大小可调，在任务栏旁即可查看答题反馈。

**计划推出** — 应用内主题目录，方便发现和添加问题。

## 为什么使用 Mivu？

长时间学习容易被搁置。Mivu 按你选择的间隔在日常工作中显示简短问题。直接在卡片上回答，即可看到正确答案。

## 使用优势

- **自定义内容** — 将 TXT 文件变成词汇、考试或常识主题。
- **自主节奏** — 选择主题、显示间隔和卡片大小。
- **即时反馈** — 用颜色区分正确和错误答案，可选择自动关闭。
- **托盘运行** — 可选轻柔提示音，提供五种外观。
- **本地保存** — 问题和设置保存在电脑上，练习无需账号或网络。

## 功能

- 从 TXT 导入主题，选择多个主题并重命名。
- 设置显示间隔和窗口大小。
- 即时查看答案反馈，可启用三秒自动关闭和轻柔提示音。
- 支持五种外观和五种界面语言。

## 下载与运行

下载并解压 [Mivu 1.4](https://github.com/VibeForgeLab/Mivu/releases/download/v1.4.0/Mivu-1.4.zip)，运行文件夹中的 `Mivu.exe`。请保留所有文件在同一文件夹内。需要 Windows 10/11 x64 和 [Microsoft](https://dotnet.microsoft.com/download/dotnet/10.0) 的 .NET Desktop Runtime 10。

## 导入问题

点击 **导入 TXT**，选择 UTF-8 文件。每个文件对应一个主题。参见 [example.txt](example.txt)。

```text
1. 哪颗行星离太阳最近？
A. 金星
B. 水星
C. 火星
Answer: B
```

问题从 1 开始连续编号，每题使用 2–5 个 A–E 选项。用 `Answer: B` 标记正确选项。切换界面语言不会翻译问题。

关闭主窗口后程序仍在托盘运行。使用托盘菜单退出。

## 从源码构建

在 Windows 上安装 .NET 10 SDK。在仓库根目录运行 `dotnet build src/RecallBell.csproj -c Release`。可执行文件位于 `src/bin/Release/net10.0-windows/`。

## 许可证

[English](LICENSE) · [Русский](LICENSE.ru.md) · [Español](LICENSE.es.md) · [简体中文](LICENSE.zh.md) · [日本語](LICENSE.ja.md)

---

![Mivu](./docs/images/Mivu-1.png)

<details>
<summary> Mivu </summary>

![Mivu](./docs/images/Mivu-2.png)

![Mivu](./docs/images/Mivu-3.png)

</details>
