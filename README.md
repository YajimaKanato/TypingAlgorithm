# TypingAlgorithm

## 動作確認

**[ブラウザで入力判定を試す ↗](https://yajimakanato.github.io/TypingAlgorithm/)**

読みを入力して「確定」を押し、試し打ち欄で半角英数キーを押します。「まっちゃ」を `mattilya`、「あんぱん」を `anpann` と打つと、キーごとに区切りとヒントがどう変わるか確認できます。

# 判定の流れ

**打ち方に合わせて、入力単位の区切りとヒントを更新するアルゴリズム**です。アルゴリズム本体は言語に依存せず、分割済みの文字列と各単位の入力候補を使って判定します。

### アルゴリズム

`S = [s₁, …, sₙ]` を入力待ち文字列を分割したリスト、`i` を現在の位置、`p` を打ちかけの文字列とする。`D(s)` は `s` の変換候補を優先順に返す。出題時は `i ← 1`、`p ← ""` とし、各単位の先頭候補をつないでヒントを作る。

1. 文字 `c` を受け取る。
2. `q ← p + c` とする。
3. `sᵢ` の先頭 `k` 文字を `a` とし、`k = |sᵢ|, …, 1` の順に、**`q` で始まる候補 `r ∈ D(a)`** を探す。同じ `a` に候補が複数ある場合は、登録順で最初に合う候補を採用する。
   - 見つかったら `r` を採用する。`sᵢ = a + b` かつ `b ≠ ""` なら、`sᵢ` を `[a, b]` に分け、`b` のヒントに `D(b)` の先頭候補を使う。
   - 見つからなければ言語固有のルールを試す。別の単位で受理した場合は、その単位に `i` を進め、そこで受理した文字列と候補を `q` と `r` にする。受理できなければ、ミスを返し、`p` と `i` を保ったまま 1 に戻る。
4. 採用した候補をヒントに反映する。**`q = r`** なら `p ← ""`、`i ← i + 1` とし、最後の単位を終えたら完了。**`q ≠ r`** なら `p ← q` とする。完了していなければ 1 に戻る。

`TypingSession` が照合と入力位置を管理し、`TypingPattern` が入力単位とヒントを更新します。初期分割と候補の内容、共通の照合で受理できなかったときの追加ルールは、使う言語や入力方式に応じて定義します。

## 日本語での例

### 「まっちゃ」を打つとき

出題時、小さい「っ」は直後の文字とまとめます。「ゃ」「ゅ」「ょ」「ぁ」「ぃ」「ぅ」「ぇ」「ぉ」は直前のまとまりに足します。「まっちゃ」は「っ」と「ち」をまとめ、そこに「ゃ」を足すので、最初は `[ま] [っちゃ]` です。各まとまりの辞書の先頭候補をつなぐと、初期ヒントは `mattya` になります。

| ここまでの入力 | かなの区切り | 表示されるヒント | 起きること |
| --- | --- | --- | --- |
| 出題直後 | `[ま] [っちゃ]` | `mattya` | `ま → ma`、`っちゃ → ttya` を初期候補にする |
| `matt` | `[ま] [っちゃ]` | `mattya` | `ma` は入力済み。`tt` は `ttya` の先頭に合うので、区切りを維持する |
| `matti` | `[ま] [っち] [ゃ]` | `mattilya` | `tti` は「っちゃ」の候補に合わず、先頭の「っち」の候補に合う。「ゃ」を次の単位にする |
| `mattix` | `[ま] [っち] [ゃ]` | `mattixya` | 「ゃ」の候補が `lya` から `xya` に切り替わる |
| `mattixya` | `[ま] [っち] [ゃ]` | `mattixya` | 最後の単位を打ち切り、問題が完了する |

`matt` のあとに `ya` と打てば、「っちゃ」はひとまとまりのまま完了します。**同じ読みでも、実際に打ったキーによって次の入力単位が変わる**のがこの実装の特徴です。初期分割と入力中の再分割は、元の Unity 版から引き継いだ考え方です。[元の初期分割](https://github.com/YajimaKanato/Kinds-of-White/blob/main/Assets/Script/TypingManager.cs#L121-L150) · [元の候補探索](https://github.com/YajimaKanato/Kinds-of-White/blob/main/Assets/Script/TypingManager.cs#L287-L340)

### 「あんぱん」を打つとき

最初の区切りは `[あ] [ん] [ぱ] [ん]` です。「ん」の先頭候補が `nn` なので、初期ヒントは `annpann` になります。

| ここまでの入力 | 現在の入力単位 | 表示されるヒント | 起きること |
| --- | --- | --- | --- |
| 出題直後 | `あ` | `annpann` | 辞書の先頭候補 `a`、`nn`、`pa`、`nn` をつなぐ |
| `an` | 最初の `ん` | `annpann` | `n` が `nn` の先頭に合うので、次のキーを待つ |
| `anp` | `ぱ` | `anpann` | `np` は「ん」の候補に合わない。同じ `p` を「ぱ」で試し、`pa` の先頭に合った時点で「ん」を `n` で確定する |
| `anpa` | 最後の `ん` | `anpann` | `a` で「ぱ」を打ち切り、最後の「ん」に進む |
| `anpann` | 完了 | `anpann` | 最後の「ん」を `nn` で打ち切る |

`annpann` でも完了します。この例の区切りは最後まで `[あ] [ん] [ぱ] [ん]` のままで、次のキーをどの単位に割り当てるかによってヒントが変わります。

# プロジェクト構成

| プロジェクト | 担当 |
| --- | --- |
| `TypingAlgorithm.Core` | 共通の入力判定、分割状態、辞書、問題提供のインターフェース |
| `TypingAlgorithm.Japanese` | 日本語の辞書、分割ルール、入力判定 |
| `TypingAlgorithm.Custom` | 架空言語の辞書、分割ルール、入力判定 |

日本語と架空言語のライブラリはそれぞれ Core を参照します。デモ問題とコンソール操作は `Console/` にあります。

## 外部プロジェクトから使う

外部の .NET 10 プロジェクトの `.csproj` に、使いたいライブラリの `ProjectReference` を追加します。パスは外部プロジェクトの場所に合わせてください。

| 使いたい機能 | 参照するプロジェクト |
| --- | --- |
| 共通アルゴリズムの上に独自ルールを作る | `TypingAlgorithm.Core/TypingAlgorithm.Core.csproj` |
| 日本語版を組み込む | `TypingAlgorithm.Japanese/TypingAlgorithm.Japanese.csproj` |
| 架空言語版を組み込む | `TypingAlgorithm.Custom/TypingAlgorithm.Custom.csproj` |

言語ライブラリを参照すると Core も参照されます。

### 1問分のセッションで出題から入力判定まで行う

**出題するたびに `TypingSession` を1つ作ります。** 問題文は `session.DisplayText`、現在のヒントは `session.Hint` から取得できます。キーを `session.Input(key)` に渡すと、ミス・受理・完了のいずれかが返ります。

次は「抹茶」を1問だけ出題するコンソールの例です。

```csharp
using System;
using TypingAlgorithm;

var dictionary = new ConversionDictionary(JapaneseRomajiMappings.Create());
var question = new TypingQuestion("抹茶", "まっちゃ");
var separator = new JapaneseDestinationSeparator();

var session = TypingGameService.GenerateTypingPattern(
    dictionary, question, separator,
    (pattern, conversion, item) => new JapaneseTypingSession(pattern, conversion, item));

Console.WriteLine($"{session.DisplayText} [{session.Hint}]");

while (true)
{
    var key = Console.ReadKey(intercept: true);
    if (key.Key == ConsoleKey.Escape)
        break;

    TypingResult result = session.Input(key.KeyChar);
    if (result == TypingResult.Completed)
    {
        Console.WriteLine("入力完了");
        break;
    }

    Console.WriteLine(result == TypingResult.Miss ? "ミス" : session.Hint);
}
```

`GenerateTypingPattern()` がセッションの生成に必要な `TypingPattern` を組み立てます。アプリ側が持つのはセッションだけです。複数問を出す場合は、`ITypingQuestionProvider` などから次の問題を取得し、新しいセッションを作ります。辞書と分割ルールは使い回せます。

架空言語版では `CustomLanguage.CreateDictionary()`、`CustomLanguage.Separator`、`CustomLanguage.Session` を使います。

## Unity プロジェクトから使う

Unity 6 を想定しています。Core・日本語版・架空言語版は `netstandard2.1` 向けのライブラリです。ソースまたはビルド済みの DLL を取り込めます。[Unity マニュアルの .NET プロファイル](https://docs.unity3d.com/ja/current/Manual/dotnet-profile-support.html)

### Package Manager から取り込む

Unity の **Window > Package Manager** で **Install package from git URL** を選び、必要な URL を追加します。

**Core**

```text
https://github.com/YajimaKanato/TypingAlgorithm.git?path=/TypingAlgorithm.Core
```

**Japanese**

```text
https://github.com/YajimaKanato/TypingAlgorithm.git?path=/TypingAlgorithm.Japanese
```

**Custom**

```text
https://github.com/YajimaKanato/TypingAlgorithm.git?path=/TypingAlgorithm.Custom
```

共通アルゴリズムだけ使う場合は Core を追加します。日本語版は Core と Japanese、架空言語版は Core と Custom を追加します。Git URL で取り込む場合は先に Core を追加してください。Unity はパッケージの依存関係から Git URL を取得できないため、利用する Unity プロジェクトに各 URL を登録します。[Unity の Git URL ガイド](https://docs.unity3d.com/es/current/Manual/upm-git.html)

取り込み後は、上の例と同じように1問につき1つのセッションを作ります。問題文には `DisplayText`、ヒントには `Hint` を表示し、Unity の文字入力イベントから `session.Input(key)` を呼び出します。

### ソースを取り込む

1. Unity の `Assets/TypingAlgorithm/` に、`TypingAlgorithm.Core/` の C# ソースを置きます。日本語版を使うなら `TypingAlgorithm.Japanese/`、架空言語版なら `TypingAlgorithm.Custom/` の C# ソースも追加します。取り込む対象はライブラリの `.cs` ファイルです。
2. Unity 側のコンポーネントから `TypingGameService.GenerateTypingPattern()` を呼び出してセッションを作ります。`TypingResult.Completed` が返ったら、次の問題のセッションを作ります。

### DLL を取り込む

日本語版の場合は、リポジトリのルートで次を実行します。架空言語版なら `TypingAlgorithm.Custom` を指定します。

```sh
dotnet build TypingAlgorithm.Japanese -c Release
```

各ライブラリの `bin/Release/netstandard2.1/` から、`TypingAlgorithm.Core.dll` と使用する言語の DLL を Unity の `Assets/Plugins/` に配置します。ソースと DLL のどちらか一方を使います。

# 動かし方

.NET 10 SDK を使い、`TypingAlgorithm.slnx` があるフォルダで実行します。

```sh
dotnet run --project Console/Japanese
dotnet run --project Console/Custom
```

日本語デモは全10問で「抹茶」は3問目です。架空言語デモは全3問です。どちらも `Esc` で終了します。

## Web デモをローカルで動かす

ブラウザ版は Core と言語ライブラリをブラウザ内で実行します。ローカルでは次のコマンドで起動します。

```sh
dotnet run --project Web/TypingAlgorithm.Web.csproj
```

GitHub Pages の公開版は `main` の **Web demo** ワークフローで更新します。
