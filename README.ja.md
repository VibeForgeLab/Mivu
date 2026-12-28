<img src="./src/Assets/mivu-logo.png" width="72" alt="Mivu">

# Mivu

[English](./README.md) · [Русский](./README.ru.md) · [Español](./README.es.md) · [简体中文](./README.zh.md) · [日本語](./README.ja.md)

PC の前で過ごす時間は長いのに、勉強の時間が取れないことはありませんか。Mivu は一日の中で短い問題を表示し、仕事や学習に合った復習習慣を作る手助けをします。テーマと表示間隔を自由に選べます。

自分の TXT リストを読み込んで、語彙、試験対策、運転の学科など好きな分野を学べます。ライト、ダーク、ネオン、森林、ウォームの外観とカードのサイズを選び、タスクバーの近くですぐに答えを確認できます。

**今後の予定** — アプリ内のテーマカタログから問題を探して追加できるようにします。

## Mivu を使う理由

長い学習時間は後回しになりがちです。Mivu は選んだ間隔で日常の作業中に短い問題を表示します。カード上で回答すると、すぐに正解を確認できます。

## 便利な点

- **自分の教材** — TXT を語彙、試験対策、一般知識などのテーマにできます。
- **自分のペース** — テーマ、表示間隔、カードの大きさを選べます。
- **すぐに確認** — 正誤を色で表示し、自動終了も選べます。
- **トレイで動作** — 控えめな音と 5 種類の外観を利用できます。
- **ローカル保存** — 問題と設定は PC に保存され、練習にアカウントやインターネットは不要です。

## 機能

- TXT からテーマを読み込み、複数選択や名前の変更ができます。
- 表示間隔とウィンドウサイズを設定できます。
- 回答の結果をすぐに表示し、3 秒後の自動終了と控えめな音を選べます。
- 5 種類の外観と 5 つの表示言語に対応しています。

## ダウンロードと起動

[Mivu 1.4](https://github.com/VibeForgeLab/Mivu/releases/download/v1.4.0/Mivu-1.4.zip) をダウンロードして展開し、フォルダー内の `Mivu.exe` を実行します。ファイルは同じフォルダーに置いてください。Windows 10/11 x64 と [Microsoft](https://dotnet.microsoft.com/download/dotnet/10.0) の .NET Desktop Runtime 10 が必要です。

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

---

![Mivu](./docs/images/Mivu-1.png)

<details>
<summary> Mivu </summary>

![Mivu](./docs/images/Mivu-2.png)

![Mivu](./docs/images/Mivu-3.png)

</details>
