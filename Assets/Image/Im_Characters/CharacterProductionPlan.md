# キャラクター制作計画 V3.1

**Ruby・Emerald・Topaz（表情調整版 rev03）・Sapphire（顔の修正版 rev05）の基本立ち絵 V3.1 は正式採用済み。** 4人とも、各人のAI生成カラー原画を承認した後、その原画をゲーム用ドット絵に変換する。品質と色の規則は [CharacterStyleGuide.md V3.1](CharacterStyleGuide.md) に従う。

## 1. 着手時の確認

- 対象ID、使用画面、希望工程、原画のパスと版、部分参考の適用範囲、承認済みの変換案を確認する。正式名が指定されるまで英語表記は管理IDとして扱う。
- 原画が未指定なら対象と候補を整理する。原画の新規生成は依頼がある場合に行う。承認済み原画の提供があればそれを使う。原画の選定が曖昧な場合は候補を示し、変換前に確認する。
- 制作範囲の指定がない相談では現状と次の作業を報告する。指定工程と承認範囲を守り、済んだ工程は再実行しない。人物ごとに1つのデザインを扱い、無断の別案生成・全身の描き直し・自動再生成をしない。
- 旧V3.0の白黒ラフ、固定座標、仮パレットを使った新規作画は終了。以前の試作は履歴として保持する。P0の技法分析と付録Aを再利用し、Web再調査、旧試作やプロジェクト全体の画像走査は行わない。
- ドット絵の編集は ext-sakamoro/AsepriteMCP を優先し、必要に応じて使用可能なAseprite CLI・Lua等を併用する。原画を外部サービスに再送しない。既存素材、原画、共通パレット、シーン、Prefab、C#、既存の .meta、Unity設定を変更しない。

## 2. 4人の制作台帳

全員が成人女性。宝石の色を除いても髪型・表情・体格・姿勢・衣装で識別できるようにする。制作順はユーザーが指定する。

| ID／使用画面 | 原画 | 変換案 | 完成品・制作状況 |
|---|---|---|---|
| Ruby／鍛冶 | 全身原画と顔の部分参考を採用 | B＋表情修正版を採用 | **正式採用**。96×192px、人物60×168px、29色。§6参照 |
| Emerald／エンチャント | カラー原画 rev01 を採用 | 候補A（154px）を採用 | **正式採用**。96×192px、人物77×154px、29色。§7参照 |
| Topaz／売買 | [カラー原画 rev03](Preview/V3/CH_Topaz_Shop_v3_1_DesignReference_rev03.png) 採用。大学生くらいの若々しさ、歯を見せた明るい笑顔と好奇心のある目元。真正面の全身。[rev02](Preview/V3/CH_Topaz_Shop_v3_1_DesignReference_rev02.png)・[rev01](Preview/V3/CH_Topaz_Shop_v3_1_DesignReference_rev01.png)・[初稿](Preview/V3/CH_Topaz_Shop_v3_1_DesignReference.png) | 候補A（157px）を採用。[3人の比較](Preview/V3/CH_Topaz_Shop_v3_1_size_review.png)・[原画との比較](Preview/V3/CH_Topaz_Shop_v3_1_detail_review.png) | **正式採用（表情調整版 rev03）**。96×192px、人物67×157px、29色。§8参照 |
| Sapphire／倉庫・戦闘待機 | [カラー原画 初稿](Preview/V3/CH_Sapphire_Battle_v3_1_DesignReference.png) **採用** | [サイズ再比較](Preview/V3/CH_Sapphire_Battle_v3_1_size_CD_review.png)・[4人の比較](Preview/V3/CH_Sapphire_Battle_v3_1_lineup_CD_review.png)。候補C（166px）を採用 | **正式採用（顔の修正版 rev05）**。128×192px、人物104×166px、29色。§9参照 |

[正式採用した4人の比較（3倍・原寸）](Preview/V3/CH_Characters_v3_1_lineup_approved.png)　4人の採用版をAsepriteで再読込し、透過PNGと全画素一致を確認。各段とも靴底の最下端は原寸換算でY=179。人物ごとの倍率は変えず、3倍表示には最近傍補間を使用。

### 原画選定と変換時に守る個別仕様

| ID | 外見・性格・衣装 | 視点・レイアウト・例外 |
|---|---|---|
| Ruby | 深紅のお団子と後れ毛。胸がかなり大きく豊満で力強い熱血系の鍛冶職人。赤い瞳、自信のある明るい笑み。白系の作業着、革エプロン、手袋、ルビー付きベルト、腰のポーチ、ズボンと作業靴 | 鍛冶画面左下から右斜めの作業側へ。腰に置く手と反対側の腕を保つ。承認済みの基本立ち絵に設備を描き込まない |
| Emerald | 深緑のロングヘア。すらりとした体つきで胸はやや大きい。気だるく知的な魔法研究者。半目と両目が見える眼鏡が必須。白衣風の淡いファンタジーローブに緑の縁 | 左下、魔法陣より上の側方からSelectedWeaponへ。こちらにも顔の見える右斜め向き。髪とローブを明度で分け、詠唱する手の余地を残す。背景の魔法陣は重複させない |
| Topaz | 琥珀色のボブ、健康的な標準体型。明るく社交的な商人の笑顔。片目だけのモノクルが必須。シャツ、ベスト、留め具、ベルト、ポーチ | 顔と胴は真正面でプレイヤーと目線を合わせる。全身を描き、Decision To Buy or Sell付近で下半身を隠す。店内→人物→カウンターと前景小物→UIの順。横向きの目幅を流用しない |
| Sapphire | 深い青のポニーテール。長身で脚の長いモデル体型。凛々しくクールで活発な戦闘魔法使い。短い外套または分割ローブ、動きやすい服とブーツ、青・紺・銀 | 倉庫左下で戦闘を待つ全身の斜め横向き。走行・回避・詠唱に移れる足幅。髪と外套の先端を離す。倉庫管理の衣装や未設定の武器を足さない |

### Unityへの組み込み記録

4人とも [SampleScene](../../Scenes/SampleScene.unity) に組み込み済み。各背景の子に採用版の Aseprite Sprite を Image として配置。通常位置は1920×1080の左上を原点とし、Unityが透明余白を除いた後の矩形で記録する。人物とカウンターの Raycast Target はオフ。

|人物|倍率|左上（px）|表示幅×高さ（px）|結果カード表示中|
|---|---:|---:|---:|---|
|Ruby|2倍|(200,480)|120×336|左へ104px|
|Emerald|2倍|(356,408)|154×308|左へ236px|
|Topaz rev03|3倍|(849,313)|201×471|天板の奥に配置。見える範囲はY=313～563|
|Sapphire rev05|2倍|(288,480)|208×332|倉庫で戦闘待機|

[通常4画面](../../../Previews/Characters/V3_1/Unity/Overview.png)・[結果と取引](../../../Previews/Characters/V3_1/Unity/ResultsAndShop.png)・[原寸キャプチャと検証条件](../../../Previews/Characters/V3_1/Unity/README.md)

## 3. 原画から完成品までの工程と停止条件

### 準備　カラー原画を決める

対象の設定、髪型、表情、体格、衣装、方向、足先までの見切れを確認する。原画を新たに用意するときは人物単体の全身、透過背景、背景・文字・設備なしを基本とする。顔だけなど別資料を併用する場合は範囲を明記する。**原画未承認ならここで提示して待つ。**

### 第1工程　原画像の解析

原画のコピーを使い、実画像の寸法、人物範囲、α分布、使用RGB数、輪郭の色にじみ、横・縦の格子間隔を記録する。顔・髪・衣装ごとに失いやすい特徴を挙げる。格子が不均一なら近似変換と明記する。測定条件は描画基準§2に従う。

### 第2工程　サイズと変換案の確認

縦横比を維持し、原画から各候補を直接作る。ルビーではA・Bを比較し、表情と装飾を残すためB＋を追加した。他の人物は必要な解像度を個別に選ぶ。既に確定したサイズがあれば候補の量産は不要。

原寸・最近傍の整数倍で、顔、髪型、体格、職業を示す小物、接地を見比べる。失われる特徴と推奨案を示す。表情などの修正指示があれば、選択した案の該当箇所だけ直し、変更範囲を照合する。**採用する変換案が決まるまで正式な減色と完成品保存は行わない。**

### 第3～6工程　採用版の仕上げ

| 工程 | 実施内容 | 確認点 |
|---|---|---|
| 3　グリッド確定 | 採用案の複製を開き、原画と照合。輪郭の半透明・色残り・欠けを1px単位で整理 | 等方縮尺と接地を維持。承認済みの表情やポーズを再生成しない |
| 4　カラーランプと減色 | 用途と許可HEXを定義し、同じ基調色は全パーツで最大5色。元の陰影に従い代表色へ統合 | 輪郭・反射を含める。共通色は各系統で数える。減色後も材質を区別できる |
| 5　顔・髪 | 眉、まぶた、瞳の光、口角、頬、顎、毛束と後れ毛を局所補修 | 採用した顔つきと性格が原寸で伝わる。眼鏡やモノクルは個別仕様を優先 |
| 6　人体・衣装 | 肩・胸郭・腰・骨盤・脚の連続、手の形、服の重なり、留め具、靴底を調整 | 体格、ポーズ、衣装、シルエットを維持。大幅な形の変更が必要なら戻す箇所と理由を示して確認 |

### 第7工程　保存・再読込と承認

基本立ち絵は人物単体、1フレーム。まず外見を優先し、ルビー同様に1レイヤーを基本とする。§5の形式で保存し、§4の検査を実施する。修正は不具合のある部分に限定し、修正後のファイルで再検査する。

**停止条件**　比較画像、保存先、実測値、色表、検査結果、未確認点を提示し、完成品の確認を待つ。ユーザーが完成品を正式採用したら台帳と採用記録を更新する。次の人物や別作業には自動で進まない。

## 4. 保存後検査

| 検査 | 方法・判定 |
|---|---|
| 実ファイル | 最終保存先から .aseprite を再度開く。フレーム数、レイヤー名・表示、合成結果、パレットを確認。透過PNGも開き、寸法を確認して各画素のα・可視RGBを照合 |
| 外形 | C、W×H、A、余白、靴底を記録。B・Fは判読可能なときのみ概算。採用案と同じグリッドでα差分を確認し、差があれば位置と理由を記録 |
| 透過と色 | αは0/255のみ。透明部の色残り、本体から離れた不要な孤立点、未登録色を検査。部位別の色IDと合成PNGの両方を照合。用途を分離できない場合は系統別未確認 |
| 目視 | 原寸と整数倍で全身・表情・衣装・単色シルエットを確認。原画、採用案、仕上げ版を比較し、顔の拡大も添える。プレビューの文字・背景は素材に含めない |
| 画面配置 | 背景とUIの確認時はプレビュー側で表示倍率を調整し、床、顔や手の隠れ、前後関係を確認。複数人の比較は同一ピクセル倍率・同一接地。Unityへの実装状況は素材承認と別に記録 |

MCPの応答だけで合格にしない。未検証項目はそのまま報告する。元データとPNGが不一致なら、表示レイヤー・不透明度・書き出し条件から調べる。

## 5. 保存先と命名

以下は `Assets/Image/Im_Characters/` からの相対パス。既存のV3領域を継続使用し、V3.1はファイル名で識別する。

| 用途 | パス・名前 |
|---|---|
| 編集元・原寸透過PNG | `<用途>/V3/CH_<ID>_<用途>_v3_1.aseprite` と同名の `.png` |
| 比較・色見本 | `Preview/V3/CH_<ID>_<用途>_v3_1_review.png` と `_palette.png` |
| 変換候補 | `Preview/V3/` に候補名や修正内容を付記。確認画像と正式素材を分ける |

用途名はRuby＝Blacksmith、Emerald＝Enchantment、Topaz＝Shop、Sapphire＝Battle。Sapphireの編集元と透過PNGは `Battle/V3/` に保存。既存ファイルを上書きせず、追加の修正案は別名で管理する。原画のパスを記録し、外部資料や拡大画像をResourcesに入れない。

## 6. 採用記録　Ruby V3.1

| 区分 | 採用内容と参照先 |
|---|---|
| 全身原画 | `C:/Users/kouma/Downloads/Ruby_DesignReference.png`。体格、髪、衣装、姿勢、配色の基準 |
| 顔の補助資料 | `C:/Users/kouma/Downloads/紅玉の鍛冶屋ルビー.png`。目元・頬・笑顔のみ。全身の置換には使わない |
| P0の技法資料 | `C:/Users/kouma/OneDrive/ドキュメント/ChatGPT/AsepriteMCPでドット絵制作/良秀_分割ラベル準備/Extracted/良秀_ドット絵AI加筆ベース_8パーツ分割.aseprite`。輪郭の整理、顔と髪のバランス、関節と服の接続に限定 |
| 採用した変換案 | [B＋表情修正版](Preview/V3/CH_Ruby_Blacksmith_v3_1_Bplus_face_preview.png)・[顔の比較](Preview/V3/CH_Ruby_Blacksmith_v3_1_Bplus_face_review.png) |
| 正式な基本立ち絵 | [編集元](Blacksmith/V3/CH_Ruby_Blacksmith_v3_1.aseprite)・[透過PNG](Blacksmith/V3/CH_Ruby_Blacksmith_v3_1.png)。画面左下から右斜め、靴底Y=179。1フレーム、レイヤー `Ruby` |
| 仕上げと検証 | [比較画像](Preview/V3/CH_Ruby_Blacksmith_v3_1_review.png)・[色見本](Preview/V3/CH_Ruby_Blacksmith_v3_1_palette.png)。2,545色から29色、7系統、各3～5色。6,413画素の外形を維持。実測とHEXは描画基準§4～5に記録 |

## 7. 採用記録　Emerald V3.1

| 区分 | 採用内容と参照先 |
|---|---|
| 全身原画 | [カラー原画 rev01](Preview/V3/CH_Emerald_Enchantment_v3_1_DesignReference_rev01.png)。気だるげな半目、深緑の長髪、白衣風ローブ、魔法書と手の姿勢を維持 |
| 採用した変換案 | [候補A](Preview/V3/CH_Emerald_Enchantment_v3_1_A154_preview.png)・[サイズ比較](Preview/V3/CH_Emerald_Enchantment_v3_1_size_review.png)。Rubyのお団子を除く頭頂と靴底に合わせた |
| 正式な基本立ち絵 | [編集元](Enchantment/V3/CH_Emerald_Enchantment_v3_1.aseprite)・[透過PNG](Enchantment/V3/CH_Emerald_Enchantment_v3_1.png)。人物X=10～86、Y=26～179、靴底Y=179。1フレーム、1レイヤー `Emerald` |
| 仕上げと検証 | [原画・候補A・完成品・Rubyの比較](Preview/V3/CH_Emerald_Enchantment_v3_1_review.png)・[色見本](Preview/V3/CH_Emerald_Enchantment_v3_1_palette.png)。眼鏡越しに両目が見えるように調整。3,230色から29色、7系統、各4～5色。候補Aと同じ6,555画素でα差分なし。再読込結果と透過PNGが一致 |

## 8. 採用記録　Topaz V3.1（原画 rev03・候補A・表情調整版 rev03）

**第1工程の実測**　台帳のrev03（887×1774px）を複製して解析。α=0は967,273画素、1～127は23,936画素、128～254は581,015画素、255は1,314画素。α>127でX=36～745、Y=39～1707、710×1,669px、582,329画素、91,638色。上下左右で透明側に隣接する6,747画素中6,668画素が半透明のため、背景と混ぜず原画の人物側から色を選択。

横・縦の色変化の投影から求めた局所的な反復間隔の例は、目元で約15.0／16.1px、上着で約8.7／2.5px、スカートで約6.8／2.8px。形状や縁の影響もあり、元のドット格子は特定できない。両案とも原画から縦横同率で近似変換。セル内の人物占有率が半分以上なら中心を重視した加重中央値に近い原画色を採り、目と口の細い暗線も重視した。

**第2工程の比較**　96×192px、靴底Y=179、α=0/255。頭部は跳ね毛を除く頭頂から顎までの概算。両案とも約5頭身で、減色・手作業の加筆前。

| 変換案 | 人物範囲 | 不透明画素・RGB | 比較結果 |
|---|---|---|---|
| [A](Preview/V3/CH_Topaz_Shop_v3_1_A157_preview.png) | 67×157px、X=9～75、Y=23～179 | 5,189画素・2,808色 | 推奨。頭部約31px。跳ね毛を除く頭頂と顎がRuby・Emeraldに近く、モノクルの下縁が残る |
| [B](Preview/V3/CH_Topaz_Shop_v3_1_B165_preview.png) | 70×165px、X=8～77、Y=15～179 | 5,690画素・3,043色 | 頭部約33px。歯を見せる笑顔の上縁が明瞭。目線が他の2人より高く、モノクル下側の輪郭が弱い |

**第3～6工程**　採用済みの候補Aを複製し、2,808色から28色に整理。琥珀・生成り・栗茶・金具・瞳は各5色、肌・葡萄色は各4色。金縁のモノクルとチェーン、瞳の光、歯を見せた笑顔の口角、ボブの毛束、ベストの縁、胸元の宝石、手、靴の留め具を原画と照合して調整した。[原画・候補A・3人の比較](Preview/V3/CH_Topaz_Shop_v3_1_review.png)・[HEX付き色見本](Preview/V3/CH_Topaz_Shop_v3_1_palette.png)

**第7工程・初版**　[編集元](Shop/V3/CH_Topaz_Shop_v3_1.aseprite)・[透過PNG](Shop/V3/CH_Topaz_Shop_v3_1.png)。96×192px、1フレーム、1レイヤー `Topaz`。X=9～75、Y=23～179、余白は左9・右20・上23・下12px。跳ね毛を除く頭頂から靴底まで約154px、顎まで約31pxで約5頭身。靴底Y=179。不透明5,189画素、候補Aとのα差分0px、半透明・孤立した飛び点なし。保存先から再読込した合成結果と透過PNGが全画素一致。売買画面での前景やUIとの重なりは未検証。

**表情修正版 rev01（比較用）**　[編集元](Shop/V3/CH_Topaz_Shop_v3_1_rev01.aseprite)・[透過PNG](Shop/V3/CH_Topaz_Shop_v3_1_rev01.png)・[初版との比較](Preview/V3/CH_Topaz_Shop_v3_1_rev01_review.png)。白い歯を残して唇の線を薄くし、モノクルの金縁とまぶたの間に肌色の余白を設けた。変更は顔の71画素のみ。初版と同じ28色、透過範囲も同一。再読込したAsepriteの表示とPNGが全画素一致。

**顔の調整版 rev02（比較用）**　[編集元](Shop/V3/CH_Topaz_Shop_v3_1_rev02.aseprite)・[透過PNG](Shop/V3/CH_Topaz_Shop_v3_1_rev02.png)・[rev01との比較](Preview/V3/CH_Topaz_Shop_v3_1_rev02_review.png)。瞳の間隔と眉の形を整え、鼻先に笑顔と顎の中心を合わせた。金縁と目の余白、控えめな唇を維持。rev01から顔周辺の96画素を変更。28色、透過範囲は同一。再読込したAsepriteの表示とPNGが全画素一致。

**表情調整版 rev03（正式採用）**　[編集元](Shop/V3/CH_Topaz_Shop_v3_1_rev03.aseprite)・[透過PNG](Shop/V3/CH_Topaz_Shop_v3_1_rev03.png)・[rev02との比較](Preview/V3/CH_Topaz_Shop_v3_1_rev03_review.png)。上まぶたに丸みをつけ、琥珀色の瞳とモノクルの縁を分離。頬に肌系統の5色目 `#F98B81` を加え、口角を柔らかく整えた。計29色。rev02から顔周辺の98画素を変更。透過範囲は同一。再読込したAsepriteの表示とPNGが全画素一致。

**別工程**　炉、炎、金床、鍛冶台、ハンマー、加工物は人物と分離する。設備のために人物を縮小しない。可動部の分割・隠れた部分の補完、瞬き、呼吸、鍛冶、詠唱、接客、戦闘のアニメーション、Unityへの組み込みは個別の指示を受けてから行う。

---

## 9. 採用記録　Sapphire V3.1（原画初稿・候補C・顔の修正版 rev05）

[透過PNG](Preview/V3/CH_Sapphire_Battle_v3_1_DesignReference.png) をChatGPTの画像生成機能で制作。1024×1536pxは原画の寸法。ゲーム用には候補Cの128×192pxを採用。右斜めの戦闘待機姿勢で、長い脚、深い青の高いポニーテール、銀縁の短い外套と分割した裾、胸元のサファイアを配置した。武器・魔法効果なし。髪と外套の間の抜け、指先、両足の靴底、背景透過を確認。この初稿をカラー原画として採用。

**第1工程の実測**　原画と同一の複製を使用。全1,572,864画素のうちα=0は884,079、1～127は142,939、128～254は545,846、255は0。α>127の人物はX=18～965、Y=7～1524、948×1518px、104,635色。α>0全体では128,382色。α>127のうち上下左右で判定外に接する11,303画素はすべて半透明。透明側にも髪や肌のRGBが残るため、背景との混色を避け、人物側の画素だけを使った。

α>127同士の隣接RGB最大差から25を引き、0～160に収めて軸別に集計。2.10～16.00pxの範囲で強く出た周期の例（横／縦）は目元2.92／11.86、結び髪3.20／3.09、外套2.73／2.68px。目や縁の形状にも影響され、全身共通の原寸格子は特定できない。両案とも近似変換。

**第2工程・サイズ再調整（候補C採用）**　既存3人に近づけるため、採用原画から縦横比を保って直接変換した。両案とも128×192px。ポニーテールと手の広がりに合わせて幅を確保し、靴底は既存3人と同じY=179に統一。結び髪を除く頭頂から靴底までは既存3人が約154px。

| 透過PNG | 人物実測 | 不透明画素・RGB | 結び髪を除く高さ | 見え方 |
|---|---|---|---|---|
| [C](Preview/V3/CH_Sapphire_Battle_v3_1_C166_preview.png) | 104×166px、X=12～115、Y=14～179 | 6,528画素・4,231色 | 約160px（+6px） | **採用**。腰の高さと脚の長さを維持し、全身の大きさが3人に最も近い。頭部は約25pxで、奥の目と銀の縁が細くなる |
| [D](Preview/V3/CH_Sapphire_Battle_v3_1_D172_preview.png) | 107×172px、X=10～116、Y=8～179 | 7,011画素・4,441色 | 約166px（+12px） | 長身の印象が強く、指先と宝石に少し余裕がある。頭部は約26px |

[4人を原寸・2倍で比較](Preview/V3/CH_Sapphire_Battle_v3_1_lineup_CD_review.png)・[前回Aと今回C・Dを3倍で比較](Preview/V3/CH_Sapphire_Battle_v3_1_size_CD_review.png)・[原画と顔、宝石、手の8倍比較](Preview/V3/CH_Sapphire_Battle_v3_1_detail_CD_review.png)。C・Dともα=0/255のみ、非透明部分は8近傍で一続き。保存PNGと比較画像で人物画素の一致を確認。

**第3～6工程**　候補Cの複製から4,231色を29色に整理。前髪とまぶたの境界、青い瞳の光と口角、ポニーテールの反射、外套の銀縁と宝石、手袋と指先、膝の陰影とブーツを1px単位で調整。深青・紺紫・銀・肌・瞳は各5色、裏地・革は各4色。瞳は深青と3色、銀と1色を共有。[HEX色表・単色シルエット](Preview/V3/CH_Sapphire_Battle_v3_1_palette.png)・[原画、候補C、仕上げの比較](Preview/V3/CH_Sapphire_Battle_v3_1_review.png)・[Sapphire初版と3人の比較](Preview/V3/CH_Sapphire_Battle_v3_1_lineup_final.png)。

**顔の修正版 rev05（正式採用）**　[編集元](Battle/V3/CH_Sapphire_Battle_v3_1_rev05.aseprite)・[透過PNG](Battle/V3/CH_Sapphire_Battle_v3_1_rev05.png)・[Emerald 採用版と Sapphire 修正前後の比較](Preview/V3/CH_Sapphire_Battle_v3_1_rev05_review.png)。Emerald の額の広さ、頬から顎の絞り方、横長の上まぶた、眉と口の形を参考にした。眼鏡は加えず、青い瞳と控えめな微笑みを維持。rev04との差分は顔まわりの171画素。全身の外形・接地・29色を維持。Asepriteの再読込結果と透過PNGは全画素一致。

**顔の修正版 rev04（旧版）**　[編集元](Battle/V3/CH_Sapphire_Battle_v3_1_rev04.aseprite)・[透過PNG](Battle/V3/CH_Sapphire_Battle_v3_1_rev04.png)・[Ruby・Emerald 採用版と Sapphire 修正前後の比較](Preview/V3/CH_Sapphire_Battle_v3_1_rev04_review.png)。目尻と眉の角度を和らげ、両目の光点と虹彩の青、頬の赤み、口角と顎下の影を調整。rev03との差分は顔まわりの71画素。候補Cの外形、29色、1フレームを維持。Asepriteの再読込結果と透過PNGは全画素一致。

**顔の修正版 rev03（旧版）**　[編集元](Battle/V3/CH_Sapphire_Battle_v3_1_rev03.aseprite)・[透過PNG](Battle/V3/CH_Sapphire_Battle_v3_1_rev03.png)・[Ruby・Emerald 採用版と Sapphire 修正前後の比較](Preview/V3/CH_Sapphire_Battle_v3_1_rev03_review.png)。同じ向きの2人を基に、左右の上まぶたの高さと目の間隔、眉と前髪の間の余白、頬と顎の陰影、口角を調整。rev02と異なるのは顔まわりの156画素。候補Cの外形と29色のパレットを維持。再読込したAsepriteと透過PNGは全画素一致。

**顔の修正版 rev02（旧版）**　[編集元](Battle/V3/CH_Sapphire_Battle_v3_1_rev02.aseprite)・[透過PNG](Battle/V3/CH_Sapphire_Battle_v3_1_rev02.png)・[原画・rev01・rev02の比較](Preview/V3/CH_Sapphire_Battle_v3_1_rev02_review.png)。眉と前髪を分け、左右の瞳の位置とまぶたの傾き、鼻先から口角・顎までの陰影を調整。rev01との差分は顔まわりの112画素。候補Cの外形と29色のパレットを維持。再読込したAsepriteと透過PNGは全画素一致。

**顔の修正版 rev01（旧版）**　[編集元](Battle/V3/CH_Sapphire_Battle_v3_1_rev01.aseprite)・[透過PNG](Battle/V3/CH_Sapphire_Battle_v3_1_rev01.png)・[原画・初版・修正版の比較](Preview/V3/CH_Sapphire_Battle_v3_1_rev01_review.png)。前髪と眉の間隔、上まぶたの角度、奥の瞳の明暗、口角と顎下の影を調整。初版との差分は顔まわりの85画素。全身の外形・接地・29色のパレットを維持。保存後に再読込した合成結果と透過PNGが全画素一致。

**第7工程・初版**　[編集元](Battle/V3/CH_Sapphire_Battle_v3_1.aseprite)・[透過PNG](Battle/V3/CH_Sapphire_Battle_v3_1.png)。RGB、1フレーム、1レイヤー `Sapphire`。128×192px、人物104×166px、X=12～115、Y=14～179。余白は左右12・上14・下12px。結び髪を除く頭頂から靴底まで約160px、頭部は約25px。靴底Y=179。6,528画素の外形は候補Cから変更なし。色IDとPNGを照合し、半透明・透明部分のRGB残り・孤立画素なし。保存先のAsepriteを再読込した表示と透過PNGが全画素一致。倉庫・戦闘待機画面でのUIとの重なりは未検証。

**第2工程・初回比較（記録用）**　同じ原画から縦横同率で個別に変換。セル面積の半分以上を人物が占めるとき、中心距離・α・重なり面積で重み付けしたRGB中央値に近い原画色を選択。目の青と白、口の線、外縁の暗部も重視。候補Bでは8近傍から離れた単独2画素を除外。どちらも144×224px、靴底Y=211。既存3人の靴底Y=179に対し比較時は32pxの差を相殺。共通の倍率で見比べ、頭髪本体から顎、靴底までは目視の概算とした。

| 透過PNG | 人物実測 | 不透明画素・RGB | 頭部／結び髪を除く高さ | 見え方 |
|---|---|---|---|---|
| [A](Preview/V3/CH_Sapphire_Battle_v3_1_A182_preview.png) | 114×182px、X=15～128、Y=30～211 | 7,842画素・4,824色 | 約28／176px | 初回の推奨案。既存3人の約154pxに対して約14%高い。脚の長さと口角が読みやすい。指先と銀の縁は細い |
| [B](Preview/V3/CH_Sapphire_Battle_v3_1_B198_preview.png) | 124×198px、X=10～133、Y=14～211 | 9,291画素・5,638色 | 約30／191px | 既存の頭部約31pxに近く、手指や分割裾に余裕がある。身長差は約24%で、口元が直線的に見える |

[全身3倍](Preview/V3/CH_Sapphire_Battle_v3_1_size_review.png)・[原画と顔、宝石、手の8倍比較](Preview/V3/CH_Sapphire_Battle_v3_1_detail_review.png)・[採用済み3人と両案の原寸・3倍比較](Preview/V3/CH_Sapphire_Battle_v3_1_lineup_review.png)。両案の非透明部はそれぞれ8近傍で一続き。αは0と255のみ。保存PNGと比較画像の人物画素を照合済み。奥の目が前髪に沈みやすく、ポニーテールの細い毛先、胸元の銀枠、外套の菱形模様、指の隙間は仕上げ時に原画と照合する。初回比較時点では減色前で、配色・陰影の最終調整、Aseprite完成品保存、Unityでの表示検証は未実施。

<details>
<summary>カラー原画の生成プロンプト（ChatGPT 標準画像生成・背景透過）</summary>

Use case: stylized-concept. Create a single full-color full-body original character design reference PNG for a Japanese medieval fantasy pixel-art RPG. Sapphire, the tall, cool, athletic adult woman battle mage of the same party as Ruby, Emerald and Topaz. Match the warm and charming, crisp anime pixel illustration language of the green-haired Emerald full-body reference in the conversation, but make Sapphire a distinct person. One isolated character on genuine transparent background. Portrait format, entire head, ponytail, hands and both boot soles visible with small clear margins, hero fills about 92% of canvas height. No ground or cast shadow, no text, no other characters or objects.

Visual style: premium hand-crafted 16-bit Japanese action RPG character sprite design seen enlarged. Distinct, visible square pixel steps, precise thin wine-dark and blue-black colored outlines with expressive line weight and clean clustered cel shading. Deliberate large planes, about four to five value steps per hue, muted cool shadows, small decisive highlights from upper left. Warm peach skin. Face should read as an exceptionally appealing, sharply drawn anime heroine with cool sapphire-blue eyes, dark curved upper lashes and bright tiny catchlights, slightly angled expressive brows and just a hint of a confident knowing half-smile. Lively, focused, poised and self-assured. No glasses. Adult stylized proportions, about 5.6 heads tall excluding ponytail, with the same head and eye scale as the group, distinctly long strong slim legs and high waist, elegant lean athletic silhouette, natural hands, not chibi or realistic.

Hair: rich deep sapphire blue, high ponytail tied by a silver cuff, sweeping in a long buoyant curved arc out to the left, distinct tapering locks with cobalt highlights. Asymmetrical side-swept bangs clear of the eyes.

Costume: mobile combat sorceress, tailored midnight navy fitted high-collared mage tunic, small vivid faceted blue sapphire set in a silver four-point clasp at the collar, a flared short royal-blue shoulder cape with a restrained silver geometric border, pale ice-blue lining, two elegant split tunic tails behind hips, fitted dark indigo riding trousers, narrow leather waist belt, slender silver-trimmed bracers, fingerless gloves and flexible knee-high dark boots with silver cuffs and low soles. Keep the garment construction readable at sprite scale. Separate the ponytail and short cape tips with transparent space.

Pose: grounded relaxed battle-ready idle stance seen at eye level, three-quarter side view facing screen RIGHT, both eyes still visible, focused gaze to the right. One boot forward right, other foot planted behind left, knees slightly flexed, shoulders turned, torso upright, ready to dodge. One arm bent, empty open hand poised forward at lower chest height ready to cast a spell, the other arm held lower by her side, fingers lightly curled. Visible negative spaces between limbs, clear and graceful silhouette. No weapon, staff, book, hat, magic effects, particles, armor bulk, scenery, logos, lettering, border, checkerboard, soft airbrush, gradients, blur, or 3D rendering.

</details>

## 付録A｜V3.0の外部資料調査記録（保存用）

以下は表示密度と省略方法を検討した当時の記録。旧寸法の根拠を残すために保持する。V3.1の制作寸法と採用手順は本文を優先し、通常は再解析しない。

### A1. 何を根拠にしたか

- [指定GIF：13虐殺者](https://dungeonslasher.wicurio.com/index.php?plugin=ref&page=%E7%94%BB%E5%83%8F%E7%AD%89&src=13%E8%99%90%E6%AE%BA%E8%80%85.gif) と [Wicurio「画像等」](https://dungeonslasher.wicurio.com/index.php?%E7%94%BB%E5%83%8F%E7%AD%89) のプレイヤー側7点を確認。白地の動画像。ゲーム内の原寸透過スプライトではなく、待機姿勢の外形を見る資料。
- [指定の攻略ガイド](https://elpisoul.site/dslasher/) と [キャラクター一覧](https://elpisoul.site/dslasher/dslasher-16917/) から、虐殺者・武闘家・魔導士・銃使い・狩り人を照合。確認した5点は300×358pxのJPEG。文字、背景、周囲の光、圧縮の影響があり、境界や色数を採用しない。同じ画像寸法でも格子の間隔は約4.3～5.0画像pxと違う。
- [攻略ガイドの戦闘画面](https://elpisoul.site/dslasher/dslasher-16918/) は文字が重なるため構図の確認のみ。ショップ・キャラ選択画面は戦闘画像と同一視しない。
- [96PercentのSteam掲載画面](https://store.steampowered.com/app/2712460/DUNGEON_SLASHER/) で実際のプレイ中の大きさと読みやすさを追加照合。動作中は目線・髪の方向・脚の開き、静止に近い場面は高さを見る。タイトル、立ち絵、販促イラストは不使用。

### A2. 公開GIFの格子推定

7点・計51フレームを差分処理後の各コマとして数値解析し、代表コマを目視した。画素間の強い明暗・色の変化が反復する間隔を、横と縦で独立に求めた。下表の「外形」は白地に対する画像上の前景の幅・高さをその間隔で割り、各コマで四捨五入した値の最小～最大。髪飾り、帽子、装備など、見えている突起を含む。縦横の最大値が同じコマとは限らない。

| 資料 | ファイル寸法px | コマ | 横／縦の間隔（画像px、概算） | 外形幅（推定ドット） | 外形高（推定ドット） | 判定 |
|---|---:|---:|---:|---:|---:|---|
| 11 騎士 | 210×300 | 6 | 5.051／5.036 | 33～38 | 54～56 | 重装のため別枠 |
| 12 武闘家 | 144×304 | 7 | 4.942／4.979 | 25 | 55～57 | 人型の幅と姿勢 |
| 13 虐殺者 | 190×320 | 7 | 5.055／5.000 | 32～34 | 58～60 | 指定の中心資料 |
| 14 銃使い | 240×330 | 8 | 5.000／5.032 | 43～44 | 61～62 | 帽子・両手の銃込み |
| 15 魔導士 | 170×290 | 7 | 5.061／5.037 | 約30 | 53～54 | 帽子込み。左端に接するため幅は参考値 |
| 16 放浪傭兵 | 250×294 | 8 | 5.040／5.018 | 43～46 | 53～55 | 重装・後方の布込み |
| 17 狩り人 | 194×320 | 8 | 5.026／5.000 | 28～35 | 58～60 | 髪と後方の布の影響 |

**指定GIFの検算：** 各コマの推定高さは58、58、59、60、60、59、58。足元は同じ行で、上端が約10画像px変化する。幅の変化を肩幅、髪の突起を頭部本体の高さと取り違えない。12・13・17の3例を中心に見て、ルビーはお団子込み59pxを試作値とした。全員の原寸が59pxという意味ではない。

**再現用メモ：** 合成後のRGBの隣接差について3チャンネルの絶対差の最大値をdとし、重みを min(160, max(0, d−45)) とする。各軸の境界位置ごとに全行／列と全コマの重みを合算。3～7画像pxの周期で重み付き位相の一致が最大になる間隔を探索。白地で min(R,G,B) < 140 の画素の外接範囲を取り、閾値100・180・210・230でも丸めた幅と高さの範囲が安定することを確認した。この方法で正しい色やアルファを復元できるわけではない。周期の小数は再検証用で、元原画を小数点以下まで特定できたことを意味しない。

### A3. 戦闘画面との照合と採用判断

| 公開画面 | 観察結果 | 使用範囲 |
|---|---|---|
| [フィールド・魔導士](https://shared.fastly.steamstatic.com/store_item_assets/steam/apps/2712460/fb504daf34730d7d020f536318e013eb038756a5/ss_fb504daf34730d7d020f536318e013eb038756a5.1920x1080.jpg?t=1797846640) | 帽子～靴底が約170画像px、周期約3.2 → 約53ドット相当 | 15の大きさと矛盾しない。浮いた本は除外 |
| [フィールド・狩り人](https://shared.fastly.steamstatic.com/store_item_assets/steam/apps/2712460/7ffa41858dd5d7b05d474554c0b36a8993b04e83/ss_7ffa41858dd5d7b05d474554c0b36a8993b04e83.1920x1080.jpg?t=1797846640) | 耳飾り付近～靴底が約188画像px、周期約3.2 → 約59ドット相当 | 17の大きさと矛盾しない。手持ちの弓は幅から除外 |
| [空中での攻撃](https://shared.fastly.steamstatic.com/store_item_assets/steam/apps/2712460/da9ec77c969a3060aaa2dcb77e8b4cb271ac182b/ss_da9ec77c969a3060aaa2dcb77e8b4cb271ac182b.1920x1080.jpg?t=1797846640) ／ [ボス戦の走行](https://shared.fastly.steamstatic.com/store_item_assets/steam/apps/2712460/cc374135eeddf8e95d77743ef8ffe03f2ec82b48/ss_cc374135eeddf8e95d77743ef8ffe03f2ec82b48.1920x1080.jpg?t=1797846640) | 人物付近の周期はそれぞれ約3.2、約2.44画像px。姿勢・場面によって見かけの高さが変わる | 動きの中で顔と体軸が読めるかの確認のみ。待機時の身長には使わない |

**結論：** 複数の資料で高さの傾向は照合できた。一方、指定GIFは格子内に色の揺れがあり、縦横で周期も異なるため、元の各ピクセルを一意に復元できない。**外部資料はすべて観察用。復元画像の学習利用は0件。** 原寸の線の品質はP0の良秀の確認結果を参照する。

### A4. 新しい資料が追加された場合だけ行う判定

1. 元ファイルを変更せず、拡張子ではなく実際の形式を確認。GIFは差分矩形だけを見ず、透過と前コマの消去方式を反映してから調べる。画面キャプチャの表示倍率を原寸としない。
2. 正確な原寸が分かる素材、または整数倍の同色ブロック・位相・境界・透明度が確認できる素材に限り、解析上の格子を正規化する。再拡大して対象全域の可視RGBとαが一致するかを確認。可逆でも元ゲームの原画だとは断定しない。
3. 補間、色にじみ、文字の重なり、断裁、欠損がある場合は、読める部分の参考観察に限定。最近傍縮小、色の中央値、AI補完で見た目が整っても原画扱いしない。透かしを消したり不明部分を描き起こしたりしない。
4. 公開ゲームの画像を自作素材の下絵、色替え元、ゲームデータ、学習用データセットにしない。残すのは測定値・不確かさ・一般化した描画基準だけ。
