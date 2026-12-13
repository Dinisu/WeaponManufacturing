# UI素材制作計画

調査・承認記録 ｜ [スタイルガイド](UIStyleGuide.md) ｜ [承認仕様](#承認仕様) ｜ [制作台帳](#制作台帳)

**P1・P2の新規素材各6点、P3の戦闘表示板・作業面、P4の見出し罫は Integrated。** H02再使用待ちとH03体力下地は既存表示を流用。実画面の確認結果は[P1](#p1-unity組み込み記録)・[P2](#p2-unity組み込み記録)・[P3](#p3-unity組み込み記録)・[P4](#p4-unity組み込み記録)の組み込み記録を参照。

## 調査範囲と画面構成

[ビルド設定](../../../ProjectSettings/EditorBuildSettings.asset)・[画面設定](../../../ProjectSettings/ProjectSettings.asset)・Assets配下の3シーン、11 Prefabを調査。保存YAMLの親子関係、fileID、GUIDと.meta、C#の生成・更新処理を照合した。非表示オブジェクトを含む静的調査。実行時の見切れ、文字の実描画、入力感は未検証。

|シーン|用途・ビルド|CanvasとUI|
|---|---|---|
|[SampleScene](../../Scenes/SampleScene.unity)|唯一の有効シーン。起動時の保存状態は戦闘と下部メニューが有効|Canvas 1、EventSystem＋InputSystemUIInputModule。下表の5画面を切替|
|[URP2DSceneTemplate](../../Settings/Scenes/URP2DSceneTemplate.unity)|ビルド外。2Dテンプレート|Canvasなし。制作対象なし|
|[SampleScene - Woods Tileset and Background](../../karsiori/Scenes/SampleScene%20-%20Woods%20Tileset%20and%20Background.unity)|ビルド外。森素材の見本|SpriteRendererによる景観。Canvasなし|

### 階層と画面別の対応

次の略号は台帳のパスの先頭を表す。`/` を含む実名の `Buy/Sell Selection` と `Buy/Sell Field` はそれぞれ1個のGameObject。区切りには「→」を使用。波括弧は同じ親の子、数字範囲は両端を含む。

|略号とSampleScene内のパス|機能と使用先|対象ID|
|---|---|---|
|M = Canvas → Menu Banner|Battle、Blacksmith、Enchantment、Buy And Sell、Warehouse。鍛冶ミニゲーム時は帯を隠す|B01・P02|
|B = Canvas → Battle Manager|森・足場、Player、距離表示、魔法と再使用待ち、DropTextList。ダメージは当事者のTMP|P03・H01・H02・H03|
|F = Canvas → Blacksmith Manager|素材一覧から2枠へ投入。StartForging → BlacksmithMiniGame → Finished ProductText。製造結果は名称表示|B01・S01・R01・P01・P04・G01〜04・W01|
|E = Canvas → Enchantment Manager|結晶と装備の混合一覧、装備1枠、素材3枠、Start Enchanting、ResultText|B01・S01・R01・P01・W01|
|T = Canvas → BuyAndSell Manager|Buy/Sell Selectionで売買を選び、Buy/Sell Fieldで商品・所持品と取引候補を左右に表示。所持金・合計・購入／売却|B01・R01・P01・P05・W01|
|K = Canvas → Warehouse Manager|通常素材・結晶・装備を同一一覧に生成。装備先4枠|S01・R01・P01・P04・W01|
|Canvas → Menu Manager|[MenuManager](../../Menu/Menu%20Manager.cs) が5画面を有効化／非表示化。[DetailsPanelManager](../../Menu/Details%20Panel%20Manager.cs) がCanvas直下へ詳細を生成し、ホバー元の反対側に寄せる|W01・D01|

独立した設定、汎用ダイアログ、専用インベントリシーン、経験値バー、製造・強化の進捗バー、独立タブ、ページ送り、チェックボックス、専用選択カーソル、完成品スロットは確認できない。装備・所持品は倉庫等で扱う。金床やカテゴリ絵、追加の仕切り・タイトル飾り・専用選択枠は受け皿が確定するまで保留。

### Prefabの参照経路

全て [Assets/Prefab](../../Prefab/) 直下（末尾 .prefab）。別のシーンとのUI共有、Prefab内の入れ子およびVariantの元Prefab参照は確認されなかった。シーン上の直接インスタンスはPlayerとGameManager。

|Prefab|保存状態のコンポーネントと実行時の役割|
|---|---|
|[DataUI](../../Prefab/DataUI.prefab)|Image 3、Button 1、TMP 1。MenuManager.data_UIからF・E・Kに生成。BlacksmithManager、EnchantmentManager、WarehouseManagerで選択元等を複製|
|[BuyAndSellDataUI](../../Prefab/BuyAndSellDataUI.prefab)|Image 3、Button 1、TMP 3。MenuManager.buyAndSellDataUIを[BuyAndSellManager](../../Menu/BuyAndSell/BuyAndSellManager.cs) が左右の一覧に生成。Name、Price、Numberを更新|
|[ItemDetailsPanel](../../Prefab/ItemDetailsPanel.prefab)・[WeaponDetailsPanel](../../Prefab/WeaponDetailsPanel.prefab)|各Image 2、TMPは5／18。ItemUIのEnterで種類に応じて初回生成、再利用。Exit、非表示、切替で閉じる|
|[DropText](../../Prefab/DropText.prefab)|TMP 1。BattleManagerがB → DropTextListへ生成。単独の画像なし|
|[Player](../../Prefab/Player.prefab)|Image 7、TMP 1。Bの子。HP親子・DamageText・本体と透明な生成位置4個。生成位置を空欄アイコンと数えない|
|[Enemy](../../Prefab/Enemy.prefab)|Image 1、TMP 1。敵データのCharacter経由で生成、DamagePopupを使用。敵本体は別カテゴリ|
|[Weapon](../../Prefab/Weapon.prefab)・[Magic](../../Prefab/Magic.prefab)|各Image 1。[BattleManager](../../Menu/Battle/Battle%20Manager.cs) が生成する戦闘表示。操作部品と分ける|
|GameManager|データストア等。UI部品なし|

残る [Rectangular Palette.prefab](../../karsiori/TileMap/Tiles/Rectangular%20Palette.prefab) はタイル用でUI対象外。

## 表示とレイアウトの実測

|範囲|RectTransform|Image（Simple／Sliced／Tiled／Filled）|Button|TMP|GridLayoutGroup|ScrollRect・RectMask2D・ContentSizeFitter|
|---|---:|---|---:|---:|---:|---|
|SampleSceneの直列化分|163（Player参照のstripped 6件を含む）|124（113／10／0／1）|11|18|6|各5|
|Prefabの定義合計|51|20（17／2／0／1）|2|30|0|各0|

- 数は定義単位。実行時の生成数とは異なる。RawImage、Slider、Toggle、Scrollbar、通常のMask、Horizontal／Vertical Layout Groupは0。TMPは全48件が `Assets/Font/DotGothic16-Regular SDF.asset`。ボタンのラベルは全伸縮（Min 0,0、Max 1,1、Δ 0,0）、Pivot中央。対象の窓・操作・枠・ゲージは原則Anchor両端とPivotが(0.5,0.5)、Scale 1。下表の寸法はUI単位。
- CanvasはScreen Space Overlay、Pixel Perfectオフ、CanvasScalerはConstant Pixel Size・Scale Factor 1・Reference PPU 100。保存された800×600はこのモードの拡縮基準にならない。既定1920×1080、Web既定960×600。Mは中心Y −445、高さ200。960×600・等倍では帯が下端外に出る計算で、詳細窓も縦に収まらない。1920×1080でもM下端は中心から−545。実配信時のCanvas寸法を別途確認。9-Sliceだけで画面配置は直らない。
- Bは1920×1080、Y +195。F・E・T・Kの親は100×100で、子が外側まで広がる。親寸法を画面背景の原寸にしない。Mの5ボタンは左から中心X −730、−370、−10、350、710。
- 全Button 13件は同じオブジェクトのImageを対象にColor Tint、倍率1、0.1秒。Normalは白、HighlightedとSelectedはRGB各245/255、Pressedは200/255、Disabledは200/255・α128/255。Selectedは現在の画面を恒久表示する仕組みではない。シーンの操作はOnClick、一覧は[ItemUI.Initialize](../../Menu/ItemUI.cs)でリスナーを設定。
- ImageのPreserve Aspectは保存時に詳細のItemIcon・WeaponIconだけオン。Dataは初期オフからItemUIでSimple・オンに変更しDataIconを表示。詳細も[SetImage](../../Menu/Details%20Panel%20Manager.cs)が縦横比を保持。戦闘の敵・武器もImage経路で保持する。

### 一覧の実パス

V1〜V5の左側がViewport、最後の子がContent。Viewportは全て635×813.79。縦ScrollRect、RectMask2D（Padding 0）、両Scrollbar未設定。Contentは横Stretch・上固定、Anchor (0,1)〜(1,1)、Pivot (0.5,1)、幅差0。高さはContentSizeFitterのPreferred Size。保存ΔYはV3のみ6、他0。ContentのImageとUIAlignmentは無効。外装は固定側に置く。

|ID|パス|GridLayoutGroupと生成先|
|---|---|---|
|V1|F → Material Field Viewport → Material Field|DataUI・素材|
|V2|E → Possessions Field Viewport 2 → Possessions Field|DataUI・結晶と装備|
|V3|K → Possessions Field Viewport → Possessions Field|DataUI・所持品と装備|
|V4|T → Buy/Sell Field → PossessionsORMerchandise Field Viewport → PossessionsORMerchandise Field|BuyAndSellDataUI・商品／所持品|
|V5|T → Buy/Sell Field → Something to buy or sell Field Viewport → Something to buy or sell Field|BuyAndSellDataUI・取引候補|

V1〜3は固定6列・セル105.5×105.5、余白は左1／右0／上1／下5。V4〜5は固定1列・625×105.5、左5／右0／上5／下5。間隔は全て0。残るGridはB → DropTextListの1列500×65。Prefab原寸とレイアウト後の寸法を分けて確認する。

## 現行画像の台帳

全144 Imageの内訳は、森と地形81、組込16、専用HP 1、Spriteなし46（シーン31＋Prefab15）。背景美術のImageも含む。組込はGUID `0000000000000000f000000000000000`。ファイル名・原寸がプロジェクトにないものはfileIDで記録。

|参照記号・ファイル／形式／原寸|シーン・Prefab・用途|画風と判断|
|---|---|---|
|HP [残り体力ゲージ.aseprite](残り体力ゲージ.aseprite) 64×64、GUID 7cf9c1ec1de4bb64cb1e7bae9de52b39、fileID 4081437312341477068|SampleScene → Player → HealthGauge → Remaining HealthGauge|実画素4096個が不透明 #99E550。1層・1フレーム。平塗りのFillとしてそのまま利用可。共通23色外の既存色。枠を描き込まない|
|U5 組込10905、原寸不明|SampleSceneの横長10、DataUI・BuyAndSellDataUIの根、詳細2種|標準の操作面・色付き窓。仮素材から置換。DataUIの根はα0のため割当だけでは見えない|
|U13 組込10913（Knob）、Sprite Rect 40×40 px|B → Magic Banner → Magic ButtonとそのRecast Time Gauge|円形の操作／充填。ボタン本体はH01の試作、再使用待ちは既存画像を流用|
|Ø Spriteなし|下表の各Image、透明な管理親、Content、生成位置、動的アイコン等|平面の仮色は必要箇所だけ置換。動的表示・非表示・透明の受け皿は維持|
|[森背景](../../karsiori/TileMap/Backgrounds/) の BACKGROUND.png、BUSH - BACKGROUND.png、VINES - Second.png、WOODS - First.png、WOODS - Second.png、WOODS - Third.png、WOODS - Fourth.png、各512×288|B → Background／Background (1)／Background (2) → 各同名の子。各3回、1920×1080。森見本でも使用。Prefabなし|暗い森を奥行き別に重ねるピクセル背景。継続利用。UI枠の制作外|
|[Tilesheet - WOODS.png](../../karsiori/TileMap/Tiles/Tilesheet%20-%20WOODS.png) 512×288、_66は32×32、fileID −1703733471|B → 末尾空白付きのGrid、Grid (1)、Grid (2) → 各Grid〜Grid (19)。60個の100×100 Image|反復する足場。継続利用。アイテムスロットから除外|
|[MUSHROOM 2-1.png](../../karsiori/TileMap/Decorations/MUSHROOM%202-1.png) 8×9|敵4種のCharacter → Enemyの本体。森林サンプルにも登場|キノコの仮表示。差し替え候補はキャラクター工程で扱う|

**参照の例外**　アイテム56件のDataIcon GUIDはIm_Itemの編集元に一致。旧ガイドの調査時件数とは時点が異なる。装備中・所持側にも参照される [Iron Sword.asset](../../Databases/Dbs_Equipment/Db_Equipment/D_Equipment/Iron%20Sword.asset) のDataIcon GUID `4870c32780da41e42898cc9abd18fb92` はAssetsの.metaに一致せず、現行の鉄の剣は `ff7a83b3f05541a449c60d6fc92a13c0`。表示欠落の可能性がある。鍛造品はBlacksmithGameManagerが `Resources.LoadAll<Sprite>("Im_Equipment/{rarity}")` から選ぶ別経路。Test item.assetも旧GUIDのままで、DB内の利用先未確認。参照修正・画像の上書きは行わない。既存のUI専用ファイルで直接の描き直しが必須のものは発見されなかった。

## 制作台帳

素材管理IDまたは素材名（「／」以降）で該当行を引く。共通画風、承認原画と制作手順は[スタイルガイド](UIStyleGuide.md#22-制作手順)を参照する。

17件は採用判断を含む候補数。P1は組み込み済み6件。P2は組み込み済み6件と既存流用1件。P3は組み込み済み2件と既存流用1件。P4は組み込み済み1件。H02・H03は既存表示を流用するため新規制作の対象外。

対象シーンは全行SampleScene。パスは上記略号またはPrefab内の実名。保存先はすべて `Assets/Image/Im_UI/` 直下、新規原画は表の素材名に `_試作.aseprite` を付ける。承認済み原画は下の検証結果に記載のリンクを使用する。単位は推奨原画px。Slicedだけ9-Sliceあり。Borderは左・下・右・上の順。現行TypeはU5のボタンがSliced、詳細はSimple。ØはSimple。例外は表内に記す。P1 共通基盤 → P2 主要機能 → P3 個別画面 → P4 補助装飾。

|ID・カテゴリ／素材名|対象パス・Prefabと用途|現行・状態|推奨原画／Image Type・Border|状態差分・共用範囲|優先度／進捗|
|---|---|---|---|---|---|
|W01 窓／詳細窓|Canvas → ItemDetailsPanel・WeaponDetailsPanel 各根Image。ホバー情報の地|詳細窓のAseprite Sprite、白Tint|64×64 Sliced 10/10/10/10|通常のみ、F/E/T/K共通|P1 Integrated|
|B01 操作／基本ボタン|M → {Battle,Blacksmith,Enchantment,Buy And Sell,Warehouse}、F → StartForging、E → Start Enchanting、T → Buy/Sell Selection → {BuySelectionButton,SellSelectionButton}、T → Buy/Sell Field → Decision To Buy or Sell。Button＋Image|基本ボタン修正版 `_02` のAseprite Sprite|96×32 Sliced 12/9/12/8|1枚×Color Tint 5状態、10か所共通|P1 Integrated|
|S01 スロット／受け皿|F → SelectMaterial1〜2、E → SelectedWeapon・SelectMaterial1〜3、K → Equipped1〜4。親Image|受け皿のAseprite Sprite、白Tint|100×100 Simple|空／投入は子の有無、装備と素材共通|P1 Integrated|
|R01 枠／品質枠|DataUI → Rarity、BuyAndSellDataUI → Rarity。ImageをItemUIで着色|透明余白を保持するPNG Sprite|100×100 Simple|白いマスク1枚×5色、V1〜5と選択先|P1 Integrated|
|P01 パネル／一覧面|V1〜5のViewport自身のImage。スクロールしない地|一覧面のAseprite Sprite、白Tint|32×32 Sliced 1/1/1/1|通常共通。左1のため太い額縁不可|P1 Integrated|
|P02 パネル／下部メニュー帯|M自身のImage、1920×200|下部メニュー帯のAseprite Sprite、白Tint|64×32 Sliced 8/6/8/6|5画面共通。操作面と明度を分ける|P1 Integrated|
|P05 リスト／取引行|BuyAndSellDataUI根のButton＋Image。名称と価格の下地|取引行のAseprite Sprite|64×32 Sliced 4/4/4/4|Color Tint、V4・V5共通。左端100はRarityが重なる|P2 Integrated|
|G01 判定／鍛造軌道|F → BlacksmithMiniGame → GaugeのImage、500×50|鍛造軌道のAseprite Sprite、白Tint|64×50 Sliced 4/2/4/2|静止。G02〜04より背面、鍛冶用|P2 Integrated|
|G02 判定／成功帯|G01 → SuccessArea Image|成功帯のAseprite Sprite、白Tint|32×50 Sliced 2/2/2/2|可変幅、判定全域を表示、鍛冶用|P2 Integrated|
|G03 判定／大成功帯|G01 → GreatArea Image|大成功帯のAseprite Sprite、白Tint|24×50 Sliced 2/2/2/2|可変幅、上下の固定縁に二重線、鍛冶用|P2 Integrated|
|G04 判定／鍛造指針|G01 → Pointer Image|鍛造指針のAseprite Sprite、白Tint|10×50 Simple|移動のみ、中心線固定、鍛冶用|P2 Integrated|
|H01 操作／魔法ボタン|B → Magic Banner → Magic ButtonのButton＋Image|魔法ボタンのAseprite Sprite|125×125 Simple|Color Tint、発動可能／不可、戦闘用|P2 Integrated|
|H02 ゲージ／再使用待ち|H01 → Recast Time Gauge Image|U13 Knobを流用。Play Mode確認済み|表示Rect 125×125、現行のFilled Radial360|上起点・時計回り。H01と同じ中心で残量を表示|P2 ReuseExisting|
|H03 ゲージ／体力下地|Player → HealthGauge Image、150×25|既存の赤いImageを流用。子はHP Filled|表示Rect 150×25、現行のSimple|残量背面。満タン時に隠れる。追加枠は保留|P3 ReuseExisting|
|P03 パネル／戦闘表示板|B → progress、Magic BannerのImage。距離と魔法欄|戦闘表示板のAseprite Sprite。距離は白Tint、魔法欄は既存の灰色Tint|48×32 Sliced 6/4/6/4|409.6885×70、500×125で共用。円の上下は余白0|P3 Integrated|
|P04 パネル／作業面|F → Blacksmith Background、K → Warehouse BackgroundのImage|作業面のAseprite Sprite、白Tint。背景のみY 0に調整|64×64 Sliced 8/8/8/8|1920×1080の2面で共用。暗い本文用の明るい地|P3 Integrated|
|D01 補助／見出し罫|ItemDetailsPanel → DescriptionLabel → Heading Divider、WeaponDetailsPanel → StatusHeader → Heading Divider|見出し罫のAseprite Spriteを既存TMPの子に配置|32×2、Simple、横のみ伸縮、状態差分なし|素材・装備詳細で共用。Raycast Targetオフ|P4 Integrated|

NotStarted 未制作 → Draft 試作済み → Review 確認・修正中 → Approved ユーザー承認済み → Ready 保存・表示検証済み → Integrated Unity組み込み済み。ReuseExistingは既存素材の流用が決まり、新規制作の対象外になった項目。既存画像の組み込み実績とは別に扱う。

## 承認仕様

承認済み4点の制作・表示仕様。原画の実測と参考素材は[ガイド第24節](UIStyleGuide.md#24-承認済み参考素材)を参照する。座標は左上(0,0)、領域は両端を含む。中央の文字・個数・アイコンは別表示。色名と実装上の条件は[ガイド](UIStyleGuide.md)参照。

|ID|意匠・使用色|枠と内容領域|表示時の確認|
|---|---|---|---|
|W01|暗い鋼板、面取りした鋼の角、小さな真鍮鋲。Deep Shadow・Dark Gray・Gray・Light Gray・Gold|外周4、角は10四方に収める。伸縮中心44×44。本文の目安は四辺12以上。既存の上部アイコンは例外|520×700／520×760。武器名の上余白14、WeaponIconの上余白5。上辺中央は4以内とし、左上のアイコンにも鋲を重ねない|
|B01|象牙色の面と面取りした鋼の縁。四隅に真鍮鋲|辺中央の縁は左・右・上6 px、下7 px。伸縮中心 x12〜83、y8〜22。表示幅−24、高さ−17をラベルの安全域の目安にする|320×135、254.3×80、335×80、236.2×88、210×64。現行5状態の外形と文字位置を固定|
|S01|くぼんだ鋼の受け皿。Gray・Dark Gray・Deep Shadow・Light Gray。中央は平坦|外周4、内側92×92。x5〜94、y5〜94の90×90に絵。装飾は外周内|F/E/Kの100角。既存灰色乗算で暗くなりすぎないか比較。DataUIの透明な根は維持して親を使う|
|R01|品質色を縁だけに出す切り角。白の着色マスク、透明中心|帯幅2（外端から2 px空け、座標2・3および96・97）。中央の直線断面は透明92 px。90角の表示Rectは隅が帯にかかるため、絵と重なる場合は88角を候補にする|S01の上に載せても外端2 pxは残す。V1〜5では背面色も比較。Number右下の濃淡を確認|

### 既存設定に重ねる際の注意

W01は現行の暗い乗算色を含む案と、原画色をそのまま見せる案を比較する。B01の文字は各ボタン直下の Text (TMP)。R01は着色前の白が欠けると品質色が変わるため、共通色外の純白をマスク用途に限る。現行Importerは外周を切り詰めているため、100角を保持する表示条件は[ガイド第18節](UIStyleGuide.md#18-画像サイズと余白)参照。

### プレビューと判定手順

- [x] AsepriteMCPでキャンバス作成、レイヤー別描画、保存、PNG書き出し。描画結果は出力先を指定して別ファイルに保存した。
- [x] [詳細窓と操作](Preview/詳細窓と操作_Preview.png)で実素材、説明・能力値、表示確認用の効果欄を確認した。承認版のボタンは[基本ボタン修正比較](Preview/基本ボタン_修正比較_Preview.png)で既存5状態を比較した。
- [x] [装備と素材枠](Preview/装備と素材枠_Preview.png)で素材と装備のアイコン、現行の5段階の色、空枠、一覧6列、売買行、所持数と選択先の寸法を確認した。
- [x] [伸縮比較](Preview/伸縮比較_Preview.png)で原寸・2倍、正方形、横長、縦長と実配置に近い寸法を比較した。
- [x] 1920×1080と960×600の表示領域を保存されたRectから試算した。Asepriteで全原画を再度開き、書き出したPNGと全画素一致を確認した。
- [x] ユーザー承認。B01は修正版を参照する。
- [x] P1のSprite矩形と9-SliceのBorderを再インポート後に確認。実際の表示と操作の結果は[組み込み記録](#p1-unity組み込み記録)を参照。

### 試作ファイルの検証結果

|ID|編集元・透過PNG|実寸・レイヤー数・使用色|
|---|---|---|
|W01|[Aseprite](詳細窓_試作.aseprite) / [PNG](詳細窓_試作.png)|64×64、5層、6色|
|B01|[Aseprite](基本ボタン_試作_02.aseprite) / [PNG](基本ボタン_試作_02.png)|96×32、5層、8色|
|S01|[Aseprite](受け皿_試作.aseprite) / [PNG](受け皿_試作.png)|100×100、4層、4色|
|R01|[Aseprite](品質枠_試作.aseprite) / [PNG](品質枠_試作.png)|100×100、1層、純白1色|

全点1フレーム、αは0／255。原画の色は共通23色の範囲内で、R01のみ既定色を乗算するマスク用の純白。W01・B01は角と装飾がBorderで保護する範囲に収まり、伸縮方向に沿う帯の境に色や透過の段差がないことを確認した。プレビュー上のボタン状態と品質色は現行値を使った合成。文字は既存TTFで再現し、UnityのTMP描画とは表示が異なり得る。

### B01 承認済みの基本ボタン

[Aseprite](基本ボタン_試作_02.aseprite)・[透過PNG](基本ボタン_試作_02.png)・[旧案と現行5状態の比較](Preview/基本ボタン_修正比較_Preview.png)。実画面での5状態は[組み込み記録](#p1-unity組み込み記録)を参照。

茶革の縦帯を面取りした鋼の縁と真鍮の小鋲に変更。左上の明線と下辺の厚みで段差を出し、中央は既存の濃灰文字用に明るく保った。原寸96×32、5層、1フレーム、共通8色。Aseprite再読込後のPNGは全画素一致し、透過は切り角の40 px。推奨Borderは左12・下9・右12・上8 px、伸縮中心は72×15 px。実際の5サイズを想定した合成で鋲と切り角の形状を確認した。旧案は比較用。

## P1 共通パネルの承認記録

|ID|原画・出力・プレビュー|実測と表示条件|
|---|---|---|
|P01|[Aseprite](一覧面_試作.aseprite)・[透過PNG](一覧面_試作.png)・[表示比較](Preview/一覧面_表示比較_Preview.png)|32×32 px、3層、共通3色、透明4 px。四辺1 pxの縁と30×30 pxの単色面。635×813.79の固定Viewportへ伸縮。鍛冶・エンチャント・倉庫・売買のV1〜5で通常画像を共用|
|P02|[Aseprite](下部メニュー帯_試作.aseprite)・[透過PNG](下部メニュー帯_試作.png)・[表示比較](Preview/下部メニュー帯_表示比較_Preview.png)|64×32 px、5層、共通6色、透明24 px。青灰の鋼を使い、真鍮鋲は上の2隅。48×20 pxの暗い中央面。1920×200のMenu Bannerへ伸縮し、5画面で通常画像を共用|

両原画は1フレーム。Asepriteで再読込して書き出しPNGと全画素一致、共通パレット内の色、α0／255、9-Sliceの伸縮する各帯が方向ごとに均一であることを確認。状態差分は子のボタン・アイテムUIが担当する。両パネルはユーザー承認後にUnityへ組み込んだ。

- P01の合成は、通常の6列、スクロール途中のクリップ、売買行を再現。現行の灰色Tint（RGB 180/255）より白Tintの地でRareの青が見やすい。黒い数量がアイコンに重なる場合の視認性は別途確認する。売買行の背景・数量・価格・枠色は表示例。
- P02の合成は、承認版の基本ボタン5個を現行寸法・間隔の1/2で森背景に配置。現行の灰色Tint（RGB約190/255）と白Tintの両方で、帯とボタンの明度差を確認した。実際のCanvas位置とWebでの見切れは下記を参照。

## P1 Unity組み込み記録

Unity 6000.2.7f2のPlay Modeで検証。SampleSceneとPrefabのImage計30か所に割り当てた。[Gameビューの表示比較](Preview/P1_Unity表示確認_Preview.png)。

|ID|割り当て|1920×1080の実表示|
|---|---:|---|
|W01|詳細Prefab 2か所|素材・装備のホバー生成、素材のポインター退出で閉じる動作を確認。520×700と520×760で9区画の描画メッシュを確認|
|B01|ボタン 10か所|メニュー5個と鍛冶・エンチャント・売買の5個で9区画を確認。鍛冶ボタンの5状態で、外形・位置が一定。倉庫へはRaycastとクリックイベントで移動を確認|
|S01|親スロット 10か所|倉庫の100角の空スロットで鋼の縁を確認|
|R01|一覧Prefab 2か所|倉庫と売買の生成行で100×100のSprite Rectと中心を確認。倉庫で白・緑・青・紫・橙の枠を確認|
|P01|Viewport 5か所|鍛冶・エンチャント・倉庫・売買の5か所で9区画と1 pxの角を確認。倉庫で一覧の下端がViewportでクリップされることを確認|
|P02|メニュー帯 1か所|1920×200でも9区画を維持。下端の5 pxの見切れを解消するため、帯のYを−445から−440へ調整|

W01・B01・S01・P01・P02はAseprite ImporterのSpriteを使用。再インポート後のSprite Rect、中心Pivot、Border、PPU 100、Point、ミップマップなし、RGBA32を確認した。R01は透過PNGをSingle／Full Rectで取り込み、透明余白込みの100×100を確保した。B01のTransitionは既存のColor Tintを使用。実行時のRGBAは通常255/255/255/255、ホバーと選択245/245/245/255、押下200/200/200/255、使用不可200/200/200/128。ホバーと選択は同色。

- **Web想定960×600**。UnityのGameビューで既存の固定レイアウトによる見切れを再現した。下部メニュー帯と全メニューボタンが画面外。売買の両一覧は左右と上で切れる。詳細窓は現行の高さ700／760 UI単位と倍率1では画面内に収まらない。CanvasScalerの変更は画面全体に影響するため、Web向けのレイアウト調整は別途扱う。
- **既存の表示課題**。鉄の剣のDataIcon参照欠落を実画面で確認した。装備の詳細テキストと枠は表示される。倉庫の一部では数量が暗いアイコンに重なる。今回の変更範囲はP1の素材割り当てと下部帯の位置。

## P2 取引行と鍛冶ゲージの試作記録

|ID|原画・出力|実測と表示条件|
|---|---|---|
|P05|[Aseprite](取引行_試作.aseprite)・[透過PNG](取引行_試作.png)|64×32 px、4層、共通5色。承認済みボタンと同系の象牙色に薄い鋼の縁。625×100のPrefab原寸と625×105.5の一覧セルへ伸縮|
|G01|[Aseprite](鍛造軌道_試作.aseprite)・[透過PNG](鍛造軌道_試作.png)|64×50 px、3層、共通4色。暗い鋼の軌道に内側の反射。500×50の背面へ伸縮|
|G02|[Aseprite](成功帯_試作.aseprite)・[透過PNG](成功帯_試作.png)|32×50 px、3層、共通3色。金色の面と黄の反射。幅150〜250の成功判定範囲に伸縮|
|G03|[Aseprite](大成功帯_試作.aseprite)・[透過PNG](大成功帯_試作.png)|24×50 px、3層、共通3色。赤の面と上下2 pxの二重線。幅40〜80の大成功判定範囲に伸縮|
|G04|[Aseprite](鍛造指針_試作.aseprite)・[透過PNG](鍛造指針_試作.png)|10×50 px、2層、共通3色。白系の中央2 pxの両側に桃色と暗い輪郭。Simple、判定に使うX座標を原画の中央に合わせる|

- [取引行の比較](Preview/取引行_表示比較_Preview.png)では、承認済みの一覧面と品質枠に実アイコンを重ね、名称・所持数・価格の領域を確認した。通常画像1枚に既存のColor Tint全5状態を適用。ホバーと選択は現行設定で同色。Commonの白枠は象牙色の地と明度が近いため、Unity上での見え方を確認する。
- [鍛冶判定ゲージの比較](Preview/鍛冶判定ゲージ_表示比較_Preview.png)では、白TintとSceneに保存されているTintを並べ、判定帯の最小・最大幅と中央・左右の移動端を確認した。G01 → G02 → G03 → G04の順。G02・G03は全面不透明で左右端に透明余白0。指針の中央2 pxは上下に途切れない。現行スクリプトでは指針の中心が軌道端まで移動するため、端で幅の半分に相当する5 UI単位が外側に出る。
- 5点は1フレーム。Asepriteで再読込し、透過PNGとの全画素一致、共通パレット内の色、α0／255を確認した。Slicedの4点は指定Border内に角が収まり、横・縦それぞれの伸縮帯を画素で照合した。表示比較は合成。ImporterのBorderと実際の操作は組み込み前に確認する。
- 取引行と鍛冶ゲージ4部品はユーザー承認済み（Approved）。

## P2 魔法ボタンの試作記録

[編集元](魔法ボタン_試作.aseprite)・[透過PNG](魔法ボタン_試作.png)・[現行ボタンと5状態・再使用待ちの比較](Preview/魔法ボタン_表示比較_Preview.png)。

H01はユーザー承認済み（Approved）。H02は既存Spriteを流用する方針で確定。

- **H01**。125×125 px、1フレーム、5層、共通8色（`#20212B #353746 #626477 #A0A1AA #E4DFD2 #FFF5E6 #D6AC59 #694A3D`）。承認版B01の鋼の陰影、象牙色の中央面、小さな真鍮鋲を円形に展開。原画の外接は125×125、透明3,564 px、α0／255。Asepriteで再読込し、PNGとの全画素一致を確認。
- **表示**。125角の中央揃えでSimple、現行のColor Tintを使用。濃灰の16 px・2行のTMP用に中央を無地にする。現行の通常／ホバー／押下／選択／使用不可を合成で比較した。ホバーと選択は現行値が同じ。
- **H02**。Sceneにある fileID 10913 は組み込みの Knob。インストール済みUnity 6000.2.7f2のリソースではSprite Rectが40×40。既存の画像を125×125へ線形補間したプレビュー上で、αが0より大きい11,026 pxにボタン外へのはみ出しは0。中央を覆っても外周の鋼の縁が見え、2行のラベルが読める。既存画像の半透明の縁もプレビューに反映した。H02の新規画像は不要と判断し、既存の上起点・時計回りのRadial360を流用する。
- 残量100／75／50／25／0%は合成見本。実際の発動と再使用の切り替えは[組み込み記録](#p2-unity組み込み記録)を参照。

## P2 Unity組み込み記録

Unity 6000.2.7f2のPlay Mode（1920×1080）で確認。[Gameビューの表示比較](Preview/P2_Unity表示確認_Preview.png)。P05は `BuyAndSellDataUI` の根Image、G01〜04とH01は `SampleScene` のImageに割り当てた。6点はAseprite Importerで中心Pivot、PPU 100、Point、ミップマップなし、RGBA32。再インポート後に原寸とBorderを確認した。

- **取引行（P05）**。購入一覧の行をクリックして候補欄への追加を確認。売却一覧では名称・価格・所持数を確認した。625×105.5のセルで9区画と四辺4 pxのBorderを維持し、品質枠とアイコンは従来どおり重なる。Commonの白枠は象牙色の面に近く、他の品質色より控えめに見える。
- **鍛冶ゲージ（G01〜04）**。実行時の指針移動と判定帯生成を確認。成功帯150／250 px・大成功帯40／80 pxで9-SliceのBorderを検証した。指針を移動端と各判定帯に置き、失敗・成功・大成功が見えている範囲に対応することを確認。既存の判定は指針の中心を使うため、両端では10 pxの指針が軌道の外に5 px出る。
- **魔法ボタン（H01・H02）**。125×125のボタンをクリックしてファイアーボールを発動。既存のKnob（fileID 10913）を使う上起点・時計回りの円形ゲージが減少し、約5秒後に消えて通常表示と操作が復帰した。発動直後・残量約55%・約19%で文字が最前面に見えることを確認。再使用待ち中は既存の使用不可Tintで鋼の縁のコントラストが下がる。

## P3 戦闘表示板と作業面の試作記録

P03・P04はユーザー承認後にUnityへ組み込んだ。H03は既存表示を流用。

|ID|原画・出力・プレビュー|実測と表示条件|
|---|---|---|
|P03|[Aseprite](戦闘表示板_試作.aseprite)・[透過PNG](戦闘表示板_試作.png)・[表示比較](Preview/戦闘表示板_表示比較_Preview.png)|48×32 px、4層、共通5色、透明12 px。青灰色の無地と鋼の縁。距離表示409.6885×70と魔法欄500×125で共用|
|P04|[Aseprite](作業面_試作.aseprite)・[透過PNG](作業面_試作.png)・[表示比較](Preview/作業面_表示比較_Preview.png)|64×64 px、5層、共通8色、透明40 px。象牙色の無地、鋼の縁、固定角の真鍮鋲。鍛冶と倉庫の1920×1080背景で共用|

- 両原画は1フレーム。Asepriteで再読込し、透過PNGとの全画素一致、共通パレットの使用、α0／255、指定Borderで伸縮する帯の均一性を確認した。
- **P03**。距離表示は白Tintの上に現行の黒い文字、魔法欄は現行の灰色Tintと承認済み魔法ボタンを重ねた。125角のボタンは魔法欄の上下に接する。実際の描画順と境界は組み込み時に確認する。
- **P04**。鍛冶と倉庫に承認済みの一覧面、メニュー帯、スロットを配置した。黒い本文は読みやすい。鍛冶ミニゲームの黄・白の結果文字は明るい地に近いため、組み込み時に縁取りか暗い背面を検討する。既存のY +195では作業面の上端は画面外になる。
- **H03**。既存の赤い下地と右起点の緑の残量画像を合成し、残量0／25／50／75／100%で表示を確認した。満タン時は下地全体が覆われる。現行構成を流用し、枠の追加は保留。
- この節の表示比較は試作時の合成。保存後の実画面は下記を参照。

## P3 Unity組み込み記録

Unity 6000.2.7f2のPlay Mode（1920×1080）で確認。[Gameビューの表示比較](Preview/P3_Unity表示確認_Preview.png)。2種類のAseprite Spriteを `SampleScene` のImage計4か所に割り当てた。再インポート後に原寸、中心Pivot、Border、PPU 100、Point、ミップマップなし、RGBA32を確認した。

- **戦闘表示板（P03）**。距離と魔法欄で9区画の描画と固定Borderを確認。距離は明るい面に黒文字が読め、魔法欄では125角のボタンが上下に揃う。魔法を発動して再使用待ちが表示されることも確認した。既存の体力下地と緑の残量表示を流用している。
- **作業面（P04）**。鍛冶・倉庫の背景画像をY +195から0に移し、1920×1080の画面内に収めた。両方で8 pxの角を維持し、一覧・スロット・操作ボタン・鍛冶ゲージが背景より前に描画されることを確認した。
- **表示上の残件**。鍛冶ミニゲームでは黄色の「成功！」が明るい作業面に重なり、コントラストが低い。結果文字の色と描画設定は既存仕様を維持した。Web向け固定レイアウトの見切れは[P1の記録](#p1-unity組み込み記録)を参照。

### Unityでの表示検証

1. **窓のTint**。現行の暗色を掛けると白文字は読めるが鋼の面取りと真鍮鋲が沈む。図の白Tintを推奨。素材を採用する際にSlicedとBorderも合わせて確認する。
2. **個数と品質枠**。黒い個数が暗いアイコンや暗い受け皿と重なる。数量の縁取りまたは下地の候補を比較する。青枠は明るい一覧面では読めるが、暗い受け皿では弱く見える。現行のSprite矩形はAseprite側96×96・PNG側98×98。組み込みでは外側の透明余白を含む100×100を保持する。既存の5色の役割は確認プレビューで評価する。
3. **ボタン状態**。通常とホバーはわずかな明度差。ホバーと選択は現行値が同一。区別が必要な場合は別の視覚的手掛かりを検討する。
4. **Web表示と武器参照**。960×600では詳細窓の縦が100〜160 px超過する計算で、下部メニュー帯も画面外に出る。実配信時のCanvas寸法、Iron Sword.assetのDataIcon、105.5角の複製セルが100角の選択先に入る場合の配置を組み込み前に確認する。

## P4 見出し罫の試作記録

D01はユーザー承認済み（Approved）。[Aseprite](見出し罫_試作.aseprite)・[PNG](見出し罫_試作.png)・[素材・装備詳細の表示比較](Preview/見出し罫_表示比較_Preview.png)。

- **原画の実測**。32×2 px、1フレーム、`Highlight`・`Shadow`の2層。承認済みの詳細窓と同系統の鋼を、上段の共通色 `#626477` と下段の共通色 `#20212B` で表現。各段は1 px厚で左右端まで均一。64画素すべて不透明。角飾り・状態差分は不要。
- **表示案**。`Image Type: Simple`、Preserve Aspectオフ、9-Sliceなし。高さを2 UI単位で固定し、見出し文字の右から本文の右端に揃えて横に伸ばす。合成では素材詳細の「説明」を幅368、装備詳細の「ステータス」を幅304で比較した。組み込み時はTMPの実際の文字幅と余白、Canvas倍率を確認し、追加するImageのRaycast Targetをオフにする。
- **検証**。AsepriteMCPで作成した原画をAsepriteで再読込し、PNGと全画素一致。原寸と2種類の表示幅でそれぞれ高さ2 px、各段の色が端まで均一であることを画素で確認した。合成では完成済みの森の赤銅鉱と鉄の剣を承認済みの詳細窓に重ね、罫線が見出し・本文・アイコンと重ならない位置を確認した。Unityでの実表示は組み込み時に確認する。

## P4 Unity組み込み記録

承認済みのAseprite Spriteを両詳細Prefabの見出しの子Imageに配置した。Simpleで高さ2 UI単位、右端は見出しの表示領域に揃え、Raycast Targetはオフ。再インポート後の32×2 px、中心Pivot、PPU 100、Point、ミップマップなしを確認した。[Gameビューの表示比較](Preview/P4_Unity表示確認_Preview.png)。

|1920×1080のPlay Modeでの実測|罫線の表示幅×高さ|見出し文字の右から罫線まで|次の本文の最上端から罫線まで|
|---|---:|---:|---:|
|素材詳細「説明」|368×2 px|25.06 px|28.92 px|
|装備詳細「ステータス」|304×2 px|18.11 px|36.30 px|

倉庫のホバー処理で両Prefabを生成し、罫線とTMPの描画位置を照合した。ポインター退出で両方の詳細が閉じることも確認。装備詳細の鉄の剣には既存のアイコン参照切れがある。[参照の例外](#現行画像の台帳)。
