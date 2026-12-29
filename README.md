# さん！しーる

小学生向けの算数クイズと、平成のシール帳をモチーフにしたWindows向けゲームです。1〜6年生から学年を選び、5問に正解するともらえるシールで、自分の手帳を飾れます。

[Windows版をダウンロード](https://github.com/cainaizhitian88-netizen/san-seal/releases/latest) · [勉強画面を見る](docs/images/study.png)

![5つの絵柄を3つのレア度で並べたシール帳](docs/images/sticker-album.png)

## 遊び方

1. GitHub ReleasesのWindows版ZIPを展開し、`HamsterAndStickers.exe` を開きます。
2. 「勉強」タブで学年と難しさを選び、3択の計算問題に答えます。5問に正解すると、難しさに応じたシールが1枚もらえます。
3. 「シール帳」タブでシールを選び、好きな場所をクリックして貼ります。ドラッグで移動でき、右クリックでトレーに戻せます。集めたシールと配置は端末に自動保存されます。

## 工夫したところ

- **5問の先に楽しみを置く。** まちがえたときは同じ問題を解き直せます。5問目の正解でごほうびが出るようにして、短い一回のプレイでシールを手に入れられるようにしました。
- **大きさと質感でレア度を見せる。** ノーマルは通常サイズ、レアは1.25倍でオーロラ仕上げ、スペシャルは1.5倍のウォーターシールです。ハート・リボン・うさぎ・猫・音符の5絵柄に共通のルールを適用しています。
- **シール帳を触る楽しさを作る。** ページをめくる動きと、シールがぷにっと貼り付く動きを付けました。ウォーターシールをドラッグすると、水面とラメが揺れ、手を離すと徐々に静まります。

![猫のウォーターシールを動かすと水面とラメが揺れる](docs/images/water-sticker.gif)

## 実装

Unity 6.7 LTS (`6000.7.1f1`)、C#、Unity UI、ShaderLab/HLSLで制作しました。

| 機能 | 主なファイル |
| --- | --- |
| 学年と難しさごとの計算問題・正誤判定 | [ArithmeticQuiz.cs](Assets/Notebook/ArithmeticQuiz.cs) |
| クイズ・報酬・シール帳の画面の切り替え | [NotebookGame.cs](Assets/Notebook/NotebookGame.cs)、[NotebookView.cs](Assets/Notebook/NotebookView.cs) |
| シールの所持数・配置・自動保存 | [NotebookProgress.cs](Assets/Notebook/NotebookProgress.cs)、[NotebookSave.cs](Assets/Notebook/NotebookSave.cs) |
| オーロラとウォーターシールの描画 | [StickerSurface.cs](Assets/Notebook/StickerSurface.cs)、[StickerFinish.shader](Assets/Notebook/Resources/NotebookStickers/StickerFinish.shader) |

ウォーターシールはドラッグの移動量から水面の傾きと揺れを計算します。シェーダーで絵柄の輪郭の内側に水面とラメを描き、5絵柄で同じ処理を使っています。シールの位置は紙に対する0〜1の相対座標で保存し、画面サイズが変わっても紙の中の同じ位置に表示します。

Windows版の起動、クイズから報酬を受け取る流れ、貼ったシールの移動と再起動後の復元を確認しました。

## 制作の経緯と担当

最初はUnityで4マスとボタンを手で配置し、ハムスターを1マス動かす試作から始めました。その後、「勉強したらシールをもらって集める」という遊びを中心に据え、算数クイズとシール帳を独立した画面にしました。

作者はゲームの企画、学年・難しさと報酬の仕様、画面デザインの方向性を担当しました。C#・シェーダーの実装、テスト、ビルド作業にはCodexを利用しました。シールと壁紙は画像生成ツールで作成し、生成時の指示を [ArtNotes](ArtNotes/) に記録しています。

## Unityで開く

リポジトリをクローンし、Unity HubからUnity `6000.7.1f1` で開きます。`Assets/Scenes/MainScene.unity` を開き、再生ボタンを押すと遊べます。

## 素材・参考

- ゲームのフォントは「コーポレート・ロゴ ver3 Medium」です。[配布元](https://logotype.jp/corporate-logo-font-dl.html) · [SIL Open Font License 1.1](Assets/StreamingAssets/CorporateLogo-OFL.txt)
- 学年別の計算テーマは、文部科学省の学習指導要領解説を参考にしました。[小学校学習指導要領解説・算数編](https://www.mext.go.jp/content/20211102-mxt_kyoiku02-100002607_04.pdf#page=18)
