# CharacterProductionPlan　Ver.2.0

2026-12-14 ｜ [暫定スタイルガイド](CharacterStyleGuide.md) ｜ [旧計画・試作履歴の原文](CharacterProductionPlan_preV2.md)

4人とも成人女性。英語名は管理IDで正式名は未定。個別の人物設定は維持。実測と記載した寸法は原画から計測した。動作と設備は別工程。

## 配役と進捗

|ID / 画面|性格・表情|髪型と識別点|体格と姿勢|頭身・キャンバス・人物幅×高さ|状況|
|---|---|---|---|---|---|
|Ruby / 鍛冶|熱血で豪快、仕事に誇りを持ち、口元に穏やかな笑みを浮かべる|深紅の高い団子、赤い瞳、赤布|豊かな上体と引き締まった腰。右斜めに両足で立つ|96×160・44×134実測|v2_08 採用済み|
|Emerald / エンチャント|知識豊富で気だるい、眠らず半眼|深緑の長髪、緑の瞳、両眼鏡必須|すらりとした腰とやや豊かな胸。右斜めで手前にも顔を開く|96×160・56×133実測|v2_03 表情調整済み・確認待ち|
|Topaz / 売買|明朗で社交的、商売上手な笑顔|金褐色ボブ、琥珀の瞳、モノクル必須|健康的な標準体格で顔・肩・胴を真正面へ|約4.8・128×160・約62×130|設計のみ|
|Sapphire / 倉庫・戦闘待機|クールかつ行動的、凛々しく自信のある目|深青のポニーテールと青い瞳|長身・細腰・長い脚。右斜めで膝を緩めて構える|約5.4・128×192・約76×148|設計のみ|

旧世代の [Ruby v20](Blacksmith/CH_Ruby_Blacksmith_v20.aseprite) は比較保管。過去の承認は旧版に限定し、現行の画風基準から除外。[Emerald v8](Enchantment/CH_Emerald_Enchantment_v8.aseprite) も旧世代の記録として保持。今回の `_v2` は制作基準Ver.2.0での初稿。以後は `_v2_02` のように世代と改稿を分ける。

## 背景とUIの再調査

[SampleScene](../../Scenes/SampleScene.unity) の Canvas → 各Manager → Background を調査。中央アンカー、中央Pivot、背景位置(0,0)、1920×1080。Constant Pixel Size、倍率1、基準100 PPU。原画480×270。以下は左上原点の背景pxで、矩形は(x,y,幅,高さ)。画面中央基準のUI位置(X,Y)は (240+X/4,135−Y/4) に換算。足元は靴底の直下。表示倍率は画面1920×1080時の案。各室の壁・床は背景PNGからの概算。

|Manager / 原画|空間・UIの位置|配置と表示案|
|---|---|---|
|Blacksmith / [鍛冶](../Im_Background/BG_Blacksmith.png)|正面の壁と浅い床、境y178。素材枠(25.25,170,25,25)と(175.25,170,25,25)、開始ボタン中心(112.75,133.75)、ゲージ中心(108.75,57)|足元(72,215)、人物2倍、背景4倍。右側に将来の作業領域を残す|
|Enchantment / [研究室](../Im_Background/BG_Enchantment.png)|床y166付近、陣x118–186 y171–185。SelectedWeapon はManager直下、現在(−350,−123)で領域(140,153.25,25,25)|陣の左上、足(102,169)、人物2倍。左の素材枠に重ならない位置|
|BuyAndSell / [店内](../Im_Background/BG_Shop.png)|正面天板y141付近、床y170。中央の Buy/Sell Field → Decision To Buy or Sell は(213.75,158.25,52.5,16)。左右に一覧|足(243,180)、人物2倍から検討。顔と両肩が天板上に出るかを確認|
|Warehouse / [待機室](../Im_Background/BG_Warehouse_v2.png)|壁下端y174付近。Equipped4 は(22,116.25,25,25)、右に一覧。左下は空き床|足(64,216)、人物2倍から試す。左上の装備欄とポニーの重なりを確認|

旧案から鍛冶の素材枠と開始位置、SelectedWeapon、装備枠の値を現行シーンに合わせて再計算。一覧は [DataUI](../../Prefab/DataUI.prefab)・[売買行](../../Prefab/BuyAndSellDataUI.prefab)、動的な詳細は [素材](../../Prefab/ItemDetailsPanel.prefab)・[装備](../../Prefab/WeaponDetailsPanel.prefab) を別途確認する。通常は背景 → 人物 → 前景 → UI。下部帯はy220以降、右一覧はおおむねx308以降。UI配置を変えて解決しない。

## Ruby　Ver.2.0 初稿

- [編集原画](Blacksmith/CH_Ruby_Blacksmith_v2.aseprite) ｜ [原寸透過](Blacksmith/CH_Ruby_Blacksmith_v2.png) ｜ [5倍](Preview/Ruby_Ver2_5x.png) ｜ [旧版比較](Preview/Ruby_Ver2_Old.png) ｜ [技法比較](Preview/Ruby_Ver2_Reference.png)
- 単体の構図原案を新規生成し、AsepriteMCPとLuaで96×160の画素に整理。眉・瞼・鼻先・口角と後れ毛、革の縁・留め具、手袋と靴を再描画。赤い結い髪と首布、生成りの巻き袖、胸から腰に沿う革胸当て、左右の長さが違う前掛け、作業ベルト、手袋、炭色のズボンと厚底靴。手前の腕を腰へ曲げ、奥の拳を下ろす。横向き寄りで見える目は片方。色はガイド§12。
- 実測は1フレーム、人物 x12–81 y12–145、余白左12・上12・右14・下14。4,762不透明px、40色、半透明0。頭頂y20付近から顎y44まで約25px、靴底まで約126px。団子と跳ね毛を除き約5頭身。旧版より膝・足首に段差を増やし、眉・瞳・笑顔を分離した。良秀に対して体幅が広く強い暖色で、口の表情を強く出している。
- 下から Back_Arm → Back_Leg → Front_Leg → Body → Apron → Belt → Neckerchief → Hair_Bun → Head → Eyes → Mouth → Front_Hair → Front_Arm。顔と後頭部はHead。目と口の裏、前掛けの裏の胴や脚などを一部補描。呼吸・瞬き・振り上げには肩、握りと隠れ面の再点検が必要。
- [背景合成](Preview/Ruby_Ver2_Blacksmith.png) ｜ [UI合成](Preview/Ruby_Ver2_UI.png)。ローカル基準(47,146)を画面(288,860)へ。原画左上は画面(194,568)。背景1ドットに人物2ドットが入る。近景の顔・衣装は背景より細かく見えるので、実機の縮小時は目を要確認。等倍の原画を保持し、表示側で調整する。
- UIは既存の鍛冶画面キャプチャの部品を現行位置へ置いた静止合成。2つの素材枠、開始、下部帯、右一覧、ゲージ、完成表示の7矩形に対し人物の不透明画素を検査。人物2倍で重なり0、同じ足元で3倍は64画素が干渉。後二者は位置検査のみ。実行中の動的詳細、別解像度、実機動作は未検証。
- 分割前と保存したASEの再書き出し、納品PNGのSHA-256が一致。背景・設備は原画に含めていない。次工程は本人の承認後。背面の炉・炎、手の前後のハンマー、前面の台・金床・加工片を独立させ、待機・呼吸・瞬き・振り上げ下ろし・加工・炎・火花を後日検討。

### Ver.2.0 表情調整版（確認待ち）

手前の瞳を大きくし、丸みのある上まぶた、短い眉、頬の色、上がった口角で明るいアニメ調の表情に調整。編集箇所は顔まわりの4層。96×160px、人物70×134px、41色、13層、1フレーム。初稿と透過範囲は同一。

[編集原画](Blacksmith/CH_Ruby_Blacksmith_v2_02.aseprite) ｜ [原寸透過](Blacksmith/CH_Ruby_Blacksmith_v2_02.png) ｜ [5倍](Preview/Ruby_Ver2_5x_02.png) ｜ [表情比較](Preview/Ruby_Ver2_Face_Comparison_02.png)

### Ver.2.0 アニメ調の表情（確認待ち）

瞳を大きく描き、顔の陰影と口元を整理。96×160px、人物70×134px、1フレーム。画像生成による表情案を参考に顔を編集した。

[編集原画](Blacksmith/CH_Ruby_Blacksmith_v2_03.aseprite) ｜ [透過PNG](Blacksmith/CH_Ruby_Blacksmith_v2_03.png) ｜ [拡大](Preview/Ruby_Ver2_5x_03.png)

### Ver.2.0 ドット絵の表情調整（確認待ち）

前髪の隙間に奥の目を描き、赤い瞳に反射を置き、口角を上げて微笑む表情に調整。96×160px、人物70×134px、41色、13層、1フレーム。

[編集原画](Blacksmith/CH_Ruby_Blacksmith_v2_04.aseprite) ｜ [透過PNG](Blacksmith/CH_Ruby_Blacksmith_v2_04.png) ｜ [全身](Preview/Ruby_Ver2_5x_04.png) ｜ [表情比較](Preview/Ruby_Ver2_Face_Comparison_04.png)

### Ver.2.0 良秀原画を参照したデザイン調整（確認待ち）

Ver.2.0初稿のルビーを基に、良秀の8パーツ分割原画から立ち姿の細長いシルエット、衣服の重なりと陰影の幅を参照。肩・手袋・靴をコンパクトにし、脚を真っすぐに見せ、左右の丈が違う前掛けに整理した。96×160px、人物44×134px、38色、13層、1フレーム。人物原画と透過PNGの再書き出しを照合済み。

[編集原画](Blacksmith/CH_Ruby_Blacksmith_v2_05.aseprite) ｜ [透過PNG](Blacksmith/CH_Ruby_Blacksmith_v2_05.png) ｜ [全身](Preview/Ruby_Ver2_5x_05.png) ｜ [原画・初稿との比較](Preview/Ruby_Ver2_Design_Comparison_05.png)

### Ver.2.0 顔の調整版（確認待ち）

v2_05を基に、指定の生成画像を参考に眼差し、頬、口元を描き直した。

[編集原画](Blacksmith/CH_Ruby_Blacksmith_v2_06.aseprite) ｜ [透過PNG](Blacksmith/CH_Ruby_Blacksmith_v2_06.png) ｜ [拡大](Preview/Ruby_Ver2_5x_06.png)

### Ver.2.0 顔の再調整（確認待ち）

指定画像の眉とまぶたの間隔、赤い瞳の位置、頬から顎にかけての段差、小さな口元を96×160pxのドット絵に反映した。

[編集原画](Blacksmith/CH_Ruby_Blacksmith_v2_07.aseprite) ｜ [透過PNG](Blacksmith/CH_Ruby_Blacksmith_v2_07.png) ｜ [顔の比較](Preview/Ruby_Ver2_Face_Comparison_07.png)

### Ver.2.0 まぶたと瞳の調整（v2_08 採用済み）

v2_07の上まぶたを整え、赤い瞳の上に淡い光を1ドット追加。

[編集原画](Blacksmith/CH_Ruby_Blacksmith_v2_08.aseprite) ｜ [透過PNG](Blacksmith/CH_Ruby_Blacksmith_v2_08.png) ｜ [目元の比較](Preview/Ruby_Ver2_Eye_Comparison_08.png)

### Ruby v2_09（確認待ち）

v2_08を基に胸まわりの輪郭とエプロンの陰影を調整。

[編集原画](Blacksmith/CH_Ruby_Blacksmith_v2_09.aseprite) ｜ [透過PNG](Blacksmith/CH_Ruby_Blacksmith_v2_09.png) ｜ [比較](Preview/Ruby_Ver2_Torso_Comparison_09.png)

### Ruby v2_10（確認待ち）

v2_09から胸まわりをさらに大きくし、エプロンの明暗を描き直した。

[編集原画](Blacksmith/CH_Ruby_Blacksmith_v2_10.aseprite) ｜ [透過PNG](Blacksmith/CH_Ruby_Blacksmith_v2_10.png) ｜ [比較](Preview/Ruby_Ver2_Torso_Comparison_10.png)

### Ruby v2_11（確認待ち）

v2_10の胸まわりの大きさを保ち、エプロンの前縁から下側へつながる丸みと陰影を調整。

[編集原画](Blacksmith/CH_Ruby_Blacksmith_v2_11.aseprite) ｜ [透過PNG](Blacksmith/CH_Ruby_Blacksmith_v2_11.png) ｜ [比較](Preview/Ruby_Ver2_Torso_Comparison_11.png)

## Emerald　魔法研究者

v2_01を再制作版とする。深緑と青緑、灰白色、緑の裏地。中世風の白衣ローブは襟、袖、前開き、裾をずらし、細い胴と長髪の境を残す。眼鏡越しに緑の目を描き、SelectedWeapon側へ手を差し出す。手前には研究書を持つ。魔法陣は背景のものを利用。Glasses、Long_Hair、Coat_Back、Coat_Front、腕を分け、呼吸、瞬き、髪・裾の揺れ、眼鏡直し、詠唱、手かざし、付与に備える。

96×160px、人物56×133px、38色、15層、1フレーム。Ruby v2_08を画風と頭身の基準に、顔の小さな陰影、色付きの輪郭、脚の長さ、布の重なりを合わせた。髪、顔、目、眼鏡、ローブ、手、研究書は編集可能。研究室への静止合成では左の素材枠との干渉を避けるため、足元を背景座標(102,169)に置いた。

[編集原画](Enchantment/CH_Emerald_Enchantment_v2_01.aseprite) ｜ [透過PNG](Enchantment/CH_Emerald_Enchantment_v2_01.png) ｜ [拡大](Preview/Emerald_Ver2_5x_01.png) ｜ [ルビーとの比較](Preview/Ruby_Emerald_Ver2_Comparison_01.png) ｜ [研究室の合成](Preview/Emerald_Ver2_Room_01.png)

### Emerald v2_02（確認待ち）

眼鏡の奥の左右のレンズに白目と緑の瞳を描き、まぶたを低く、口元を水平に近い形に整えた。

[編集原画](Enchantment/CH_Emerald_Enchantment_v2_02.aseprite) ｜ [透過PNG](Enchantment/CH_Emerald_Enchantment_v2_02.png) ｜ [目元の比較](Preview/Emerald_Ver2_Eye_Comparison_02.png)

### Emerald v2_03（確認待ち）

遠い方のレンズを1ドット下げて顔の向きに沿わせ、緑の瞳とまつ毛を縁から離した。頬と口元を暖色で柔らかく描いた。

[編集原画](Enchantment/CH_Emerald_Enchantment_v2_03.aseprite) ｜ [透過PNG](Enchantment/CH_Emerald_Enchantment_v2_03.png) ｜ [目元の比較](Preview/Emerald_Ver2_Eye_Comparison_03.png)

## Topaz　商人

Shop/CH_Topaz_Shop.aseprite 予定。白シャツ、黄褐色のベストと短い上着、ベルトと会計ポーチ、真鍮留め。笑顔で客と目を合わせる。片眼の透ける金縁と任意の細鎖。本人基準の左右腕・脚、Monocleと鎖を分離。[店内](../Im_Background/BG_Shop_Base.png) → 全身 → [カウンターと小物](../Im_Background/BG_Shop_Counter.png) → UI。呼吸、瞬き、口形、笑顔、接客と商品紹介、単眼鏡直しを想定。

## Sapphire　戦闘魔法使い

Battle/CH_Sapphire_Battle.aseprite 予定。倉庫は戦闘待機画面。紺の軽い上着、銀縁の短い外套、分割裾、細身パンツとブーツ。右へ動き出せる全身で、長い脚と後方へ流れる髪を見せる。Ponytail、Cape、Robe_Parts、腕脚を分離。[Player](../../Prefab/Player.prefab) の戦闘表示とは別途検証。素手を初案とし装備と能力は未確定。待機、瞬き、呼吸、揺れ、走行、回避、詠唱、魔法攻撃、被弾に備える。

## レビューの順序

1. Ruby v2_08を採用。Emerald v2_03を同じ倍率で確認する。
2. 承認後に共通基準を見直し、設備の前後と動作範囲を設計する。
3. 残る3人は個別指示後に制作。全員完成時は共通の足元・倍率で体格とシルエットを照合する。

