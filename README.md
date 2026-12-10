# TypingAlgorithm

**打ち方に合わせて、入力単位の区切りとヒントを更新するアルゴリズム**です。アルゴリズム本体は言語に依存せず、分割済みの文字列と各単位の入力候補を使って判定します。日本語版では、小さいかなの結合や「ん」の確定に日本語固有のルールを使います。

## 「まっちゃ」を打つとき

出題時、小さい「っ」は直後の文字とまとめます。「ゃ」「ゅ」「ょ」「ぁ」「ぃ」「ぅ」「ぇ」「ぉ」は直前のまとまりに足します。「まっちゃ」は「っ」と「ち」をまとめ、そこに「ゃ」を足すので、最初は `[ま] [っちゃ]` です。各まとまりの辞書の先頭候補をつなぐと、初期ヒントは `mattya` になります。

| ここまでの入力 | かなの区切り | 表示されるヒント | 起きること |
| --- | --- | --- | --- |
| 出題直後 | `[ま] [っちゃ]` | `mattya` | `ま → ma`、`っちゃ → ttya` を初期候補にする |
| `matt` | `[ま] [っちゃ]` | `mattya` | `ma` は入力済み。`tt` は `ttya` の先頭に合うので、区切りを維持する |
| `matti` | `[ま] [っち] [ゃ]` | `mattilya` | `tti` は「っちゃ」の候補に合わず、先頭の「っち」の候補に合う。「ゃ」を次の単位にする |
| `mattix` | `[ま] [っち] [ゃ]` | `mattixya` | 「ゃ」の候補が `lya` から `xya` に切り替わる |
| `mattixya` | `[ま] [っち] [ゃ]` | `mattixya` | 最後の単位を打ち切り、問題が完了する |

`matt` のあとに `ya` と打てば、「っちゃ」はひとまとまりのまま完了します。**同じ読みでも、実際に打ったキーによって次の入力単位が変わる**のがこの実装の特徴です。初期分割と入力中の再分割は、元の Unity 版から引き継いだ考え方です。[元の初期分割](https://github.com/YajimaKanato/Kinds-of-White/blob/main/Assets/Script/TypingManager.cs#L121-L150) · [元の候補探索](https://github.com/YajimaKanato/Kinds-of-White/blob/main/Assets/Script/TypingManager.cs#L287-L340)

## 「あんこ」を打つとき

最初の区切りは `[あ] [ん] [こ]` です。「ん」の先頭候補が `nn` なので、初期ヒントは `annko` になります。

| ここまでの入力 | 現在の入力単位 | 表示されるヒント | 起きること |
| --- | --- | --- | --- |
| 出題直後 | `あ` | `annko` | 辞書の先頭候補 `a`、`nn`、`ko` をつなぐ |
| `an` | `ん` | `annko` | `n` が `nn` の先頭に合うので、次のキーを待つ |
| `ank` | `こ` | `anko` | `nk` は「ん」の候補に合わない。同じ `k` を「こ」で試し、`ko` の先頭に合った時点で「ん」を `n` で確定する |
| `anko` | 完了 | `anko` | `o` で「こ」を打ち切る |

`annko` でも完了します。この例の区切りは最後まで `[あ] [ん] [こ]` のままで、次のキーをどの単位に割り当てるかによってヒントが変わります。

## 判定の流れと設計

1. **`JapaneseDestinationSeparator`** が出題時の区切りを作り、**`ConversionDictionary`** が各まとまりのローマ字候補を返します。
2. **`TypingSession`** が、打ちかけの文字列に今回のキーを足して照合します。現在のまとまり全体を先に試し、候補の先頭に合わなければ、かなの末尾を1文字ずつ外して調べます。
3. **`TypingPattern`** が、採用した候補でヒントを更新します。短いまとまりに合った場合は、残りのかなを直後に挿入し、それを次の入力単位にします。
4. **`TypingSession`** は候補を打ち切ったら次の単位に進みます。どの候補にも合わないキーはミスになり、直前までの入力を保ちます。

候補の照合・再分割・進捗更新は `TypingPattern` と `TypingSession` の共通処理です。出題時の日本語の分割は `JapaneseDestinationSeparator` が、「ん」を次のキーで確定する判定は `JapaneseTypingSession` が担当します。

## 現時点の課題

- **辞書にない入力単位。** 初期分割や再分割で辞書にない単位ができると、その単位で入力が止まる場合があります。
- **候補順による曖昧さ。** 最初に合った候補を採用するため、`n` と `nn` のように候補の先頭が重なる場合は、辞書の登録順が確定のタイミングに影響します。

## プロジェクト構成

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

言語ライブラリを参照すると Core も参照されます。たとえば日本語版は、呼び出し側のキー入力を `session.Input(key)` に渡して使えます。

```csharp
using TypingAlgorithm;

var dictionary = new ConversionDictionary(JapaneseRomajiMappings.Create());
var pattern = new TypingPattern(dictionary, "まっちゃ", new JapaneseDestinationSeparator());
var session = new JapaneseTypingSession(pattern, dictionary);
```

架空言語版では `CustomLanguage.CreateDictionary()`、`CustomLanguage.Separator`、`CustomLanguage.Session` を使います。

## Unity プロジェクトから使う

Unity 6 を想定しています。Core・日本語版・架空言語版は `netstandard2.1` 向けのライブラリです。ソースまたはビルド済みの DLL を取り込めます。[Unity マニュアルの .NET プロファイル](https://docs.unity3d.com/ja/current/Manual/dotnet-profile-support.html)

### Package Manager から取り込む

Unity の **Window > Package Manager** で **Install package from git URL** を選び、必要な URL を追加します。

| パッケージ | Git URL |
| --- | --- |
| Core | `https://github.com/YajimaKanato/TypingAlgorithm.git?path=/TypingAlgorithm.Core` |
| Japanese | `https://github.com/YajimaKanato/TypingAlgorithm.git?path=/TypingAlgorithm.Japanese` |
| Custom | `https://github.com/YajimaKanato/TypingAlgorithm.git?path=/TypingAlgorithm.Custom` |

共通アルゴリズムだけ使う場合は Core を追加します。日本語版は Core と Japanese、架空言語版は Core と Custom を追加します。Git URL で取り込む場合は先に Core を追加してください。Unity はパッケージの依存関係から Git URL を取得できないため、利用する Unity プロジェクトに各 URL を登録します。[Unity の Git URL ガイド](https://docs.unity3d.com/es/current/Manual/upm-git.html)

取り込み後は、下記と同じように Unity 側の文字入力を `TypingSession.Input()` に渡します。

### ソースを取り込む

1. Unity の `Assets/TypingAlgorithm/` に、`TypingAlgorithm.Core/` の C# ソースを置きます。日本語版を使うなら `TypingAlgorithm.Japanese/`、架空言語版なら `TypingAlgorithm.Custom/` の C# ソースも追加します。取り込む対象はライブラリの `.cs` ファイルです。
2. 出題時に Unity 側のコンポーネントから `TypingPattern` と `TypingSession` を作ります。文字入力イベントで1文字ずつ `session.Input(key)` に渡し、画面には `pattern.Hint` を表示します。`TypingResult.Completed` が返ったら次の問題に進みます。

### DLL を取り込む

日本語版の場合は、リポジトリのルートで次を実行します。架空言語版なら `TypingAlgorithm.Custom` を指定します。

```sh
dotnet build TypingAlgorithm.Japanese -c Release
```

各ライブラリの `bin/Release/netstandard2.1/` から、`TypingAlgorithm.Core.dll` と使用する言語の DLL を Unity の `Assets/Plugins/` に配置します。ソースと DLL のどちらか一方を使います。

## 動かし方

.NET 10 SDK を使い、`TypingAlgorithm.slnx` があるフォルダで実行します。

```sh
dotnet run --project Console/Japanese
dotnet run --project Console/Custom
```

日本語デモは全10問で「抹茶」は3問目です。架空言語デモは全3問です。どちらも `Esc` で終了します。
