<h1 align="center"><img src="src/Assets/mivu-logo.png" width="56" alt=""><br>Mivu</h1>
<p align="center"><b>利用片刻，记得更久。</b></p>
<p align="center"><a href="https://github.com/VibeForgeLab/Mivu/releases"><img alt="发布版本" src="https://img.shields.io/github/v/release/VibeForgeLab/Mivu?color=8652ef"></a> <img alt="Windows x64" src="https://img.shields.io/badge/Windows-10%20%2F%2011%20x64-3574d4"> <a href="https://github.com/VibeForgeLab/Mivu/releases"><img alt="Downloads" src="https://img.shields.io/github/downloads/VibeForgeLab/Mivu/total?color=47856d"></a></p>

[English](./README.md) · [Русский](./README.ru.md) · [Español](./README.es.md) · [简体中文](./README.zh.md) · [日本語](./README.ja.md) · **[发布版本](https://github.com/VibeForgeLab/Mivu/releases)**

[![观看演示 · 30 s](docs/images/Watch.png)](https://github.com/VibeForgeLab/Mivu/releases/download/v1.5.0/Mivu.mp4)

<p align="center"><a href="https://github.com/VibeForgeLab/Mivu/releases/latest/download/MivuSetup.exe"><b>↓ 下载 Windows 版</b></a>　·　<a href="https://github.com/VibeForgeLab/Mivu/releases/download/v1.5.0/Mivu.mp4">▶ 观看演示 · MP4</a>　·　<a href="https://github.com/VibeForgeLab/Mivu/releases">发布版本</a></p>

经常使用电脑，却很难抽出时间学习？Mivu 在一天中定时显示简短问题，帮你建立适合工作或学习节奏的复习习惯。选择主题并调整问题出现的频率。

## 下载与运行

**1. [下载 Windows 版 · MivuSetup.exe](https://github.com/VibeForgeLab/Mivu/releases/latest/download/MivuSetup.exe)**

运行 **MivuSetup.exe**。安装程序已包含 .NET，仅为当前用户安装。 安装程序尚无发布者证书，Windows 可能会显示 SmartScreen 警告。

已在 Windows 11 上测试。目标系统还包括 Windows 10 1809 及以上版本，尚未实测。

<details>
<summary>2. 其他方式 · ZIP</summary>

下载并解压 [Mivu 1.5 ZIP](https://github.com/VibeForgeLab/Mivu/releases/download/v1.5.0/Mivu-1.5.zip)，运行文件夹中的 `Mivu.exe`。请保留所有文件在同一文件夹内。需要 Windows 10/11 x64 和 [Microsoft](https://dotnet.microsoft.com/download/dotnet/10.0) 的 .NET Desktop Runtime 10。

</details>

## 自选主题，自定节奏

导入自己的 TXT 列表，复习词汇、备考、学习驾驶理论或其他感兴趣的内容。浅色、深色、霓虹、森林和暖色外观可选，卡片大小可调，在任务栏旁即可查看答题反馈。

![Mivu · Windows 11](docs/images/Desktop.png)

### 更新

Mivu 每天在 GitHub 上检查一次更新。选择“是”即可下载、验证并重启。取消勾选“每天检查”可改为手动检查。更新 ZIP 版会将 Mivu 安装到用户目录。

<details>
<summary>Mivu 1.5 · 更新</summary>

![Mivu](docs/images/Dark.png)

</details>

**计划推出** — 应用内主题目录，方便发现和添加问题。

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
