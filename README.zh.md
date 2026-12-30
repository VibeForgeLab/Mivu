<h1 align="center"><img src="src/Assets/mivu-logo.png" width="56" alt=""><br>Mivu</h1>
<p align="center"><b>利用片刻，记得更久。</b></p>
<p align="center"><a href="https://github.com/VibeForgeLab/Mivu/releases/latest/download/MivuSetup.exe"><img alt="下载 Windows 版 · Windows 10 / 11 x64" src="https://img.shields.io/badge/Windows-10%20%2F%2011%20x64-3574d4?style=for-the-badge" title="下载 Windows 版"></a></p>
<p align="center"><a href="https://boosty.to/vibeforgelab/single-payment/donation/852294/target?share=target_link"><strong>💜 在 Boosty 上支持 Mivu</strong></a></p>

[English](./README.md) · [Русский](./README.ru.md) · [Español](./README.es.md) · [简体中文](./README.zh.md) · [日本語](./README.ja.md) · **[发布版本](https://github.com/VibeForgeLab/Mivu/releases)** · **[♡ 赞助](./SPONSORS.zh.md)**

https://github.com/user-attachments/assets/2e4b3b6c-5e4a-4cc9-b20c-1b456282e37d

<p align="center"><a href="https://github.com/VibeForgeLab/Mivu/releases/download/v1.5.0/Mivu.mp4">下载视频 · MP4</a></p>

经常使用电脑，却很难抽出时间学习？Mivu 在一天中定时显示简短问题，帮你建立适合工作或学习节奏的复习习惯。选择主题并调整问题出现的频率。

## Mivu 1.8.0 更新内容

- 可选择安装文件夹。在设置中的“关于 Mivu”可查看版本、开发者 VibeForgeLab 和 GitHub 链接。已安装 1.8.0 的用户请手动运行新版安装程序。
- 先遍历全部启用的题目，不重复，重启后继续。错题和跳过的题目优先复习，连续答对后延长间隔。
- 按今天、7 天或 30 天比较或汇总各主题的展示次数、回答、正确率和错误。跳过不算答错。
- 支持随 Windows 启动到托盘，按当地时间设置跨午夜时段，也可随时手动练习。图片提示语言可单独设置，目录分类以颜色区分。

![Mivu 1.8.0](docs/images/Mivu18.png)

<details>
<summary>历史版本</summary>

## Mivu 1.7 更新内容

- 在侧边栏管理主题，并排查看答案。点击主题旁的 **⋯** 并确认即可删除，无需滚动到底部。
- 六种配色也适用于弹出问题。点击齿轮可设置语言、声音、自动关闭、卡片大小和更新。
- 离线目录的每套题都提供八种界面语言的简介或示例。更新了图标、菜单、开关和滚动条。安装程序为桌面快捷方式指定独立图标。

**Lavender · Midnight · Mint · Orchid · Terracotta · Forest**

![Mivu 1.7](docs/images/Mivu17.png)


### Mivu 1.6 新功能

**100 个主题 · 260 套题 · 每种界面语言 32,112 道练习。** 离线目录支持搜索和按难度筛选，可学习国旗、首都、物理、化学、Python、C#、Linux 命令、音乐和艺术。

八种语言各有 711 张图片词卡，答题后显示翻译。A1–C2 仅供参考，专注词汇，不含语法练习。可同时添加多个级别，新增 Bash 练习和可复制的 TXT 模板。每个用户配置只显示一次托盘提示。

[全部题集](catalog/inventory.tsv) · [1.6.0](https://github.com/VibeForgeLab/Mivu/releases/tag/v1.6.0) · [©](src/Assets/catalog-notices.txt)

</details>

## 下载与运行

**1. [下载 Windows 版 · MivuSetup.exe](https://github.com/VibeForgeLab/Mivu/releases/latest/download/MivuSetup.exe)**

运行 **MivuSetup.exe**。安装程序已包含 .NET，仅为当前用户安装。 安装程序尚无发布者证书，Windows 可能会显示 SmartScreen 警告。

已在 Windows 11 上测试。目标系统还包括 Windows 10 1809 及以上版本，尚未实测。

<details>
<summary>2. 其他方式 · ZIP</summary>

下载并解压 [Mivu 1.8 ZIP](https://github.com/VibeForgeLab/Mivu/releases/latest/download/Mivu-1.8.zip)，运行文件夹中的 `Mivu.exe`。请保留所有文件在同一文件夹内。需要 Windows 10/11 x64 和 [Microsoft](https://dotnet.microsoft.com/download/dotnet/10.0) 的 .NET Desktop Runtime 10。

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

## 赞助

欢迎支持 Mivu 的持续开发。

[💜 在 Boosty 上支持 Mivu](./SPONSORS.zh.md)

## 许可证

[English](LICENSE) · [Русский](LICENSE.ru.md) · [Español](LICENSE.es.md) · [简体中文](LICENSE.zh.md) · [日本語](LICENSE.ja.md)
