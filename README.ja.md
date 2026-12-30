<h1 align="center"><img src="src/Assets/mivu-logo.png" width="56" alt=""><br>Mivu</h1>
<p align="center"><b>すきま時間に、記憶に残る学びを。</b></p>
<p align="center"><a href="https://github.com/VibeForgeLab/Mivu/releases/latest/download/MivuSetup.exe"><img alt="Windows 版をダウンロード · Windows 10 / 11 x64" src="https://img.shields.io/badge/Windows-10%20%2F%2011%20x64-3574d4?style=for-the-badge" title="Windows 版をダウンロード"></a></p>
<p align="center"><a href="https://boosty.to/vibeforgelab/single-payment/donation/852294/target?share=target_link"><strong>💜 Boosty で Mivu を応援</strong></a></p>

[English](./README.md) · [Русский](./README.ru.md) · [Español](./README.es.md) · [简体中文](./README.zh.md) · [日本語](./README.ja.md) · **[リリース](https://github.com/VibeForgeLab/Mivu/releases)** · **[♡ スポンサー](./SPONSORS.ja.md)**

https://github.com/user-attachments/assets/2e4b3b6c-5e4a-4cc9-b20c-1b456282e37d

<p align="center"><a href="https://github.com/VibeForgeLab/Mivu/releases/download/v1.5.0/Mivu.mp4">動画をダウンロード · MP4</a></p>

PC の前で過ごす時間は長いのに、勉強の時間が取れないことはありませんか。Mivu は一日の中で短い問題を表示し、仕事や学習に合った復習習慣を作る手助けをします。テーマと表示間隔を自由に選べます。

## Mivu 1.8.0 の新機能

- インストール先を選択できます。設定の「Mivu について」にバージョン、開発元 VibeForgeLab、GitHub リンクを追加しました。1.8.0 をお使いの方は新しいインストーラーを手動で実行してください。
- 有効な問題を重複なく一巡し、再起動後も続きから学べます。間違いやスキップを優先し、連続正解で復習間隔が延びます。
- 今日・7日間・30日間の表示数、回答数、正答率、誤答数をテーマ別に比較・合算できます。スキップは誤答に含みません。
- Windows 起動時の常駐、日付をまたぐ時間帯設定、いつでも使える手動練習に対応。画像ヒントの言語を選べ、カタログは分類別に色分けされます。

![Mivu 1.8.0](docs/images/Mivu18.png)

<details>
<summary>過去のバージョン</summary>

## Mivu 1.7 の新機能

- サイドバーでテーマを管理し、選択肢を並べて確認できます。テーマ名の横の **⋯** から削除を選んで確認すれば、最後の問題までスクロールする必要はありません。
- 6 種類の配色はポップアップにも反映されます。歯車から言語、音、自動終了、カードサイズ、更新を設定できます。
- オフラインカタログの各セットに 8 言語で説明や例題を追加しました。アイコン、メニュー、スイッチ、スクロールバーを刷新し、デスクトップのショートカットに専用アイコンを設定しました。

**Lavender · Midnight · Mint · Orchid · Terracotta · Forest**

![Mivu 1.7](docs/images/Mivu17.png)


### Mivu 1.6 の新機能

**100 テーマ・260 セット・表示言語ごとに 32,112 問。** オフラインカタログで検索し、難易度で絞り込めます。国旗、首都、物理、化学、Python、C#、Linux コマンド、音楽、美術などを収録。

8 言語に各 711 枚の絵付き単語カードを用意しました。回答後に訳が表示されます。A1～C2 は目安で、文法問題はありません。複数レベルの併用、Bash の練習、TXT テンプレートのコピーに対応。トレイ通知はプロファイルごとに一度だけ表示します。

[全セット](catalog/inventory.tsv) · [1.6.0](https://github.com/VibeForgeLab/Mivu/releases/tag/v1.6.0) · [©](src/Assets/catalog-notices.txt)

</details>

## ダウンロードと起動

**1. [Windows 版をダウンロード · MivuSetup.exe](https://github.com/VibeForgeLab/Mivu/releases/latest/download/MivuSetup.exe)**

**MivuSetup.exe** を実行します。.NET を同梱し、現在のユーザー用にインストールします。 発行元の証明書がないため、Windows が SmartScreen の警告を表示する場合があります。

Windows 11 でテスト済みです。Windows 10 バージョン 1809 以降も対象ですが、未検証です。

<details>
<summary>2. 別の方法 · ZIP</summary>

[Mivu 1.8 ZIP](https://github.com/VibeForgeLab/Mivu/releases/latest/download/Mivu-1.8.zip) をダウンロードして展開し、フォルダー内の `Mivu.exe` を実行します。ファイルは同じフォルダーに置いてください。Windows 10/11 x64 と [Microsoft](https://dotnet.microsoft.com/download/dotnet/10.0) の .NET Desktop Runtime 10 が必要です。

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

## スポンサー

Mivu の開発を応援していただけるとうれしいです。

[💜 Boosty で Mivu を応援](./SPONSORS.ja.md)

## ライセンス

[English](LICENSE) · [Русский](LICENSE.ru.md) · [Español](LICENSE.es.md) · [简体中文](LICENSE.zh.md) · [日本語](LICENSE.ja.md)
