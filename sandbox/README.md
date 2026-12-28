# sandbox

Hone の検証用 Unity プロジェクト。コンポーネントの動作確認と、多言語スクリーンショットの撮影に使う。
テンプレートは URP（`backdrop-filter` が URP 限定のため）。

## Editor

| 項目 | 値 |
|---|---|
| Unity | 6000.7.0f1 (ea2b73bb28cf) |
| 基準 | Unity 6.7 LTS |

`ProjectSettings/ProjectVersion.txt` が正。

## 構成

`Assets/Hone/` 配下のみ示す。`Assets/Scenes/` `Assets/Settings/` `Assets/TutorialInfo/` などの URP テンプレート由来のアセットは省略している。

```
Assets/Hone/
  Core/               registry/Core の手コピー
    Runtime/          Hone.Core.asmdef、Core.uss、BackStack.cs（NavigationCancel で最前面の IDismissable を閉じる）、IDismissable.cs、
                      FocusScope.cs（subtree 限定のナビ、trap、初期フォーカスと復元）、INavigationMoveConsumer.cs（方向入力を自分で消費する要素を FocusScope に伝える）
    Editor/           Hone.Core.Editor.asmdef、HoneSync.cs（メニュー `Hone > Sync`）
  UI/                 registry/UI の手コピー
    Hone.Sandbox.UI.asmdef  sandbox 専用（registry には置かない）。UI には asmdef を置かない規約なので、Gallery と PlayMode テストから参照できるよう、
                      利用者が自分の asmdef に UI を乗せる形をここで再現する。Hone.Core を参照し（Dialog.cs が FocusScope と BackStack を使う）、autoReferenced は false（Assembly-CSharp の Experiments に Hone.Button を見せない）
    Button/           Hone.Button（Button.cs、Button.uxml、Button.uss、README.md）
    Dialog/           Hone.Dialog（Dialog.cs、Dialog.uxml、Dialog.uss、README.md）
    MessageWindow/    Hone.MessageWindow（MessageWindow.cs、MessageWindow.uxml、MessageWindow.uss、README.md）
    Switch/           Hone.Switch（Switch.cs、Switch.uxml、Switch.uss、README.md）
    Toggle/           Hone.Toggle（Toggle.cs、Toggle.uxml、Toggle.uss、README.md）
    ToggleGroup/      Hone.ToggleGroup（ToggleGroup.cs、ToggleGroup.uxml、ToggleGroup.uss、README.md）
    Pagination/       Hone.Pagination（Pagination.cs、Pagination.uxml、Pagination.uss、README.md）
    Cycle/            Hone.Cycle（Cycle.cs、Cycle.uxml、Cycle.uss、README.md）
    Tabs/             Hone.Tabs（Tabs.cs、Tabs.uxml、Tabs.uss、README.md）
    Progress/         Hone.Progress（Progress.cs、Progress.uxml、Progress.uss、README.md）
    Card/             見た目だけの Card（.cs を持たない。Card.uxml、Card.uss、README.md）
    Separator/        見た目だけの Separator（.cs を持たない。Separator.uxml、Separator.uss、README.md）
    ScrollArea/       見た目だけの ScrollArea（.cs を持たない。ScrollArea.uxml、ScrollArea.uss、README.md）
    Spinner/          見た目だけの Spinner（.cs を持たない。Spinner.uxml、Spinner.uss、README.md）
  Blocks/             registry/Blocks の手コピー（asmdef は無い。今の block は C# を持たない）
    SettingsScreen/   SettingsScreen（SettingsScreen.uxml、SettingsScreen.uss、README.md）
    ListDetailScreen/ ListDetailScreen（ListDetailScreen.uxml、ListDetailScreen.uss、README.md）
    PauseMenu/        PauseMenu（PauseMenu.uxml、PauseMenu.uss、README.md）
  Tokens.uss          registry/Tokens.uss の手コピー
  HoneTheme.tss       registry/HoneTheme.tss の手コピー。差分は、`hone add` が挿入する各コンポーネントの USS の @import（Button、Dialog、MessageWindow、Switch、Toggle、ToggleGroup、Pagination、Cycle、SettingsScreen、Tabs、Card、Separator、ScrollArea、Progress、Spinner、ListDetailScreen、PauseMenu）と、末尾の :root（--hone-font-body に Sandbox/Fonts/RobotoMono.asset を指定）だけ。
                      利用者が雛形のコメントに従って自分で書く内容に当たる。registry 側を変えたら、この @import と :root を残して同期する
  hone.manifest.json  `hone init` が作る manifest の手書き（`fonts` は空）。`Hone > Sync` が読む。`hone add` が追記する `components` は、Sync が読まないので書いていない
  HonePanelTextSettings.asset   `Hone > Sync` が作った PanelTextSettings（Fallback Font Assets は空）
  Sandbox/            sandbox 固有のアセット。`hone add` がコピーする領域と混ぜない
    Sandbox.unity     PanelRenderer を 1 つ置いたシーン（EventSystem は置かない）
    Sandbox.uxml      空の UXML
    PanelSettings.asset   Theme Style Sheet に HoneTheme.tss、Text Settings に HonePanelTextSettings.asset を割り当て済み（Screen Space）
    WorldSpacePanelSettings.asset   PanelSettings.asset の複製で、Render Mode だけ World Space にしたもの。Theme Style Sheet と Text Settings は同じで、scale mode と pixels per unit は Unity の既定のまま
    WorldSpacePanelSettings2.asset  WorldSpacePanelSettings.asset の複製（中身は同じ）。同じ asset を 2 枚の PanelRenderer に割り当てると同じ panel になるので、WorldSpace/ の 2 枚目の panel 用に分けてある
    Fonts/            検証用フォント。RobotoMono-Regular.ttf（Apache-2.0、Unity Editor 同梱）とその LICENSE、そこから作った Dynamic の FontAsset。
                      DotGothic16-Regular.ttf（SIL OFL 1.1、google/fonts の ofl/dotgothic16）とその OFL.txt、そこから作った Dynamic の DotGothic16.asset
                      （「RoomExp の検証」の (c) の推奨値。RASTER_HINTED、sampling 16、padding 1、atlas の Filter Mode は Point、multi atlas は無効）と、
                      28px で直接ラスタライズする DotGothic16-28.asset（sampling 28。ほかは同じ。行の高さを 35.5 に変えてある。ModelRooms のテキストアドベンチャー風が使う。「既知の事項」）。
                      MPLUSRounded1c-Medium.ttf（SIL OFL 1.1、google/fonts の ofl/mplusrounded1c）とその MPLUSRounded1c-OFL.txt、そこから作った Dynamic の MPLUSRounded1c.asset
                      （Hone > Sync と同じ設定。SDFAA、sampling 90、padding 9、multi atlas 有効）。ModelRooms のクラシック JRPG 風が使う。
                      JF-Dot-Shinonome14.ttf（JF ドット東雲ゴシック 14。パブリックドメイン、自家製フォント工房の jfdotfont-20150527）とその JF-Dot-Shinonome14-LICENSE.txt（配布元のページに書かれた条件の記録。アーカイブにライセンス文書は入っていない）、
                      そこから作った Dynamic の JF-Dot-Shinonome14.asset（RASTER_HINTED、sampling 14、padding 1、atlas 1024 の Filter Mode は Point、multi atlas は無効）。ModelRooms のレトロインディー RPG 風が使う。
                      取得した時点（2026-10）の google/fonts のこのフォルダには OFL.txt が無かったので、MPLUSRounded1c-OFL.txt は、フォントの name table と METADATA.pb の著作権表記に、OFL 1.1 の本文（OFL.txt と同じ）を付けたもの
    Experiments/<Name>/   Issue ごとの検証。FontVar/ は `-unity-font-definition` を USS 変数経由で差し替えられるかの検証
                      FontVar/Resources/Fonts/ は case 3（`resource()`）用の Fonts/RobotoMono.asset の複製。元を作り直したら同期する。
                      Resources 配下なので sandbox のすべての Player ビルドに入る
                      FocusTrap/ は Dialog の focus trap 機構（IgnoreEvent の同 frame 順序、外側へのフォーカス漏れ、フォーカスが無いときの方向入力、EventSystem の有無）の検証
                      TokensExp/ は --hone-font-body（theme の :root）と .hone-text、.hone-focusable の ring の検証（Player の検証を含む）
                      ThemeExp/ は .tss の @import（絶対パス、相対パス）、既定テーマの Button の :focus、既定フォントの FontAsset と日本語の描画の検証
                      WorldSpace/ は World Space の panel に、カメラ経由の入力（PanelInputConfiguration + EventSystem）が届くかと、Hone.Button / Hone.Dialog が World Space の panel で動くかの検証。
                      Hone.Button と Hone.Dialog を型で扱うので、この中にだけ asmdef（Hone.Sandbox.Experiments.WorldSpace.asmdef。Hone.Sandbox.UI を参照し、autoReferenced は false）を置く
                      RoomExp/ はモデルルームの前提（:focus の背景画像のカーソル、ループするアニメーション、ピクセルフォント、範囲を絞ったフォント、文字送り）の検証。
                      RoomExp.tss は RoomExp 専用の theme で、RoomExp.uss を @import する（HoneTheme.tss は変えない）。RoomExp/Fonts/ は (c) の比較用の FontAsset
    Gallery/          多言語スクリーンショットの撮影基盤。TestStrings.json（スクリプトごとの表示名・短文・長文）、Gallery.unity（PanelRenderer が 2 枚。Screen Space の `PanelRenderer` と World Space の `PanelRendererWorldSpace`）/ Gallery.uxml / Gallery.uss、GalleryController（左のメニューで選んだ 1 コンポーネントを右のカードに出す）、
                      GalleryHoneEntries（Hone.Button、開いた状態の Hone.Dialog、2 ページの 1 ページ目を出した Hone.MessageWindow と 2 個の選択肢を出した Hone.MessageWindow、off と on の Hone.Switch、off と on の Hone.Toggle、3 択で 2 番目を選んだ Hone.ToggleGroup、10 ページの 5 ページ目を出した Hone.Pagination、途中と最初の 2 つの Hone.Cycle、3 つのタブで 2 番目を選んだ Hone.Tabs、block の Hone.SettingsScreen と Hone.ListDetailScreen と Hone.PauseMenu を登録する。ListDetailScreen の配線は GalleryListDetailScreen）、GalleryFocus（ring を写すため、読み込み時にカードの中の最初の .hone-focusable にフォーカスを当てる。撮影用に、eval から同じ当て直しを呼ぶ `RefocusLater` を持つ）、
                      Hone.Sandbox.Gallery.asmdef（Tests/PlayMode が参照する。Hone.Sandbox.UI と Hone.Core を参照する）
    ModelRooms/       モデルルームの基盤。同じ構造（はい / いいえ の Dialog とメッセージ）を「素」「USS だけ」「注入あり」の 3 列に並べ、上のルームの Cycle で選んだルームを 2 列目と 3 列目に当てる。ModelRooms.unity（Screen Space の PanelRenderer が 1 枚）/ ModelRooms.uxml / ModelRooms.uss、
                      Message.uxml と YesNo.uxml（全ルーム共通の構造）、ModelRoom（ルームの定義）、ModelRoomsController（登録、列の組み立て、流れ）、ModelRoomsTheme.tss（ModelRooms 専用の theme。HoneTheme.tss と同じ @import に、ルームの USS の @import を足す）、
                      ModelRoomsPanelSettings.asset（PanelSettings.asset の複製で、Theme Style Sheet だけ ModelRoomsTheme.tss）、Hone.Sandbox.ModelRooms.asmdef（Tests/PlayMode が参照する。Hone.Sandbox.UI と Hone.Core を参照し、autoReferenced は false）。
                      ClassicJrpg/ はクラシック JRPG 風のルーム（ClassicJrpg.uss、ClassicJrpgRoom.cs、Cursor.png）。
                      TextAdventure/ はテキストアドベンチャー風のルーム（TextAdventure.uss、TextAdventureRoom.cs、名札の背景の Nameplate.svg と窓の枠と地の WindowFrame.svg、それぞれを ImageMagick で変換した PNG）。フォントは本文が DotGothic16-28.asset の 28px、名札が DotGothic16.asset の 16px。
                      RetroIndieRpg/ はレトロインディー RPG 風のルーム（RetroIndieRpg.uss、RetroIndieRpgRoom.cs、自作のドット絵の Heart.png。8×7 で、import は Point）。フォントは JF-Dot-Shinonome14.asset の 14px。使い方は ModelRooms/README.md
    Icons/            検証用アイコン。hand-finger-right.svg（Tabler Icons、MIT。線の色だけ白に改変）とその TablerIcons-LICENSE.txt。
                      Texture2D として import する（.meta の svgType: 2）。理由は「既知の事項」の SVG の項。ModelRooms のテキストアドベンチャー風が使う
    Tests/EditMode/   EditMode テスト。HoneSyncTests（`Assets/HoneSyncTestsTmp/` に manifest と PanelSettings を作って `HoneSync.Run` を呼び、終わったら消す）
    Tests/PlayMode/   PlayMode テスト。BackStackTests、FocusScopeTests、DialogTests、MessageWindowTests（ページの無い状態の 1 件を除く）、ButtonTests の 1 件（NavigationSubmitEvent）は PanelRenderer を GameObject で作って panel を得る（`UNITY_EDITOR` のときだけコンパイルされる。Editor で実行する）。
                      DialogTests の `_WorldSpace` が付く 2 件（初期フォーカスと overlay の PointerDown）、FocusScopeTests の `Trap_WorldSpace_*`、TabsTests の `worldSpace` 引数を持つテストは、World Space の panel で回す。`SendEvent` で送るので入力経路は通らない
                      ModelRoomsTests は、ModelRooms.unity を additive で読み込んで ModelRoomsController が組んだ 3 列を操作する（Screen Space のみ）
                      GalleryTests は、Gallery.unity を additive で読み込み、PanelRendererWorldSpace を無効にして、Screen Space の GalleryController が組んだメニューと言語の Cycle を操作する
```

`registry/` の内容は手でコピーしている。`hone add` ができたら CLI に置き換える。
シンボリックリンクや `file:` 参照では取り込まない。

## パッケージ

- Input System: 6.7 では core package（`com.unity.inputsystem` 6.7.0）
- Test Framework 1.9.0、UI Test Framework 6.7.0（`com.unity.ui.test-framework`）。どちらも Editor 同梱
- `com.unity.pipeline` 1.0.1: `unity command` で Editor を操作するため。sandbox を 6000.7.0f1 で開くと、Editor が 0.7.0-exp.1 からこの版に上げた。
  1.0 でコマンド名が変わった（`eval_file` は `script eval`、`editor_play` は `editor.playmode start` など）。このファイルの手順は新しい名前で書いてある。古い名前は `No command named '…' is available` になる

## EditMode テストの実行

Editor を閉じた状態で、プロジェクトは絶対パスで渡す（`sandbox` だけだと、同じ名前のディレクトリを持つ他の worktree と曖昧になる）:

```bash
unity test <sandbox の絶対パス> --mode EditMode --editor-version 6000.7.0f1 --output <結果の xml の絶対パス>
```

## PlayMode テストの実行

Editor を閉じた状態（batchmode で別プロセスが走る）:

```bash
unity test sandbox --mode PlayMode --editor-version 6000.7.0f1 --filter "Hone.Sandbox.Tests.SandboxSmokeTests" --output sandbox/test-results.xml
```

`sandbox/` で Editor を開いている状態（`unity command` で同じ Editor に投げる）:

```bash
unity command test run --mode playmode --filter Hone.Sandbox.Tests.SandboxSmokeTests --filter-type TestName --async-tests true
unity command test status
```

どちらも `SandboxSmokeTests.TestRunnerIsAlive`（`Assert.Pass()` 1 件）が通れば基盤は動いている。

`playmode` と `all` は `--async-tests true` が要る。`test run` は結果を待たずに返るので、`test status` が `running` でなくなるまで待って結果を読む。

`--mode` の値は 2 系統で綴りが違う。`unity test` は `PlayMode` / `EditMode`、`unity command test run` は `playmode` / `editor` / `all`（既定 editor）。
`--filter` も、`test run` は大文字小文字を区別しない部分一致。

## Editor の開き方

1. 先に batchmode でコンパイルが通ることを確かめる。コンパイルエラーがあると GUI の Editor は Safe Mode のダイアログで止まる。

   ```bash
   "C:/Program Files/Unity/Hub/Editor/6000.7.0f1/Editor/Unity.exe" -batchmode -nographics -quit -projectPath <sandbox の絶対パス> -logFile <ログの絶対パス>
   ```

   終了コードが 0 で、ログに `error CS` が無いこと。Unity.exe のパスは Hub 既定のインストール先の例。
2. `unity open <sandbox の絶対パス> --editor-version 6000.7.0f1 --args "-automated"`。
   `-automated` が無いと、初回に URP のマテリアル更新ダイアログが出て、人が閉じるまで `unity command` が 503 を返す。

## Gallery（多言語スクリーンショット）

見た目が変わる PR に添付するスクリーンショットを撮る基盤。`GalleryController.Register(name, factory)` で登録したコンポーネントを、左のメニュー（`Hone.ToggleGroup`、name `components`、登録順に `Hone.Button` を縦に並べる）で 1 つ選ぶと、右のカードにそのコンポーネントの列だけが出る。カードの見出し行の左に選んでいるコンポーネントの名前（`Label`、name `component-name`）、右に言語の `Hone.Cycle`（name `language`、`wrap`）がある。列には、英語（`en`）と、Cycle で選んだ 1 スクリプトを、短文・長文で並べる。列の中は en が 1 行目、選んだスクリプトが 2 行目。言語を切り替えても選んでいるコンポーネントは変わらず、コンポーネントを切り替えても言語は変わらない。
外枠（メニューとカードの見出し行）は Hone の部品で作る。カードの中の台（説明、タグ）は `Label` だけで作る（下の説明の段落）。
読み込み時は、メニューの先頭（登録順の先頭の `Hone.Button`）が選ばれる。
選択肢は `Gallery/TestStrings.json` の en 以外を書いた順に並び、表示名は各項目の `name`。初期値は en 以外の先頭で、今は `Japanese`（ファイルの並び順を変えると初期値も変わる）。
登録するのは Hone の部品だけで、Unity 標準の部品は載せない。
`GalleryHoneEntries` が `Hone.Button`（1 つのセルに全 variant を縦に積む。セルは縦並びで幅が決まるので、長文は省略記号になる）を最初に登録する。メニューの初期選択が `Hone.Button` になり、その ring が写る。
続けて `Hone.Dialog`（開いた状態。文字列はタイトルと本文に入れ、ボタンは固定の `Cancel` と `OK`）を、`Hone.MessageWindow`（文字列を 2 ページにして 1 ページ目を即時表示し、次のページがある状態の ▼ を写す。その下に、文字列の 1 ページに固定の `Yes` と `No` の選択肢を付けた窓を積み、選択肢を出した状態（`is-choosing`）を写す）を、`Hone.Switch`（文字列を `label` にした off と on を 1 つのセルに縦に積む。`hone-focusable` を持たないので ring は写らない）を、`Hone.Toggle`（文字列を `text` にした off と on を 1 つのセルに縦に積む。`hone-focusable` を持つので、コンポーネントを選んだだけでは ring は写らず、`RefocusLater` で en の行の off の Toggle に当て直すと写る）を、`Hone.ToggleGroup`（文字列を `text` にした `Hone.Button` を 3 つ並べ、attach の時点で 2 番目を選んだ状態にする。長文の言語では 3 つが均等に縮み、省略記号で切れる。子の `Hone.Button` が `hone-focusable` を持つので、Toggle と同じく `RefocusLater` で 1 つ目の Button に ring が写る）を、`Hone.Pagination`（`pageCount` 10、`value` 4 で `1 … 4 5 6 … 10` を出す。数字と記号だけなので文字列は使わず、言語を切り替えても同じに写る。前の Button が `hone-focusable` を持つので、Toggle と同じく `RefocusLater` で ring が写る）を、`Hone.Cycle`（文字列を 3 つ並べた `choices` で、`value` 1（途中。前後とも有効）と `value` 0（最初。前の Button が disabled）を 1 つのセルに縦に積む。中央の文字列は収まらなければ省略記号で切れ、前後の Button は縮まない（en と Japanese の長文は、Screen Space と World Space のどちらでも切れずに入った。6000.7.0b4。メニューとカードの構成にする前の、セルが広いレイアウトで確かめた）。root が `hone-focusable` を持つので、Toggle と同じく `RefocusLater` で en の行の 1 つ目の root に ring が写る）を、`Hone.Tabs`（文字列を 3 つ並べた `tabs` で `value` 1 を選び、中身は文字列の `Label` と固定文字列の `Hone.Button`。表示されるのは 2 番目の中身だけ。タブは ToggleGroup と同じく均等に広がり、長文の言語では縮んで省略記号になる。タブの `Hone.Button` が `hone-focusable` を持つので、Toggle と同じく `RefocusLater` で en の行の 1 つ目のタブに ring が写る）を、見た目だけの `Hone.Card`（.cs を持たない。見出し・説明・中身・フッターに文字列を入れた Default と `hone-card--compact` を 1 つのセルに縦に積む。見出しと説明と中身の Label は幅に収まらなければ折り返す。`hone-focusable` を持たないので ring は写らない）を、見た目だけの `Hone.Separator`（.cs を持たない。文字列の Label の間に横線を、固定文字列 `Blog` `Docs` `Source` の Label の間に縦線を置いて 1 つのセルに縦に積む。Label はすべて幅に収まらなければ折り返す（縦線の行は短い固定文字列なので、実際には折り返さない）。`hone-focusable` を持たないので ring は写らない）を、見た目だけの `Hone.ScrollArea`（.cs を持たない。高さ 160 に固定した `ScrollView` に、文字列の `Label` を 6 つ入れる。Label は幅に収まらなければ折り返す。6 つの Label が高さ 160 を超えるので、縦のスクロールバーが出る。`hone-focusable` を持たないので ring は写らない）を、`Hone.Progress`（`value` 0、33、66、100 の 4 本を 1 つのセルに縦に積む。title は既定で表示しないので文字列は使わず、言語を切り替えても同じに写る。フォーカスを受けないので ring は写らない）を、見た目だけの `Hone.Spinner`（.cs を持たない。Spinner と文字列の Label を横に並べた行を 1 つのセルに置く。Label は幅に収まらなければ折り返し、Spinner は縮まない。回転は注入しないので、止まった輪のまま写る。`hone-focusable` を持たないので ring は写らない）を、続けて block の `Hone.SettingsScreen`（`Assets/Hone/Blocks/SettingsScreen/SettingsScreen.uxml` を Editor で読み込み、各行の見出しと説明、確認の Dialog のタイトルと本文に文字列を入れる。Cycle の選択肢と ToggleGroup のラベルも文字列にし、Button の文言（Dialog のボタンも）は固定。Destructive の行の Button で確認の Dialog が開き、Cancel と確定で閉じる。UXML が長いので、列の先頭の説明（variant の一覧と使用例）は出さない。一番上の行が en で、その下に選んだ言語の行が続き、2 行は Screen Space と World Space のどちらでも 1 画面に収まらない（Japanese で確認。6000.7.0b4）ので、`scrollOffset` を書き換えて、en の行と選んだ言語の行を 1 枚ずつ撮る）を、続けて block の `Hone.ListDetailScreen`（`Assets/Hone/Blocks/ListDetailScreen/ListDetailScreen.uxml` を Editor で読み込み、画面のタイトルに文字列を入れ、12 件・1 ページ 5 件のサンプルのデータを `GalleryListDetailScreen`（block の README の「配線」と同じ手順）で配線する。行の項目名と詳細の見出しと説明は文字列、行の補足は `#<番号>`、詳細の行の名前と値と決定の Button の文言は固定。最初の項目を選んだ状態で出す。一覧の列（40%）に Pagination の 5 つの Button が収まるよう、`Gallery.uss` がこの列だけ短文と長文を縦に積む。読み込み中と空の状態は、block の root（`.hone-list-detail-screen`）の `userData` にある `GalleryListDetailScreen` の `SetLoading()` と `SetItems(空のリスト)` を eval から呼んで撮る。SettingsScreen と同じく列の先頭の説明は出さない。Screen Space では 1 つの block（高さ約 384）が表示領域（高さ約 610）にほぼ 1 つ分しか収まらないので、`scrollOffset` を書き換えて、en と選んだ言語の短文・長文を 1 枚ずつ撮る。World Space は 1 つの言語の行（短文と長文）が 1 画面に収まる。Japanese で確認。6000.7.0b4）と、最後に block の `Hone.PauseMenu`（`Assets/Hone/Blocks/PauseMenu/PauseMenu.uxml` を Editor で読み込み、ポーズのタイトルと確認のタイトルと本文に文字列を入れる。Button の文言（Resume / Settings / Quit、確認の Cancel / Quit）は固定。block は全面を覆う 2 つの Dialog だけなので、`Gallery.uss` の `.gallery-pause-menu` が block の親（`Instantiate` が返す TemplateContainer）に、幅 480 を基準に行の残りまで伸びる幅と、高さ 320 以上を与え、block は `flex-grow` でそれを埋める。ポーズの Dialog は attach の時点で開き、`resume` で閉じる（4 つ並べるので 4 つとも開いた状態で並び、フォーカスと Cancel の対象は最後に attach されたもの。撮影の ring は `GalleryFocus` が最初の `.hone-focusable` に当て直す）。`quit` で確認の Dialog が重なって開き、`cancel` と `confirm` で閉じる。確認は閉じた状態で並ぶので、確認を開いた状態は `quit` に Submit を送って撮る。SettingsScreen と同じく列の先頭の説明は出さない）を登録する。
列には `gallery-column--<name の "." を "-" にして小文字>` のクラスが付く（例: `gallery-column--hone-dialog`。テストが列の特定に使う。USS で使うのは `gallery-column--hone-listdetailscreen` の行を縦に積む規則だけ）。
列の先頭には、`Register(name, factory, description)` の第 3 引数 `ComponentDescription(variants, uxml)` を渡した部品だけ、説明が出る（`Variants` の一覧と、`Usage` の UXML の使用例。クラスは `gallery-description`）。渡さない部品には説明の領域が出ない。説明はテスト文字列を使わないので、言語を切り替えても変わらず、1 つだけ出る（多言語の比較の対象ではない）。`variants` が null か空の部品は `なし` と出る。
`GalleryHoneEntries` の `Describe(component, variants)` が `Hone/UI/<component>/<component>.uxml` の全文を読んで `uxml` にする。`File` で読むので Editor 専用で、Player ではファイルが無く、説明なしになる。Editor でファイルが無いとき（`component` の誤りやリネーム）は、説明なしにして Console に警告を出す。
`variants` を渡すのは variant を持つ部品だけ。`Hone.Button` は `variant` プロパティの値で、`Enum.GetNames(typeof(Hone.Button.Variant))` から作る。`Hone.Dialog` は README に opt-in の variant として書かれた USS クラス `hone-dialog--blur` を渡す。カードの中の台（説明とタグ）は `Label` だけで作り、Hone の部品は使わない（部品の変更で台の見た目が変わると比較できなくなる）。
Dialog と MessageWindow は親の幅に従う部品なので、`Gallery.uss` はセル（`.gallery-dialog`、`.gallery-message-window`）の基準の幅を px で持ち、行の残りまで伸ばしている（`flex-basis: 0` や割合の幅から伸ばすと 1 文字ずつ折り返す）。
Screen Space の panel は `Sandbox/PanelSettings.asset` の Constant Physical Size（Reference DPI 106）で、倍率は `Screen.dpi` ÷ 106 になる。Game view の `Screen.dpi` は 106 なので倍率は 1 で、論理サイズは Game view の描画解像度そのままになる（6000.7.0b5）。撮影手順で描画解像度を 1200×675 に固定するので、論理サイズは 1200×675 になる。
その Screen Space で `Japanese` を選ぶと、MessageWindow と Dialog は中身の高さが表示領域を超え、ja の行の下端が 1 画面からはみ出す（メニューとカードの構成で、ScrollView の表示領域の高さ約 580 に対し、中身の高さは MessageWindow が 704（選択肢の窓を含む）、Dialog が 719。ほかの言語は確かめていない。6000.7.0b4）。下までスクロールして 2 枚撮る。
収まらないときに下まで見るには、`ScrollView`（name `gallery`）の `scrollOffset` を `unity command script eval` で書き換えながら、`capture game_view` で複数枚撮る。収めるためにセルの幅（`.gallery-dialog` など）は変えない。
コンポーネントは、メニューの代わりに `GalleryController.SelectComponent` で切り替えて撮る（下の「コンポーネントの切り替え」）。言語も、Cycle の代わりに `GalleryController.SelectScript` で切り替えて撮る（eval から panel の要素に届く公開 API が無いため。下の「言語の切り替え」）。
`GalleryController.preview`（カードの中の `ScrollView`、name `gallery`）は、テストと eval から panel の要素に届く入口。UI の読み込みが最後まで済むと入り、それまでは null（`ModelRoomsController.columns` と同じ形）。`preview.panel.visualTree` からメニューや Cycle も引ける。
`GalleryFocus` が当てるのは、UI の読み込み後と `RefocusLater` を呼んだときだけで、当てる先はカードの中（`ScrollView` の中）の最初の `.hone-focusable`。メニューの `Hone.Button` と言語の Cycle も `.hone-focusable` を持つので、範囲をカードの中に絞っている。Play Mode で撮れば、読み込み時の選択（`Hone.Button`）の ring が写る。
コンポーネントや言語を選んだときは当て直さない（メニューで Submit して選ぶたびにフォーカスがカードへ飛んで続けて上下で次の項目へ移れなくなり、Cycle を左右で巡っている途中でもカードへ飛ぶため）。コンポーネントや言語を切り替えるとカードの中が作り直され、フォーカスしていた要素は外れる（Dialog は自分の Cancel にフォーカスを移す）。撮るときは `SelectComponent` と `SelectScript` のあとに `GalleryFocus.RefocusLater()` を呼んで当てる。`RefocusLater` は、読み込みが済んでいない（または失敗した）ときは `SelectComponent` と同じく `InvalidOperationException` を返す。フォーカスを持たないコンポーネント（`Hone.Switch` など）では、当てる対象が無いだけで何も起きず、エラーも出ない。
Hone.Dialog を選ぶと、Dialog の `Open()` が自分の Cancel にフォーカスを移すので、メニューのフォーカスは外れる（Dialog の仕様。直さない）。
背景と文字色は `Gallery.uss` が Hone のトークン（`--hone-color-background` `--hone-color-foreground`）で指定する。

Hone のコンポーネントを載せるときは、`Register` を **sandbox 側のファイル**（例: `Sandbox/Gallery/` 配下）から呼ぶ。`registry/` 配下のコードには書かない（配布物が sandbox の asmdef に依存してしまう）。
呼ぶ時点は `[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]`。`GalleryController` は UI が読み込まれた時点の登録内容で左のメニューを作り、右の列は、コンポーネントか言語を切り替えるたびに、選んだ name の factory で作り直す。それより後の `Register` はメニューに出ず、ログも出ない。
このプロジェクトは Domain Reload を無効にしているので、`Register` した内容は Play をまたいで残る。同じ name の再登録は置き換わる。テストなどで一時的に登録したものは `Unregister` で消す。

撮影手順（Editor は「Editor の開き方」で開いておく）:

```bash
unity command scene open --path Assets/Hone/Sandbox/Gallery/Gallery.unity --project-path <sandbox の絶対パス>
unity command gameobject set_active --target '{"hierarchyPath":"PanelRendererWorldSpace"}' --active false --project-path <sandbox の絶対パス>
# Game view の描画解像度を 1200×675 に固定する（下の set-resolution.cs）
unity command script eval --file <set-resolution.cs の絶対パス> --project-path <sandbox の絶対パス>
unity command editor.playmode start --project-path <sandbox の絶対パス>
# 先頭（Hone.Button）だけ撮るときは、この 1 行を飛ばす。手順は下の「コンポーネントの切り替え」
unity command script eval --file <select-component.cs の絶対パス> --project-path <sandbox の絶対パス>
# 既定（Japanese）だけ撮るときは、この 1 行を飛ばす。手順は下の「言語の切り替え」
unity command script eval --file <select-script.cs の絶対パス> --project-path <sandbox の絶対パス>
# 切り替えてから、RefocusLater の当て直しが終わるまで（DelayMilliseconds の 2 倍）待ってから撮る
unity command capture game_view --width 1920 --height 1080 --output-path <sandbox の絶対パス>/Screenshots/gallery.png --project-path <sandbox の絶対パス>
unity command editor.playmode stop --project-path <sandbox の絶対パス>
gh attach --key <ブランチ名> <sandbox の絶対パス>/Screenshots/gallery.png
```

- 先に Game view の描画解像度を固定する。新しく開いた Editor の Game view はウィンドウの大きさで描画し（6000.7.0b5 では縦長の 802×1372 だった）、そのまま `--width 1920 --height 1080` で撮ると縦につぶれた画像になる（`--width` `--height` は拡大・縮小するだけ。「既知の事項」の `capture game_view` の項目）。`set-resolution.cs` は次の 1 行で、Screen Space は 1200×675、World Space は 1920×1080 を渡す:

  ```csharp
  UnityEditor.PlayModeWindow.SetCustomRenderingResolution(1200, 675, "Gallery 1200x675");
  ```

- `capture game_view` の `--source` は既定の `screen` のまま使う（Game view に写っているものをそのまま撮る。6000.7.0f1 で Screen Space と World Space の両方が写ることを確認）。
- `--output-path` には `Assets/` の外を渡す（`Assets/` の中に保存すると Texture として import されて `.meta` も増える）。
- `--width` `--height` を省くと 1280×720 で撮られる。Play Mode に入ってから撮る。
- `Screenshots/` は gitignore 済み。`gh attach`（`pr-screenshot` スキル）が返す markdown を PR 本文に貼る。

コンポーネントの切り替え（`select-component.cs`。`"Hone.Dialog"` を撮りたい name に替える）:

```csharp
var controllers = UnityEngine.Object.FindObjectsByType<Hone.Sandbox.Gallery.GalleryController>();
if (controllers.Length == 0)
    throw new System.InvalidOperationException("no active GalleryController (is Play Mode on and a panel enabled?)");
foreach (var c in controllers)
{
    c.SelectComponent("Hone.Dialog");
    c.GetComponent<Hone.Sandbox.Gallery.GalleryFocus>().RefocusLater();
}
return controllers.Length;
```

- `SelectComponent` はメニューの ToggleGroup の `value` を変えて ChangeEvent を出す。人が選んだときと同じ経路で右を切り替える。すでに選ばれている name を渡すと何も起きない。name は `GalleryController.Names`（左のメニューの項目）のどれか。
- `RefocusLater` は `GalleryFocus` が読み込み時に行うのと同じ当て直しを、`DelayMilliseconds` 後に行う。当て直しと確認が終わるまで `DelayMilliseconds` の 2 倍かかる。切り替えと撮影は別のコマンドで行う（同じ eval の中で撮らない）。

言語の切り替え（`select-script.cs`。`"ko"` を `TestStrings.json` の en 以外のキーに替えて撮る）:

```csharp
var controllers = UnityEngine.Object.FindObjectsByType<Hone.Sandbox.Gallery.GalleryController>();
if (controllers.Length == 0)
    throw new System.InvalidOperationException("no active GalleryController (is Play Mode on and a panel enabled?)");
foreach (var c in controllers)
{
    c.SelectScript("ko");
    c.GetComponent<Hone.Sandbox.Gallery.GalleryFocus>().RefocusLater();
}
return controllers.Length;
```

- `SelectScript` は言語の Cycle の `value` を変えて ChangeEvent を出す。人が選んだときと同じ経路で切り替える。すでに選ばれている言語を渡すと何も起きない。
- 言語を切り替えても `GalleryFocus` は当て直さないので、続けて `RefocusLater` を呼ぶ（切り替えでカードの中が作り直され、フォーカスしていた要素は外れる。Dialog は自分の Cancel にフォーカスを移す）。
- 切り替えの中（Build）で起きた例外は、ChangeEvent の callback の中で出るので eval には返らない。撮る前に Console に Gallery のエラーが出ていないことを確かめる。
- 切り替えてから `RefocusLater` が当て直すまで、`GalleryFocus` の `DelayMilliseconds` の 2 倍（当て直しと確認）かかる。切り替えと撮影は別のコマンドで行う（同じ eval の中で撮らない）。
- `FindObjectsByType` は有効な GameObject のものだけを返す。片方の panel の GameObject を無効にして撮るときも、そのまま使える。
- eval から `Hone.Sandbox.Gallery` の型は直接参照できる（6000.7.0b2）。`FindObjectsSortMode` を取る版は obsolete なので、引数なしの版を使う。
- eval から panel の要素に届く公開 API は無い（`PanelRenderer` に root を取る API が無い。6000.7.0b2）。`SelectScript` と `SelectComponent` と `preview` がその入口。

`Gallery.unity` の `PanelRenderer`（Screen Space）と `PanelRendererWorldSpace`（World Space）は、同じ `Gallery.uxml`、`GalleryController`、`GalleryFocus` を持つ。
World Space 側は `WorldSpacePanelSettings.asset`、`worldSpaceSizeMode = Fixed`、size 1920×1080、位置 (0, 1, 0)（Main Camera の (0, 1, -10) の正面。距離 10 で Game view にほぼ全面で写る）。
両方有効だと重なるので、撮るのは片方だけにする。両方有効のまま Play すると、読み込み時の確認で `Gallery: the first '.hone-focusable' did not get focus` の LogError が出て、World Space 側のフォーカスが当たらない（6000.7.0b4。原因は確かめていない）。もう一方を `unity command gameobject set_active` で無効化してから Play Mode に入る（上の Screen Space の手順の `set_active` の行がこれ。`GalleryController` に切り替えのフィールドは足していない）。
無効化はシーンに保存しない（保存すると `.unity` に残る）。撮り終えたら、Gallery を保存せずに別のシーンを開いて変更を捨てる（`unity command script eval` で `EditorSceneManager.OpenScene("Assets/Hone/Sandbox/Sandbox.unity", OpenSceneMode.Single)` を呼ぶと、保存ダイアログは出ずに未保存の変更が捨てられた。6000.7.0b2）。

```bash
unity command scene open --path Assets/Hone/Sandbox/Gallery/Gallery.unity --project-path <sandbox の絶対パス>
unity command gameobject set_active --target '{"hierarchyPath":"PanelRenderer"}' --active false --project-path <sandbox の絶対パス>
# Game view の描画解像度を 1920×1080 に固定する（set-resolution.cs は上の Screen Space の注記。引数を 1920, 1080 にする）
unity command script eval --file <set-resolution.cs の絶対パス> --project-path <sandbox の絶対パス>
unity command editor.playmode start --project-path <sandbox の絶対パス>
# 既定（Japanese）だけ撮るときは、この 1 行を飛ばす（select-script.cs は上の「言語の切り替え」）
unity command script eval --file <select-script.cs の絶対パス> --project-path <sandbox の絶対パス>
# 切り替えてから、RefocusLater の当て直しが終わるまで（DelayMilliseconds の 2 倍）待ってから撮る
unity command capture game_view --width 1920 --height 1080 --output-path <sandbox の絶対パス>/Screenshots/gallery-worldspace.png --project-path <sandbox の絶対パス>
unity command editor.playmode stop --project-path <sandbox の絶対パス>
```

- `gameobject set_active` の `--target` に `hierarchyPath` で指定した名前は完全一致で、`PanelRenderer` は `PanelRendererWorldSpace` を巻き込まない（6000.7.0b2 で、`PanelRenderer` だけを無効化して World Space 側が写ることを確認）。
- コンポーネントと言語の切り替えは Screen Space と同じ `SelectComponent` と `SelectScript`。World Space の panel は論理サイズが 1920×1080 で、`Japanese` では、列の上に説明があっても Dialog の en と ja の 2 行が 1 画面に収まる（メニューとカードの構成で、ScrollView の表示領域の高さ 950 に対し、Dialog の中身の高さは 719。MessageWindow は 704（選択肢の窓を含む）。ほかの言語は確かめていない。6000.7.0b4）。収まらないときは、Screen Space と同じく `ScrollView`（name `gallery`）の `scrollOffset` を書き換えながら複数枚撮る。
- 同じ Gallery でも、World Space は論理サイズが 1920×1080 の panel なので、Screen Space と列の幅が違い、省略記号になる位置も違う（6000.7.0b2。原因は調べていない）。

撮った画像で、文字列が読めるか、豆腐（□）になっていないか、行や列がはみ出していないかを人が見る。画像の自動比較はしない。

フォントは同梱しない。既定フォントと fallback で、ar、th などがどう描画されるかを見るのも、この画像の目的のひとつ。

UI の再読み込み（`PanelRenderer.RegisterUIReloadCallback` で登録した reload callback が、もう一度呼ばれること）:

- Play 中に `PanelRenderer` の GameObject を Disable → Enable すると、Enable の次のフレームに reload callback が 1 回呼ばれ、前回と同じインスタンスの root・`components`（ToggleGroup）・`language`（Cycle）が渡る（Screen Space、6000.7.0b4）。
- そのため `GalleryController` は、前回の登録を外してから登録し直す。外さないと同じ要素に登録が重なり、1 回の切り替えで `Build` が複数回走る（Disable → Enable を 1 回したあとで 2 回、2 回したあとで 3 回。6000.7.0b4）。メニューの項目も、前回の項目を消してから足し直す（消さないと項目が重複する）。
- `ModelRoomsController` も同じ構造（ルームの Cycle に `Rebuild` で登録する）で、同じく外してから登録し直す。外さないと、Disable → Enable を 2 回したあとのルームの切り替え 1 回で、3 列の組み直しが 3 回走った（ルームの選択が DropdownField だったときに測った。6000.7.0b4）。
- `unity command gameobject set_active` は Play 中は使えない（`This cannot be used during play mode.`。6000.7.0b4）。再読み込みを試すときは、eval で `GameObject.SetActive(false)` と `SetActive(true)` を別のコマンドで呼ぶ（無効な GameObject は `GameObject.Find` で見つからないので、有効にするほうはシーンのルートから探す）。

## FontVar の Player 検証

`FontVar.unity` は Build Settings に入れていないので、ビルド時にシーンを指定する。`unity command build run` はビルドを予約してすぐ返るので、`build status` が `completed` になるまで待つ。

```bash
unity command build run --project-path <sandbox の絶対パス> --target StandaloneWindows64 --output-path <sandbox の絶対パス>/Build/FontVar/FontVar.exe --scenes '["Assets/Hone/Sandbox/Experiments/FontVar/FontVar.unity"]' --confirm true
unity command build status --project-path <sandbox の絶対パス>
<sandbox の絶対パス>/Build/FontVar/FontVar.exe -screen-fullscreen 0 -screen-width 1280 -screen-height 720 -fontvar-shot <png の絶対パス> -logFile <ログの絶対パス>
```

判定はログの `[FontVarProbe]` 行（Label ごとの `fontAsset`）で行う。スクリーンショットは補助。Probe は失敗時に `LogError` を出し、終了コード 1 で終了する。

## TokensExp の検証

`TokensExp.unity` は `PanelRenderer` を 2 枚置く。`hone` は `Sandbox/PanelSettings.asset`（`HoneTheme.tss`）、`nofont` は `TokensExpNoFont.tss`（`--hone-font-body` を定義しない theme。`:root` に `url("/Assets/…")` と `resource("…")` の変数を置く）。
`TokensExpProbe` が Label の `resolvedStyle.unityFontDefinition` と、`.hone-focusable` の Button に `Focus()` した前後の border をログ（`[TokensExpProbe]`）に出し、最後に `RESULT OK|FAIL` を出す。
`-tokensexp-shot <png>` を渡した Player は、スクリーンショットを保存して終了する（測定の前提が崩れたときは終了コード 1）。Editor の Play Mode では終了しない。

`TokensExp.unity` の依存の中では、`Sandbox/Fonts/RobotoMono.asset` を直接参照するのは `HoneTheme.tss` の `:root` だけにしてある
（プロジェクト全体では FontVar の USS からも参照されるが、このシーンの依存には入らない。`nofont` の 2 つの変数は、同名の Resources 側の複製 `FontVar/Resources/Fonts/RobotoMono.asset` を指す。
Probe は `Resources.Load` で取った複製との同一性で区別する）。Player の検証はこの状態が前提なので、シーンや theme を変えたらビルド前に次で確かめる（`deps.cs` は任意の場所に置く）。

```csharp
// deps.cs。unity command script eval --file <deps.cs の絶対パス> --project-path <sandbox の絶対パス>
var font = "Assets/Hone/Sandbox/Fonts/RobotoMono.asset";
var referrers = new System.Collections.Generic.List<string>();
foreach (var dep in UnityEditor.AssetDatabase.GetDependencies("Assets/Hone/Sandbox/Experiments/TokensExp/TokensExp.unity", true))
    if (dep != font && System.Array.IndexOf(UnityEditor.AssetDatabase.GetDependencies(dep, false), font) >= 0)
        referrers.Add(dep);
return string.Join(",", referrers); // Assets/Hone/HoneTheme.tss だけが返れば前提どおり
```

```bash
unity command build run --project-path <sandbox の絶対パス> --target StandaloneWindows64 --output-path <sandbox の絶対パス>/Build/TokensExp/TokensExp.exe --scenes '["Assets/Hone/Sandbox/Experiments/TokensExp/TokensExp.unity"]' --confirm true
unity command build status --project-path <sandbox の絶対パス>
timeout 120 <sandbox の絶対パス>/Build/TokensExp/TokensExp.exe -screen-fullscreen 0 -screen-width 1280 -screen-height 720 -tokensexp-shot <png の絶対パス> -logFile <ログの絶対パス>
```

結果（Unity 6000.7.0b2、Windows）。「一回限り」と書いた行以外は Probe が毎回判定している値で、Editor の Play Mode と Player で同じだった。「一回限り」の行は、実験用に一時的に書き換えて Editor で測ったもので、今のファイルでは再現しない:

| 確認 | 結果 |
|---|---|
| `HoneTheme.tss` の `:root` の `--hone-font-body: url("project://…")` を `.hone-text` が使う | 通る。`hone.body` が `Sandbox/Fonts` の FontAsset になる。Player でも、この `:root` の変数が唯一の参照元の状態で通る |
| `:root` の変数に `url("/Assets/…")`、`resource("…")` を書く | どちらも Editor と Player で通る（`nofont.path` `nofont.res`）。ただし指す先が Resources 側の複製で、Player ではビルドに必ず入るため、Player で「参照だけでビルドに含まれるか」は見ていない |
| `--hone-font-body` が未定義のとき `.hone-text` | 祖先にフォント指定が無ければ `fontAsset=null`（Unity の既定）。祖先にフォント指定があれば、その値を継承する（`nofont.inherit`。null には戻らない）。警告は出ない |
| `--hone-font-body` が定義済みで、祖先に別のフォント指定があるとき | `.hone-text` の指定が勝つ（`hone.inherit`） |
| （一回限り、Editor のみ）`.hone-focusable:focus`（クラス 1 つ + `:focus`）を `Core.uss` に書く | 既定テーマの Button の `:focus` の枠の色 `rgb(0,106,166)` が勝つ。幅（`--hone-ring-width`）だけ効く。`HoneTheme.tss` 自身に書いた同じ形の規則も負ける。`border-color` を 4 辺の個別指定にしても負ける。UXML の `<Style>` に書いた同じ形の規則は勝つ。<br>6000.7.0b5 では勝つ（下の段落） |
| （一回限り）`.hone-focusable.hone-focusable:focus`（クラスを 2 回）を `Core.uss` に書く | `--hone-color-ring` の色 `rgb(24,24,27)` と幅 2 が効く |
| `HoneTheme.tss` の `@import url("Tokens.uss")` `@import url("Core/Runtime/Core.uss")`（`HoneTheme.tss` 起点の相対パス） | 通る（`.hone-text` と `.hone-focusable` が効く） |

6000.7.0b5 では、`Core.uss` の規則を `.hone-focusable:focus`（クラス 1 つ + `:focus`）にしても、Gallery の focus 中の `Hone.Button` の `resolvedStyle` が `--hone-color-ring`（`#A1A1AA`）と幅 2 になり、既定テーマの Button の `:focus` に勝つ（Screen Space と World Space の両方。Editor で測った。Player は確かめていない）。b4 のリリースノートに、theme style sheet の規則を詳細度に関係なく Unity の組み込みスタイルより上に置く変更があり、b5 で作られた `ProjectSettings/UIToolkitProjectSettings.asset` は `m_EnableLegacyThemePriority: 0` になっている。
ただし `Core.uss` はクラスを 2 回書く。1 回だと `ToggleGroup.uss` の `.hone-toggle-group .hone-button`（`border-color: transparent`）と詳細度が並び、後に読まれるそちらが勝つので、ToggleGroup と Tabs の Button の ring が透明になる（6000.7.0f1、Gallery で測った）。

未確認: 2 枚目の `PanelRenderer`（`nofont`）の Button は `Focus()` してもフォーカスを取れなかった（原因は調べていない）。ring の測定は `hone` の panel だけで行っている。

## FocusTrap の Player 検証

`FocusTrap.unity`（EventSystem なし）と `FocusTrapEventSystem.unity`（EventSystem + `InputSystemUIInputModule` あり）は Build Settings に入れていないので、ビルド時にシーンを指定する。ビルドの待ち方は FontVar と同じ。
`FocusTrapProbe` は Input System の合成デバイス（Gamepad、Keyboard）へ入力を積み、UI map の既定バインディングを通して全ステップを自動で回し、終了する。
`Nav:*` のステップだけは `NavigationMoveEvent` を `SendEvent` で直接送り、入力層を通らない。

```bash
unity command build run --project-path <sandbox の絶対パス> --target StandaloneWindows64 --output-path <sandbox の絶対パス>/Build/FocusTrap/FocusTrap.exe --scenes '["Assets/Hone/Sandbox/Experiments/FocusTrap/FocusTrap.unity"]' --confirm true
unity command build status --project-path <sandbox の絶対パス>
<sandbox の絶対パス>/Build/FocusTrap/FocusTrap.exe -screen-fullscreen 0 -screen-width 1280 -screen-height 720 -logFile <ログの絶対パス>
```

EventSystem あり側は、シーンのパス、`--output-path`、exe 名の 3 箇所を `FocusTrapEventSystem` に読み替え、ログも別のパスにする。
終了コードを見るときは bash から起動するか、PowerShell なら `Start-Process -Wait -PassThru` で待つ（GUI の exe は既定で待たない）。

Probe は trap の成否を判定しない。測定の前提（開始フォーカス、外へ出る対照ステップで入力と描画検出が届いたか、シーンと EventSystem の有無の一致、Error / Exception のログ）が崩れたときだけ `[FocusTrapProbe] FAIL` を出し、終了コード 1 で終了する。
`DONE steps=N failed=0` なら前提は崩れていない。結果はログの `[FocusTrapProbe] RESULT` 行（1 ステップ 1 行）を読む。

| 項目 | 意味 |
|---|---|
| `eventSystem` | scene に `EventSystem` があるか |
| `case` | Issue #12 の表のケース番号。`3-fresh` は起動直後（Probe が一度も `Focus()` を呼んでいない）のケース 3。ケース 4 は専用ステップを持たず、EventSystem あり側で同じステップを回す |
| `mode` | trap の方式。値の意味は `FocusTrapProbe.cs` の `enum Mode` のコメント |
| `start` | 押す前に `Focus()` した要素の指定。`(none)` は `Focus()` しない |
| `input` | 押した入力。`Up` `Down` `Left` `Right` は Gamepad の D-pad、`Tab` `ShiftTab` は Keyboard の state + text event、`TabStateOnly` は state のみ、`Nav:*` は `SendEvent` |
| `startFocused` | 押す直前に実際にフォーカスされていた要素 |
| `final` | +8 の frame 終端のフォーカス |
| `inTrap` | `final` の要素がコンテナ `trap` の中にあるか |
| `firstEvent` | 入力が UI Toolkit のイベント（`NavigationMoveEvent` / `KeyDownEvent`）として最初に届いた frame。`n/a` は届かなかった |
| `settled` | frame 終端の標本で `final` と同じ値が最後まで続き始めた最初の frame。`unchanged` は一度も `startFocused` から動かなかった |
| `outsideSampled` | どれかの標本（`upd` か `eof`）で外側の要素にフォーカスがあったか |
| `outsidePainted` | 外側の要素がフォーカス色で描画されたことが 1 回でもあったか（`generateVisualContent` での代理指標） |
| `samples` | `+N[upd=…,eof=…]`。`upd` は Update 後のコルーチン再開時点（UI Toolkit の処理との前後は未確認）、`eof` は `WaitForEndOfFrame` 後。+0 は押した frame で、`upd` は `-` |
| `notes` | `+N` 付きのイベント・handler・描画の記録 |

frame は押した frame を +0 と数える。D-pad と Tab は入力が次の frame で UI Toolkit に届くので、最小は +1。`Nav:*` は +0 の中で処理される。

## ThemeExp の Player 検証

`ThemeExp.unity`（`PanelRenderer` 3 枚: 絶対パス import の theme、相対パス import の theme、`unity-theme://default` のみの theme）は Build Settings に入れていないので、ビルド時にシーンを指定する。ビルドの待ち方は FontVar と同じ。
`ThemeExpProbe` が case 1〜4 を自動で回し、ログの `[ThemeExpProbe]` 行に値を出す。最後に `RESULT OK` か `RESULT FAIL` の行を出すので、この行が無いログは途中で止まったものとして扱う。
`-themeexp-out <dir>` を渡すと、スクリーンショット（`case2-unfocused.png` `case2-focused.png` `case4-full.png`）を `<dir>` に保存して終了する。測定の前提が崩れたとき（`RESULT FAIL`、120 秒の超過を含む）は終了コード 1。Editor の Play Mode では `Application.Quit` が効かないので、フラグを付けても終了しない。
フラグを付けないとスクリーンショットは保存されず、自動で終了もしない。

```bash
unity command build run --project-path <sandbox の絶対パス> --target StandaloneWindows64 --output-path <sandbox の絶対パス>/Build/ThemeExp/ThemeExp.exe --scenes '["Assets/Hone/Sandbox/Experiments/ThemeExp/ThemeExp.unity"]' --confirm true
unity command build status --project-path <sandbox の絶対パス>
timeout 120 <sandbox の絶対パス>/Build/ThemeExp/ThemeExp.exe -screen-fullscreen 0 -screen-width 1280 -screen-height 720 -themeexp-out <dir の絶対パス> -logFile <ログの絶対パス>
```

`timeout 120` は、Probe 自身の 120 秒のウォッチドッグが効かない固まり方（主スレッドが戻らない）に備えた外側の保険。ログの `CASE4 add` の `+1` は、ラベルを追加した frame の処理時間（`+0` は無い）。

- `ThemeExpMissing.tss` はどのシーンからも使わない。存在しないパスを `@import` したときの症状を見るためのもので、絶対パスと相対パスの 2 行はどちらも同じ `.../ThemeExp/Tokens/Missing.uss` に解決される。`.tss` を再インポートすると Editor.log に `warning: Invalid asset path: '<解決後のパス>'` が 2 行出る。Console には出ない（6000.7.0b2）。`.tss` は Assets 内にあるので、プロジェクトの再インポートのたびに Editor.log に出る。
- Player の Profiler マーカーは、開発ビルドでない Player では取れなかった（6000.7.0b2、Windows。`ProfilerRecorderHandle.GetAvailable` が 82 件で、Probe が対象にするマーカー（カテゴリが `UI` で始まり、名前が `Layout|Font|Text|Glyph|UIR|UIElements|Atlas` に合うもの）が 0 件）。ログでは `CASE4 profiler markers matched=0`。開発ビルドで取れるかは未確認。マーカーが要るときは Editor の Play Mode で回す。ただし Editor の値には、Inspector や Game view など Editor 自身の UI Toolkit パネルの分が同じ frame に合算される。Probe が拾うのは起動時点で登録済みのマーカーだけで、初回ロードで初めて通るコードのマーカーは拾えない可能性がある。
- Editor の Play Mode では、動的に作られた FontAsset と atlas が前回の Play Mode から残ることがあり、case 4 の「初回」の時間にならない。時間は Player の値を読む。
- `CASE3` は `TextSettings` の内部 API を reflection で読む（実験用）。Player では runtime 生成の FontAsset の `name` が空になる（6000.7.0b2）。Editor では `Arial - Regular SDF`。fallback は `faceInfo.familyName` で出している。
- `CASE4` は、日本語が豆腐になっていないかをコードでは判定しない。`case4-full.png` を人が見る。

## WorldSpace の Player 検証

`WorldSpace.unity` は Build Settings に入れていないので、ビルド時にシーンを指定する。ビルドの待ち方は FontVar と同じ。
シーンは Main Camera（(0, 1, -10)）、EventSystem + `InputSystemUIInputModule`、`PanelInputConfiguration`（`processWorldSpaceInput = true`、event camera は Main Camera）、World Space の `PanelRenderer` 2 枚。
どちらも UXML は `WorldSpace.uxml` で、`Hone.Button`（name `target`）を panel の中央に 1 つと、閉じた `Hone.Dialog`（name `dialog`。`Dialog.uxml` の使用例と同じ中身）を root 直下の最後の子に置く。

| panel | GameObject | PanelSettings | 大きさ（`worldSpaceSizeMode = Fixed`） | 位置 |
|---|---|---|---|---|
| 1 枚目 | `PanelRenderer`（`WorldSpaceProbe` が付く） | `WorldSpacePanelSettings.asset` | 1920×1080 | (0, 1, 0) |
| 2 枚目 | `PanelRenderer2` | `WorldSpacePanelSettings2.asset` | 480×300（1 つのダイアログ程度。`--hone-size-dialog` の 512px より狭い） | (5, 1, -2)。1 枚目の手前の右側で、カメラに収まり、1 枚目の Button の中心と重ならない |

`WorldSpaceProbe` は Input System の合成 `Mouse` を作り、ポインタを要素の位置へ動かして press / release を積む。
要素の screen 座標は、要素の `worldBound` の中心を、panel の root の `worldBound` の中心を原点にした値とみなし、`PanelRenderer` の `transform`（panel の中央が位置）で world に直して `Camera.WorldToScreenPoint` に渡して出す。
前提の確認で、各 panel の中央にある Button の中心がこの変換で `transform.position` の screen 座標（2px 以内）に一致することを確かめる。`Screen.width` などは見ない。

ステップ（1 ステップが `RESULT` 行を 1 行出す）:

| ステップ | 対象 | 操作 | 判定 |
|---|---|---|---|
| `hover` | 1 枚目の Button | ポインタを中心へ動かす | `resolvedStyle.opacity` が 1 から 0.9 になる |
| `active` | 同上 | press したまま | `opacity` が 0.8 |
| `focus` | 同上 | release の後 | `focusedElement` が Button で、`borderTopWidth` が押す前より大きい |
| `click` | 同上 | press / release | `clicked` が 1 回 |
| `open` | 1 枚目の Dialog | `Open()` | content が panel の root の中に収まり、幅が `--hone-size-dialog`（max-width）で決まる |
| `overlay` | 同上 | content の外側（panel の左上の角から 12px）を press | `closed` が 1 回発火し、`isOpen` が false |
| `footer` | 同上 | `Open()` して OK の中心を press / release | OK の `clicked` が 1 回 |
| `open-narrow` | 2 枚目の Dialog | `Open()` | content が panel の中に収まり、幅が panel の 90% で決まる |
| `cross-click` | 1 枚目の Button と 2 枚目の Dialog の OK | 続けてクリック | どちらの `clicked` も 1 回 |
| `cross-focus` | 両 panel | 1 枚目の Button に `Focus()` してから、2 枚目の Dialog を `Open()` → `Close()` | 判定しない（前提の、1 枚目の Button がフォーカスを得たことだけ判定）。Open 前 / Open 後 / Close 後の両 panel の `focusedElement` を記録する |

```bash
unity command build run --project-path <sandbox の絶対パス> --target StandaloneWindows64 --output-path <sandbox の絶対パス>/Build/WorldSpace/WorldSpace.exe --scenes '["Assets/Hone/Sandbox/Experiments/WorldSpace/WorldSpace.unity"]' --confirm true
unity command build status --project-path <sandbox の絶対パス>
timeout 120 <sandbox の絶対パス>/Build/WorldSpace/WorldSpace.exe -screen-fullscreen 0 -screen-width 1280 -screen-height 720 -logFile <ログの絶対パス>
```

ログの `[WorldSpaceProbe]` 行を読む。`RESULT step=<名前> … pass=true|false` の行が全ステップ分と、最後に `DONE steps=<件数> failed=0` が出て終了コード 0 なら、全ステップが期待どおり。
Probe は `HEADER`（renderMode、PanelSettings、size mode、layout の大きさ、root と Button の `worldBound`、EventSystem、`PanelInputConfiguration` の有無、Main Camera が event camera か、Button の型）と `POINTER`（要素の `worldBound` と screen 座標）も出す。
失敗はすべて `[WorldSpaceProbe] FAIL <理由>` の行で出し、最後に `[WorldSpaceProbe] FAIL total=<件数> first=<最初の理由>` を出して終了コード 1 で終了する（`DONE` は出さない）。失敗に数えるのは次のとおり:

- panel が 300 frame 以内に準備できない、または 60 秒以内に終わらない
- 測定の前提（2 枚目の panel がある、Button が `Hone.Button` で `worldBound` を持つ、2 枚の PanelSettings が World Space で別の asset、`worldSpaceSizeMode = Fixed`、Dialog が閉じている、EventSystem + `InputSystemUIInputModule`、`processWorldSpaceInput = true` の `PanelInputConfiguration`、Main Camera が event camera、Button の中心の変換が合う）が崩れている。このときは何も押さず、`RESULT` 行も出さない
- どれかのステップの期待値が外れた（`pass=false`）。押した点がカメラの外や後ろにある場合も含む
- Probe 自身以外の Error / Exception / Assert のログ（Probe の `Awake` から終了まで）

`DONE` も `FAIL total=` も無いログは、Probe が動かなかった（シーン違い、コンポーネント欠落）か途中で止まったものとして扱う。外側の `timeout 120` はそのときの保険。
合成 Mouse のほかに実マウスがつながっていると、実マウスの動きでポインタがずれてクリックが外れる可能性がある（未確認。起きても `clicked` が 0 回で FAIL になる側に倒れる）。
Editor の Play Mode では `Application.Quit` が効かないので終了しないが、ログは同じものが出る。

結果（Unity 6000.7.0b2、Windows の Player。3 回回して同じ。`steps=10 failed=0`）:

- World Space の panel では `worldBound` が world 単位になる（pixels per unit 100 の既定のままで、`Hone.Button` は幅 1.27、高さ 0.37）。ただしシーンの world 座標ではなく、panel の位置を原点にした値で、panel（位置 (0, 1, 0)）の中央にある Button の中心はほぼ (0, 0) だった。`worldBound` を `Camera.WorldToScreenPoint` に直接渡しても screen 座標にならない。
- `worldBound` の y は上向き。layout で下にある footer の OK の `worldBound.y` は、root の中心（root の `worldBound` は y -5.4 から 5.4）より小さい負の値だった（-0.66）。上のとおり、root の中心を原点にした値を、y を反転せずに `transform` を通して world に直すと、`Camera.WorldToScreenPoint` の screen 座標でクリックが届く。y を反転すると、footer の OK が中心より上に写り、OK の `clicked` が届かない。
- 1 枚目の Button は、既定の variant で hover の `opacity` が 0.9、active が 0.8、クリックの後に `focusedElement` が Button になり `borderTopWidth` が 1 から 2 になり、`clicked` が 1 回届く。
- 1 枚目（1920×1080）の Dialog は、content が 512×182px で panel の中に収まり、幅は `--hone-size-dialog`（90% は 1728px）で決まる。overlay の押下で閉じ、閉じた後のフォーカスは開く前の Button に戻る。footer の OK の `clicked` が届く。
- 2 枚目（480×300）の Dialog は、content が 432×182px（panel の幅の 90%）で、panel の中に収まる。
- `cross-click`: 2 枚目の Dialog を開いたまま、1 枚目の Button と 2 枚目の OK の `clicked` がどちらも届く。
- `cross-focus`: 1 枚目の Button にフォーカスがある状態から 2 枚目の Dialog を `Open()` すると、2 枚目の Cancel にフォーカスが移り、1 枚目の Button はフォーカスを失った（1 枚目の `focusedElement` が null）。`Close()` の後は両 panel とも null で、1 枚目の Button には戻らない。

## RoomExp の検証

モデルルームの先頭のルームと文字送りの部品が前提にする、UI Toolkit の挙動の検証。Unity 6000.7.0b2（`ProjectSettings/ProjectVersion.txt`）、Windows の Editor の Play Mode で確かめた。

`RoomExp.unity` の構成:

| GameObject | 中身 |
|---|---|
| `Main Camera` | 位置 (0, 1, -10)、縦の FOV 60 |
| `PanelRenderer` | Screen Space。`RoomExpPanelSettings.asset`（`Sandbox/PanelSettings.asset` の複製で、Theme Style Sheet を `RoomExp.tss` に、scale mode を ConstantPixelSize にしたもの。scale は元の 1 のまま）、`RoomExp.uxml`。`RoomExpProbe` が付く |
| `PanelRendererWorldSpace` | World Space。`RoomExpWorldSpacePanelSettings.asset`（`Sandbox/WorldSpacePanelSettings.asset` の複製で、Theme Style Sheet だけ `RoomExp.tss` にしたもの）、`RoomExpWorld.uxml`（(b) と (c) だけ）。760×470、位置 (5.4, -1.65, -0.647)、回転なし |

theme はどちらも `RoomExp.tss`。`HoneTheme.tss` と同じ @import（Dialog を除く）と `:root` の `--hone-font-body`（RobotoMono）に、`RoomExp.uss` の @import を足したもの。
World Space の panel は、カメラから 9.353 の距離に置いてある。描画解像度の高さが 1080px のとき、panel の 1px（pixels per unit 100 なので 0.01 world 単位）が画面の 1px に写る距離で、
1080 × 0.01 / (2 × tan(FOV / 2)) から出した。FOV、描画解像度、pixels per unit のどれかを変えたら距離も出し直す。

```bash
unity command scene open --path Assets/Hone/Sandbox/Experiments/RoomExp/RoomExp.unity --project-path <sandbox の絶対パス>
unity command editor.playmode start --project-path <sandbox の絶対パス>
unity command console get --project-path <sandbox の絶対パス>
unity command editor.playmode stop --project-path <sandbox の絶対パス>
```

ログの `[RoomExpProbe]` 行を読む。`RESULT item=<項目> ok=<true|false> …` が 19 行と、最後に `DONE results=19 expected=19 mismatches=<件数> failures=<件数>` が出る。
`ok` は Issue の仮説どおりだったかで、`false` は結果であって Probe の失敗ではない（今は `e-textelement` の 1 件が `false`。下の表）。
測定の前提が崩れたとき（panel が準備できない、要素が無い、glyph が取れない、対照が期待どおりでない、Probe 以外の Error のログ、60 秒の超過）は `[RoomExpProbe] FAIL` を出して `failures` に数え、その項目の `RESULT` は出さない。
`DONE` の時点で `RESULT` が出ていない項目も `FAIL` にする。`DONE` は、途中で例外が出て止まっても 60 秒の時点で出る。
(c) は判定しない。`HEADER` 行に各 Label の FontAsset の設定を出すので、スクリーンショットを人が見る。

(c) を撮るときは、先に Game view の描画解像度を 1920×1080 に固定する（`unity command script eval` で `UnityEditor.PlayModeWindow.SetCustomRenderingResolution(1920, 1080, "RoomExp 1920x1080");`。
6000.7.0b2 では、この呼び出しで解像度の項目が追加され、Game view がその解像度で描画するようになった）。理由は「既知の事項」の `capture game_view` の項目。
撮影は `capture game_view --width 1920 --height 1080`（Gallery の撮影手順と同じ。World Space の panel も写る）。撮った後は Dynamic の FontAsset のデータを消す（「既知の事項」）。

表の値の出どころは 3 つある。「Probe」と書いたものは `RESULT` 行の値で、Play Mode に入れば毎回出る。それ以外は、検証のときに一度だけ手で測ったもので、リポジトリから自動では再現しない。

- (b) の `@keyframes` と `animation-name: <名前>` の扱い: その形の USS を import して、Console の警告と、できた StyleSheet の規則の数を見た。
- (b) の `RoomExpBlink.asset` の作り方: Editor の内部の型を reflection で呼んだ。`Unity.UIToolkit.Editor.Utilities.UIAnimationClipFactory.CreateNewAsset(<パス>)` でアセットを作り、
  `UnityEditor.UIElements.UIAnimationBinderEditorBindings.GetAllAnimatableProperties` で binding 名を調べ（`UIAnimationBinder` の `exposeRootElement` を true にすると要素自身の `Opacity` が出る）、
  `AnimationUtility.SetEditorCurve` で中の `AnimationClip` に curve を入れた。
- (c) の中間調の画素の割合: 1920×1080 のスクリーンショットで、各 Label の行の範囲のうち、明るさ（0〜255）が背景（24）+ 20 より大きい画素を文字の画素とし、そのうち 230 未満のものの割合を出した。小さいほど縁がにじまない。
- (e) の ar と th の画素比較: 同じスクリーンショットで、途中まで表示した Label と全部表示した Label を、Label の背景色から求めた枠で切り出し、見えている範囲の 1 行目の画素の差を数えた。

結果:

| # | 確認 | 結果 | 採る方式 |
|---|---|---|---|
| (a) | ▶ のカーソルを `:focus` の `background-image` で描けるか | 通る（Probe）。`.room-exp .hone-button:focus`（クラス 2 つ + `:focus`）に `background-image: url("RoomExpCursor.png")`、`background-position-x: left 6px`、`background-position-y: center`、`background-repeat: no-repeat`、`background-size: 8px 8px` を書くと、`resolvedStyle.backgroundImage` がフォーカス前の none から `RoomExpCursor` になる。<br>`layout.width` はフォーカス前後とも 76 で変わらない（親に引き伸ばされない配置で測った）。ただしこれは `padding-left` と `border-width` を状態によらず同じ値にした `.room-exp .hone-button` の規則だけでなく、(d) の `:focus` の規則が Core.uss の ring（`border-width` を変える）を抑えているから。`.room-exp .hone-button` の `border-width: 0` だけでは、フォーカスで ring の幅が付き、幅が変わる。<br>確かめていないこと: クラス 1 つ + `:focus` の規則で書いた場合、既定テーマの Button の `:focus` が触るプロパティ（枠の色）と同じプロパティを書いた場合 | カーソルは `:focus` の `background-image` で描く。`padding-left` は状態によらず同じ値を置き、`border-width` は (d) の形の `:focus` の規則でも固定する（ring とカーソルを両方出すと、ring の分だけ幅が変わる） |
| (b) | ループするアニメーションの手段 | `@keyframes` は受け付けない（手で import して確認）。規則ごと警告なしで捨てられる。`animation-name: <名前>` は `warning: Expected ([ <resource> \| <url> \| none ]#) but found '<名前>'` になる。6000.7 の `animation-name` は、`UIAnimationClip` のアセット（中身は `AnimationClip`）を `url()` で指す形。<br>`UIAnimationClip`（`RoomExpBlink.asset`。opacity の curve、0.5 秒、ループ）を `animation-name: url("RoomExpBlink.asset")` と `animation-iteration-count: infinite` で指すと、Screen Space と World Space の両方で opacity が 0〜1 で動く（Probe）。panel から外して戻すと再開する。ただし作成は UI Toolkit の Animation の Editor が前提で（今回は上のとおり Editor の内部の型を reflection で呼んで作った）、curve の binding 名（要素自身は `Opacity`。子要素は `GetAllAnimatableProperties` が `#<name>/Opacity` を返した）は文書化されていない。<br>`schedule.Execute(...).Every(250)` で `is-dim` クラスを付け外しし、USS の `transition` で動かす形は、両方の panel で動く（Probe）。panel から外している 1 秒の間は tick が 0 回で、戻すと再開する。<br>`experimental.animation`（250ms の 1→0 と 0→1 を `OnCompleted` でつなぐ）も同じく、両方の panel で動き、外すと止まり、戻すと再開する（Probe）。1.5 秒の測定で callback の回数と frame 数が同じ（334 回、334 frame）で、毎 frame 呼ばれていた | `schedule.Execute(...).Every(ms)` でクラスを付け外しし、`transition` で動かす。公開 API だけで済み、何をどう動かすかは状態クラスと `transition` として USS に残るので、利用者が書き換えられる（部品は状態クラスを出すだけで演出を持たない、というモデルルームの方針に合う）。`experimental.animation` は動かす値を C# に書くことになる。USS の `animation-name` は、`UIAnimationClip` の作り方と binding 名が文書化されたら比べ直す |
| (c) | ピクセルフォントが Screen Space と World Space でにじまずに描けるか | DotGothic16 で、描画方式ごとに `font-size` 16px と 32px を並べ、ドットの縁の中間調の画素の割合（上の手で測った値。小さいほどにじまない）を測った。Screen Space（ConstantPixelSize、scale 1）と、上の 1:1 の配置の World Space で同じ値だった。<br>SDFAA、sampling 90（Hone > Sync と同じ値）: 16px で 0.85、32px で 0.46。縁がにじむ。<br>SDFAA_HINTED、sampling 16: 16px で 0.99、32px で 0.92。SDFAA、sampling 90 よりにじむ。<br>RASTER_HINTED、sampling 16、atlas の Filter Mode Point を Advanced Text Generator で描く: 字形が壊れる（字の上に別の字の断片が重なる。atlas を Bilinear にしても同じ）。<br>同じ FontAsset を `-unity-text-generator: standard` で描く: 16px も 32px も 0.00。ドットがそのまま出る。<br>atlas の Point は、Dynamic のデータを消して atlas が作り直された後も残った（`HEADER` 行）。<br>追加の比較（6000.7.0b2 と 6000.7.0b4 で同じ値。b4 は sandbox を一時的に上げて測った）: TTF を `-unity-font-definition` で直に指して Advanced Text Generator で描くと、28px で 0.58、32px で 0.49。SDFAA、sampling 90 と同じにじみ方で、16 の整数倍でもにじむ。<br>28px で直接ラスタライズする `DotGothic16-28.asset`（RASTER_HINTED、sampling 28）と、`RoomExp/Fonts/DotGothic16-Color28Point.asset`（COLOR_HINTED、sampling 28、atlas Point）も、Advanced Text Generator では sampling 16 と同じく字形が壊れる（字の大きさと位置は合っていて、隣の字の断片が混ざる）。`DotGothic16-28.asset` を Standard の生成器で描くと 0.00。<br>6000.7.0b2〜b4 のリリースノートの Known Issues と Issue Tracker に、この症状の項目は見つからなかったので、Unity に報告した（IN-157204）。<br>6000.7.0b5 でも直っていない。上の手順で撮り直すと、Advanced Text Generator で描いた `DotGothic16-Raster16Point`（16px）、`DotGothic16-28`、`DotGothic16-Color28Point` の 3 行は、Screen Space と World Space の両方で b4 と同じく隣の字の断片が混ざる。Standard の生成器の 3 行はドットがそのまま出る（目視。b5 では中間調の割合を測っていない）。<br>6000.7.0f1 では直っている。同じ手順で撮ると、Advanced Text Generator で描いたこの 3 行も、Screen Space と World Space の両方で字形が崩れず、Standard の生成器の行と同じにドットがそのまま出る（目視。中間調の割合は測っていない） |  DotGothic16.asset は RASTER_HINTED、sampling 16（DotGothic16 のドットの格子）、padding 1、atlas の Filter Mode は Point、multi atlas は無効。使う範囲に `-unity-text-generator: standard` を置き、`font-size` は 16 の整数倍にする。Standard の生成器では `Glyph.textRange` と `parsedText` が使えない（(e)）。<br>確かめていないこと: Screen Space の scale mode が ScaleWithScreenSize や ConstantPhysicalSize のときと、DPI などで panel の 1px が画面の整数 px にならないとき、World Space の panel を拡大・縮小・傾けたとき、Standard の生成器で ar や th を描いたときのシェーピング、atlas（1024×1024）に入りきらない数の glyph を使ったとき（multi atlas が無効なので） |
| (d) | 親クラスで範囲を絞った `--hone-font-body` の上書きと、範囲を絞った規則の勝ち負け | 通る（Probe）。`.room-exp { --hone-font-body: url("project://…DotGothic16.asset…"); }` で、`.room-exp` の中の `.hone-text` は DotGothic16、外は `:root` の RobotoMono になる。同じ規則に書いた `-unity-text-generator: standard` も中の Label に継承される（中は Standard、外は Advanced）。<br>`.room-exp .hone-focusable.hone-focusable:focus { border-width: 0 }`（クラス 4 つ分の詳細度）は Core.uss の ring に勝つ（フォーカス後の `borderTopWidth` が 0）。対照の、`.room-exp` の外で同じく `border-width: 0` を置いた Button は、フォーカスで ring の 2 になる（Probe。対照が 2 にならなければ Probe は FAIL にする）。この形が勝つのに必要な最小の形かどうかは確かめていない。<br>この USS は theme（`RoomExp.tss`）から @import して読み込めた | ルームの範囲は `.room-<genre>` の 1 クラスで絞り、フォントは `--hone-font-body` の上書き、focus ring の上書きは `.room-<genre> .hone-focusable.hone-focusable:focus` の形で書く。ルームの USS は theme から @import する |
| (e) | 文字送りで、行の折り返しと高さが動かない方式 | 候補 1（表示済みの部分はそのまま、未表示の部分を `<alpha=#00>` で透明にする）で通る（Probe）。Gallery の `TestStrings.json` の長文を幅 180px、16px の Label に入れ、表示した文字数 0 / 半分 / 全部（ar はつながる文字の境界で切ったものも足して 4 つ）で比べた。2 つの条件で測った。<br>**Advanced Text Generator、フォント指定なし**（Unity の既定フォントと PanelTextSettings の fallback。`.room-exp` の外）: `layout.height` は ja 73、en 45、ar 45、th 45 で、言語ごとにすべて同じ。各行の先頭の文字も同じ。未表示の文字の glyph だけが頂点の alpha 0 で、`parsedText` は本文と同じ。glyph の行と位置は `TextElement.PostProcessTextVertices` の `Glyph.line` と `Glyph.textRange` で取れ、`textRange` は `text` ではなく `parsedText`（タグを除いた文字列）の位置を指す。<br>**Standard の生成器、DotGothic16**（`.room-exp` の中。(c)/(d) の推奨の条件。ja と en だけ）: `layout.height` は ja 78、en 55 で、それぞれ同じ。`Glyph.textRange` と `parsedText` は `NotImplementedException`（Advanced の生成器でしか実装されていない）になるので、行の折り返しは行ごとの glyph の数（ja 11 / 11 / 5、en 18 / 16）で比べ、同じだった。alpha は glyph の並び順で、表示済みの glyph が先頭に連続し、その後ろがすべて 0 だった。Standard では空白が glyph にならない（en の glyph は 34。Advanced は 39）。<br>ar の途中まで表示した字形は、全部表示したときと同じ（手で測った値）。半分の位置はこの文字列ではちょうどアレフ（左につながらない文字）の直後で、見えている範囲の画素が全部表示と完全に一致した。左につながる文字の間で切っても、見えている側の文字はつながる形のまま描かれ、違いは境界の 5px だけだった（シェーピングは未表示の部分を含む文字列全体で行われている）。th も半分の表示の 1 行目が全部表示と画素単位で一致した。<br>本文の `<` は `<noparse>` で囲めばタグとして解釈されない（`HP<10 <b>bold</b>` の `parsedText` が本文と同じ）。ただし本文に `</noparse>` そのものがあると、大文字小文字を問わず（`</NOPARSE>` でも）そこで閉じて以降のタグが解釈される（`a</noparse><b>b</b>` が `ab` になる）。本文の `</noparse>` を大文字小文字を問わずに探し、`<` + `</noparse>` + 元の文字列の 2 文字目以降 + `<noparse>` に置き換えると、文字のまま出る（Advanced で確認）。<br>`StringInfo` の text element の数（Mono 6.13）: 分解形の「が」、e + 結合アクセント、サロゲートペアの絵文字、タイ語の声調記号付きの文字、アラビア語のファトハ付きの文字は 1。ZWJ でつないだ家族の絵文字は 5、国旗（regional indicator 2 つ）は 2、タイ語の SARA AM（ำ）付きの文字は 2 になる | 候補 1 で組む。表示済みと未表示の部分をそれぞれ `<noparse>` で囲み、本文の `</noparse>` は上の形に置き換え、その間に `<alpha=#00>` を置く。1 文字は `StringInfo` の text element 単位で数える。ZWJ の絵文字と国旗は途中の状態が見え、タイ語の SARA AM は 2 回に分けて表示されるが、Gallery の長文（ja、en、ar、th）では字形は崩れない。<br>Standard の生成器で使う部品は、`Glyph.textRange` と `parsedText` に頼らない（例外になる）。<br>確かめていないこと: Standard の生成器での `</noparse>` のエスケープ、Standard の生成器での ar と th |

## 既知の事項

- 別プロジェクトの Editor を同時に開いていると、この Editor の `com.unity.pipeline` サーバーに `unity command` が届かないことがある（`com.unity.pipeline` 0.7.0-exp.1、6000.7.0b2）。
  症状は、`unity status` のこの行が `unreachable` のまま、`unity command` が別プロジェクトの Editor（0.8.0-exp.1）に応答される。
  そのときは `netstat` で、この Editor が `0.0.0.0:7800`、別の Editor が `127.0.0.1:7800` を同時に listen していた。原因は特定していない。
  回避策は、Pipeline のポートを空いている番号に固定すること。`Window/Pipeline/Settings` で作られる `Assets/Settings/Pipeline/EditorPipelineManager.asset` の `m_Port` に番号を入れて Editor を開き直すと、そのポートで応答する。
  このアセットは手元の設定なので `.gitignore` に入れてある。
  このアセットを新規に置いた最初の Editor の起動では読まれない（アセットのインポートが Pipeline の起動より後になる）。もう一度開き直す。
  `com.unity.pipeline` 1.0.1 ではこのアセットは読まれない（`m_Port: 7860` を置いたまま 2 回起動して、どちらも 7800 で応答した。6000.7.0f1）。
  設定は `UserSettings/Packages/com.unity.pipeline/EditorPipelineConfig.json` に移っている（パッケージのコードで確認。この JSON でポートを固定できるかは試していない）。
- OS フォントの fallback に任せている文字（Gallery の日本語など）が、Editor の起動によっては空白になる（6000.7.0f1。4 回の起動のうち 1 回で、その Editor では Play をやり直しても空白のままだった。エラーのログは出ない）。
  Editor を開き直すと出た。原因は特定していない。撮った画像に日本語が写っているかを必ず見る。
- `LegacyRuntime.ttf`（Unity 組み込み）からは `FontAsset` を作れない。`FontAsset.CreateFontAsset(font, ...)` が `null` を返し
  `Unable to load font face for [LegacyRuntime]. Make sure "Include Font Data" is enabled in the Font Import Settings.` の警告が出る（6000.7.0b2）。
  検証用の `FontAsset` は `Fonts/` の TTF から作る。
- Editor の Play Mode で描いた文字の glyph と atlas は、Dynamic の FontAsset のアセットに書き込まれて残る（atlas 1 枚で 1 つが MB 単位になる）。
  Gallery や Experiments を Play Mode で回した後は、`Sandbox/Fonts/*.asset` と `Experiments/RoomExp/Fonts/*.asset` に差分が出る。
  コミットの前に、Play Mode を抜けてから、差分の出た各 FontAsset の `ClearFontAssetData(true)`（公開 API）を `unity command script eval` で呼んで消す（Inspector の Clear Dynamic Data と同じ目的）。
  消すと atlas は 1×1 に戻るが、atlas の Filter Mode は残り、次に描いたときに作り直される（6000.7.0b2）。
- `capture game_view` の `--width` `--height` は、Game view が描画した画像を拡大・縮小するだけで、その解像度で描画し直すわけではない（6000.7.0b2）。
  Game view の描画解像度がウィンドウの大きさのままだと、文字のにじみや 1px の線を判定できない画像になる。画素を見る撮影では、先に `UnityEditor.PlayModeWindow.SetCustomRenderingResolution(<幅>, <高さ>, <名前>)` で描画解像度を撮影の大きさに合わせる。
- SVG は、パッケージを足さなくても Unity 内蔵の SVG importer（`UnityEditor.VectorGraphicsModule` の `SVGImporter`）で import される。既定は UI Toolkit の Vector Image（.meta の `svgType: 3`）。
  ただし Vector Image を `Hone.Button` の `background-image` にすると、そのボタンの文字が描かれなかった（`:focus` のときだけ付けた場合。画像は出る。6000.7.0b2、Screen Space。World Space は未確認）。
  同じ SVG を Texture2D として import する（`svgType: 2`、大きさは `textureWidth` / `textureHeight`）と、画像と文字の両方が出た。`background-image` に使う SVG は Texture2D で import する。
- DotGothic16 を 16 の整数倍でない大きさ（28px）で描くとき（Standard の生成器、6000.7.0b2）:
  16px 用の `DotGothic16.asset`（sampling 16）を引き伸ばすと、字の横や下に別の字のかけらが出て字形が崩れた。TTF を `FontDefinition.FromFont` で直に指すと、崩れはないが縁がにじんだ。
  その大きさで直接ラスタライズする FontAsset（`DotGothic16-28.asset`。RASTER_HINTED、sampling 28、padding 1、atlas 1024、Dynamic、multi atlas 無効、atlas は Point）を作ると、くっきり描けた。
  作り方は HoneSync の `LoadOrCreateFontAsset` と同じ（`FontAsset.CreateFontAsset` の後に `CreateAsset`、atlas と material をサブアセットとして足す）
- 行の間隔は USS では指定できないが、FontAsset の行の高さ（`faceInfo.lineHeight`。Inspector の Line Height）で変えられる。2 行目の位置は 1 行目から lineHeight だけ下がる。
  `DotGothic16-28.asset` は 40.544 を 35.5 に変えた（テキストアドベンチャー風の参考の行の間隔に合わせた。6000.7.0b2、Standard の生成器）
- Standard の生成器で描く Label に `overflow: hidden` があると、文字の位置は正しいのに文字が丸ごと描かれなかった（MessageWindow の名札。`text-overflow` や `letter-spacing` を変えても同じで、`overflow: visible` で出た。6000.7.0b2）。
  Advanced の生成器に切り替えると、箱の下端の外にだけ文字のかけらが見えた
- USS の `z-index` は 6000.7.0b1 で入った（警告なしで読み込まれる）。ただし子要素に `z-index: -1` を付けても、親の枠（border）より奥には描かれなかった。
  MessageWindow の名札（子、`position: absolute`）に付けて、窓の上の枠と重なる部分の画素が、付けないときと完全に同じだった（6000.7.0b2、Screen Space）。
  子を親の枠より奥に見せたいときは、子の画像に親の枠と同じ線を描き込む。兄弟どうしの重なり順に効くかは確かめていない
- `Hone.Core` / `Hone.Core.Editor` は `.cs` が 1 本も無い間は Unity がアセンブリを生成しない。
  `Core/` に最初のスクリプトが入った時点で `Library/ScriptAssemblies/` に現れる。
  `Hone.Core.Editor` は asmdef の `includePlatforms` が `Editor` のみなので、Player ビルドには含まれない。
