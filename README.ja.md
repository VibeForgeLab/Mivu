<h1 align="center"><img src="src/Assets/mivu-logo.png" width="56" alt=""><br>Mivu</h1>
<p align="center"><b>すきま時間に、記憶に残る学びを。</b></p>
<p align="center"><a href="https://github.com/VibeForgeLab/Mivu/releases"><img alt="リリース" src="https://img.shields.io/github/v/release/VibeForgeLab/Mivu?color=8652ef"></a> <img alt="Windows x64" src="https://img.shields.io/badge/Windows-10%20%2F%2011%20x64-3574d4"> <a href="https://github.com/VibeForgeLab/Mivu/releases"><img alt="Downloads" src="https://img.shields.io/github/downloads/VibeForgeLab/Mivu/total?color=47856d"></a></p>

[English](./README.md) · [Русский](./README.ru.md) · [Español](./README.es.md) · [简体中文](./README.zh.md) · [日本語](./README.ja.md) · **[リリース](https://github.com/VibeForgeLab/Mivu/releases)**

[![動画を見る · 30 s](docs/images/Watch.png)](https://github.com/VibeForgeLab/Mivu/releases/download/v1.5.0/Mivu.mp4)

<p align="center"><a href="https://github.com/VibeForgeLab/Mivu/releases/latest/download/MivuSetup.exe"><b>↓ Windows 版をダウンロード</b></a>　·　<a href="https://github.com/VibeForgeLab/Mivu/releases/download/v1.5.0/Mivu.mp4">▶ 動画を見る · MP4</a>　·　<a href="https://github.com/VibeForgeLab/Mivu/releases">リリース</a></p>

PC の前で過ごす時間は長いのに、勉強の時間が取れないことはありませんか。Mivu は一日の中で短い問題を表示し、仕事や学習に合った復習習慣を作る手助けをします。テーマと表示間隔を自由に選べます。

## ダウンロードと起動

**1. [Windows 版をダウンロード · MivuSetup.exe](https://github.com/VibeForgeLab/Mivu/releases/latest/download/MivuSetup.exe)**

**MivuSetup.exe** を実行します。.NET を同梱し、現在のユーザー用にインストールします。 発行元の証明書がないため、Windows が SmartScreen の警告を表示する場合があります。

Windows 11 でテスト済みです。Windows 10 バージョン 1809 以降も対象ですが、未検証です。

<details>
<summary>2. 別の方法 · ZIP</summary>

[Mivu 1.5 ZIP](https://github.com/VibeForgeLab/Mivu/releases/download/v1.5.0/Mivu-1.5.zip) をダウンロードして展開し、フォルダー内の `Mivu.exe` を実行します。ファイルは同じフォルダーに置いてください。Windows 10/11 x64 と [Microsoft](https://dotnet.microsoft.com/download/dotnet/10.0) の .NET Desktop Runtime 10 が必要です。

</details>

## 自分のテーマを、自分のペースで

自分の TXT リストを読み込んで、語彙、試験対策、運転の学科など好きな分野を学べます。ライト、ダーク、ネオン、森林、ウォームの外観とカードのサイズを選び、タスクバーの近くですぐに答えを確認できます。

![Mivu · Windows 11](docs/images/Desktop.png)

### アップデート

Mivu は毎日 GitHub を確認します。「はい」を選ぶとダウンロードと検証の後に再起動します。「毎日確認」をオフにすると手動で確認できます。ZIP 版の更新時にはユーザーフォルダーにインストールされます。

<details>
<summary>Mivu 1.5 · アップデート</summary>

![Mivu](docs/images/Dark.png)

</details>

**今後の予定** — アプリ内のテーマカタログから問題を探して追加できるようにします。

## 問題の読み込み

**TXT を読み込む** を選び、UTF-8 のファイルを指定します。ファイルごとにテーマが作成されます。[example.txt](example.txt) も参照してください。

```text
1. 太陽に最も近い惑星は？
A. 金星
B. 水星
C. 火星
Answer: B
```

問題番号は 1 から連続させ、選択肢を A–E の 2～5 個にします。正解は `Answer: B` で指定します。表示言語を変えても問題文は翻訳されません。

メインウィンドウを閉じてもトレイで動作します。終了にはトレイのメニューを使います。

## ソースからビルド

Windows に .NET 10 SDK をインストールし、リポジトリのルートで `dotnet build src/RecallBell.csproj -c Release` を実行します。EXE は `src/bin/Release/net10.0-windows/` に作成されます。

## ライセンス

[English](LICENSE) · [Русский](LICENSE.ru.md) · [Español](LICENSE.es.md) · [简体中文](LICENSE.zh.md) · [日本語](LICENSE.ja.md)
