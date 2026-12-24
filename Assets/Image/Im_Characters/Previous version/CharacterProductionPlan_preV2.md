# キャラクター制作計画

[描画基準](CharacterStyleGuide.md)と併用する。4人とも成人女性。英語表記は管理IDで、人物の正式名は未定。個別指定は確定、以下の寸法・座標・追加意匠は試作案。背景・UIは変更しない。

## 配役と進捗

|管理ID・モチーフ|画面・職業|気質・表情|髪・目・識別点|体格・頭身目安|向き・姿勢|状態|
|---|---|---|---|---|---|---|
|Ruby ルビー|鍛冶職人|仕事に誇りを持つ熱血肌、自信のある笑み|深紅の高い団子、赤い瞳、赤布|肩・腕が強く豊かな胸元、約4頭身（団子を除く）|右斜め、足を開いて構える|v20 承認済み。v11・v14・v18・v19は保管版|
|Emerald エメラルド|エンチャント・魔法研究者|冷静で気だるげ、半眼|深緑の長髪、緑の瞳、両眼の眼鏡|細身、胴に対して脚を長めに描く|右斜め、顔と胸元を画面手前に開く|添付原画の比率を基に描き起こしたv8・確認待ち|
|Topaz トパーズ|売買・商人|社交的で商売上手、口角を上げた笑顔|琥珀のボブ、琥珀の瞳、片眼のモノクル|健康的な標準体格、約3.5頭身|顔・肩・胴すべて真正面、客と目線を合わせる|設計のみ|
|Sapphire サファイア|倉庫・戦闘待機の戦闘魔法使い|クールで行動的、凛とした眉|深青のポニーテール、青い瞳、銀の留め具|長身、細い腰と長い脚、約4頭身|右斜め、前後に足を開き膝を緩める|設計のみ|

## 配置根拠

Assets/Scenes/SampleScene.unity の Canvas は Screen Space Overlay、Constant Pixel Size、倍率1、基準100 PPU、Pixel Perfect オフ。各 Manager 内の背景 Image は中央アンカー・中央ピボット、位置(0,0)、1920×1080。以下は1920×1080基準で左上原点、右下正の背景px。原画は全て480×270で、人物も背景も1pxを画面4pxとする案。中央基準のUnity座標(X,Y)は (240+X/4,135−Y/4) に換算。矩形は(x,y,幅,高さ)。実機で自動的に同じ範囲が見える保証はない。特に960×600では端の見切れを再確認する。

背景の参照元は ../Im_Background/。水平な正面壁と浅い俯瞰の床。床の切替と家具は現行PNGの目視概算、人物の予定範囲・足元・倍率は提案。下部帯は表示時y220以降、右一覧は概ね(308,6.5,159,203.5)。Assets/Prefab/ の DataUI.prefab、BuyAndSellDataUI.prefab が一覧項目。ItemDetailsPanel.prefab、WeaponDetailsPanel.prefab は動的な詳細表示で反対側も覆い得る。通常時と詳細表示時を分けて検証する。

|Manager → Image / 背景名|床と設備の目安|UIの占有・注意点|人物の予定域と接地（背景px）|
|---|---|---|---|
|Blacksmith Manager → Blacksmith Background / BG_Blacksmith|壁下端y178付近、段差y240。窓約65×72、右ラック約64×118|素材枠(63.75,170,25,25)と(213.75,170,25,25)、開始(119.5,137.5,63.5,20)、ゲージ(85,51,125,13)付近|x12–56 y150–219、足(32,215)。設備込みx1–62、振り上げは上方の余白へ|
|Enchantment Manager → Enchantment Background / BG_Enchantment|y166、本棚約60×116、机約55×40|SelectedWeapon 中央基準(−350,−90)→(140,145,25,25)、魔法陣x118–186 y171–185|魔法陣の左上 x82–108 y108–169、足元基準(95,169)。右斜めで画面手前を見る|
|BuyAndSell Manager → BuyAndSell Background / BG_Shop|正面カウンターx177–302 y141–201、床y170|左右一覧x13–172と308–467。Buy/Sell Field → Decision To Buy or Sell は(213.75,158.25,52.5,16)。上部と下部の金額欄に注意|x226–259 y101–184、足(243,180)は隠れる。高さ約76で顔と上体を天板より上に出す|
|Warehouse Manager → Warehouse Background / BG_Warehouse_v2|y174、左ラック下端y131、右棚約75×125|Equipped1–4 各25角、左上(189.25,37.5) (69.5,37.5) (206.75,89) (52,89)|x13–59 y146–219、足(35,216)、右へ踏み出す余白を残す|

描画順は背景 → 背面設備や陣 → 人物 → 前景設備 → UI。売買だけは BG_Shop_Base → 全身の人 → BG_Shop_Counter（小物込み）→ UI。魔法陣は背景側だけに置く。倉庫は戦闘待機。Assets/Menu/Battle/Battle Manager.cs の左スクロール、シーンの enemySpawnX=1013、Player.prefab の MagicSpawnPoint と Enemy / Magic.prefab を参照。右向きは構図案。既存の100角のプレイヤー表示と待機用の背景座標は別に扱う。装備・能力は追加しない。

## 個別仕様と制作単位

全て透過、1フレーム。本人の色はガイドの同一IDを参照。下記の原点は背景上のキャンバス左上。予定の本体矩形は絵の目安で、余白込みのキャンバスとは区別する。出力は本書のある場所からの相対パス。

### Ruby

- 編集データは Blacksmith/ の保管版を参照。設備込み96×96、原点(0,130)、靴底基準(32,85)。現行の人物は33×57px。赤い襟布、生成りの巻き袖、革胸当てと前掛け、作業ベルト、厚手の手袋、ズボン、編み上げ風の作業靴。体の厚みは胸当ての面と側面で描く。顔の右に作業方向を開ける。
- 共通部位に Hair_Bun、Apron、手の握りを追加。奥に Furnace_Back / Furnace_Fire、手前に Workbench / Anvil / Workpiece、手の間に Hammer。加工物は無銘の金属片。炉は背後、金床は画面右。人物のみ先に確認し、設備を載せて再確認する。
- 将来は待機、呼吸、瞬き、振り上げ・下ろし、加工、炎の揺れ、火花。Sparks は動きを作る段階で追加。

#### 保管中のRuby試作

- 分離PNGは96×96で原点が共通。奥から Contact_Shadow → Furnace_Back → Furnace_Fire → Body_BehindGrip → Hammer → Front_Hand → Workbench → Anvil → Workpiece の順。Body は手袋込みの人物単体用。

#### Ruby 4頭身・胸元調整版 v11（承認待ち）

- 胸当ての前側を最大4px張り出させ、下面の影を加えて腰の細さとの対比を強めた。人物の境界は33×57px。編集したレイヤーは Apron。
- [Aseprite編集データ](Blacksmith/CH_Ruby_Blacksmith_v11.aseprite)・[比較（左v10、右v11）](Preview/Ruby_Redesign_Comparison_6x_v11.png)・[人物単体PNG](Blacksmith/CH_Ruby_Blacksmith_Body_v11.png)・[鍛冶画面](Preview/Ruby_UI_v11.png)。

#### Ruby v11を土台にした表情調整版 v14（承認待ち）

- v11の顔の長さと輪郭で、肌の明部をまとめ、瞳の明暗と短い口角の線を整理した。Face、Eyes、Mouth を編集した。
- [Aseprite編集データ](Blacksmith/CH_Ruby_Blacksmith_v14.aseprite)・[表情の比較（左v11、右v14）](Preview/Ruby_Face_Comparison_8x_v14.png)・[人物単体PNG](Blacksmith/CH_Ruby_Blacksmith_Body_v14.png)・[鍛冶画面](Preview/Ruby_UI_v14.png)。

#### Ruby 前髪を戻した v18（確認待ち）

- v16の顔の長さを保ち、Front_Hair と Eyes をv14の配置に戻した。口は小さなV字にした。v14の前髪では奥側の目を見える大きさにする必要があるため、目はv14と同じサイズにした。
- [Aseprite編集データ](Blacksmith/CH_Ruby_Blacksmith_v18.aseprite)・[比較（左v16、右v18）](Preview/Ruby_Face_Comparison_8x_v18.png)・[人物単体PNG](Blacksmith/CH_Ruby_Blacksmith_Body_v18.png)・[鍛冶画面](Preview/Ruby_UI_v18.png)。

#### Ruby 右目調整版 v19（確認待ち）

- v18の画面右側の目を顔の内側に1px寄せ、白目・赤い瞳・上瞼を整理した。髪と口はv18のまま。
- [Aseprite編集データ](Blacksmith/CH_Ruby_Blacksmith_v19.aseprite)・[比較（左v18、右v19）](Preview/Ruby_Face_Comparison_8x_v19.png)・[人物単体PNG](Blacksmith/CH_Ruby_Blacksmith_Body_v19.png)・[鍛冶画面](Preview/Ruby_UI_v19.png)。

#### Ruby 参考画像に合わせた目の調整 v20（承認済み）

- 参考画像の短い上まぶたと青紫がかった白目を意識し、v19の目を描き直した。瞳はRubyの赤を維持した。設備を分離して合成する場合は、v20の Body_BehindGrip とv19の設備・手袋のPNGを使う。
- [Aseprite編集データ](Blacksmith/CH_Ruby_Blacksmith_v20.aseprite)・[比較（左v19、右v20）](Preview/Ruby_Face_Comparison_8x_v20.png)・[人物単体PNG](Blacksmith/CH_Ruby_Blacksmith_Body_v20.png)・[鍛冶画面](Preview/Ruby_UI_v20.png)。

### Emerald

- v8は添付の「良秀_ドット絵AI加筆ベース_8パーツ分割.aseprite」（80×122px、1フレーム）を構造の参考に、脚を長く、肩から腰までを細身にして全身を新しく描いた。上着の裾と脚を分けて左右の足が見えるようにした。深緑の長髪、眼鏡、灰白のローブ、研究書はエメラルドの仕様。64×96px、人物27×62px、21色、1フレーム・17層。足元は背景(95,169)。
- [v8 Aseprite編集データ](Enchantment/CH_Emerald_Enchantment_v8.aseprite)・[透過PNG](Enchantment/CH_Emerald_Enchantment_v8.png)・[全身比較（左v7、右v8）](Preview/Emerald_Revision_Comparison_6x_v8.png)・[背景・UI合成](Preview/Emerald_Enchantment_Preview_v8.png)。

#### v7（添付原画に基づく描き起こし前）

- v7は肩、袖、ローブの胴と裾、脚を細く調整した。長髪の量感も肩幅に合わせ、目・眼鏡・顔はv6を使った。64×96px、人物25×59px、21色、1フレーム・17層。配置基準は背景(95,169)。
- [v7 Aseprite編集データ](Enchantment/CH_Emerald_Enchantment_v7.aseprite)・[透過PNG](Enchantment/CH_Emerald_Enchantment_v7.png)・[全身比較（左v6、右v7）](Preview/Emerald_Revision_Comparison_6x_v7.png)・[背景・UI合成](Preview/Emerald_Enchantment_Preview_v7.png)。

#### v6（体格の調整前）

- v6では胸元の細かな線を減らし、白いローブと深緑の内衣を広い面で描き分けた。袖口と手の境界を整理し、研究書には表紙とページの断面を置いた。左右の靴底の間に1pxの隙間を設けた。足元は背景(95,169)。64×96px、人物30×59px、21色、1フレーム・17層。
- [v6 Aseprite編集データ](Enchantment/CH_Emerald_Enchantment_v6.aseprite)・[透過PNG](Enchantment/CH_Emerald_Enchantment_v6.png)・[全身比較（左v5、右v6）](Preview/Emerald_Revision_Comparison_6x_v6.png)・[背景・UI合成](Preview/Emerald_Enchantment_Preview_v6.png)。

#### v5（シルエットと衣装を整理する前）

- 描き起こし版v5は肩と胸元を手前に開き、左右の靴と眼鏡越しの両目で右斜めの向きと視線を示した。手前の手で研究書を腰の位置に持つ。64×96px、人物30×59px、21色、1フレーム・17層。配置基準は背景(95,169)。静止プレビューで通常UIの7領域と重ならないことを確認した。
- [v5 Aseprite編集データ](Enchantment/CH_Emerald_Enchantment_v5.aseprite)・[透過PNG](Enchantment/CH_Emerald_Enchantment_v5.png)・[Rubyとの比較](Preview/Ruby_Emerald_Comparison_6x_v5.png)・[背景・UI合成](Preview/Emerald_Enchantment_Preview_v5.png)。

#### v4（描き起こし前）

- v4はv3の頬から顎を絞り、口元を輪郭に合わせた。画面上の足元は背景(95,169)。64×96px、人物33×59px、21色、1フレーム・17層。
- [v4 Aseprite編集データ](Enchantment/CH_Emerald_Enchantment_v4.aseprite)・[透過PNG](Enchantment/CH_Emerald_Enchantment_v4.png)・[顔の比較](Preview/Emerald_Face_Comparison_8x_v4.png)・[背景・UI合成](Preview/Emerald_Enchantment_Preview_v4.png)。

#### v3（顔の輪郭調整前）

- v3は顔と肩を画面手前へ開いた右斜め向き。鼻先と口を内側に寄せ、両目の緑の瞳が眼鏡から見えるようにした。原点は背景(64,84)、靴底の基準は背景(95,169)で、魔法陣の上端y171より上に置く。64×96px、描画範囲33×59px、1,316不透明px、21色、1フレーム・17層。静止合成で通常UIの7領域と重ならないことを確認した。
- [v3 Aseprite編集データ](Enchantment/CH_Emerald_Enchantment_v3.aseprite)・[透過PNG](Enchantment/CH_Emerald_Enchantment_v3.png)・[Rubyとの比較](Preview/Ruby_Emerald_Comparison_6x_v3.png)・[背景・UI合成](Preview/Emerald_Enchantment_Preview_v3.png)・[作業域拡大](Preview/Emerald_Enchantment_Detail_v3.png)。

#### v2（配置と視線の変更前）

- v2はRubyと同じ右斜め向き。近い目と奥の目の幅を描き分け、青灰の眼鏡の内側に白目と緑の瞳を配置。原点は背景(54,126)、靴底の基準はキャンバス(31,85)・背景(85,211)。64×96px、描画範囲35×59px、1,320不透明px、22色、1フレーム・17層。通常UIの7領域と重ならないことを静止合成で確認した。
- [v2 Aseprite編集データ](Enchantment/CH_Emerald_Enchantment_v2.aseprite)・[透過PNG](Enchantment/CH_Emerald_Enchantment_v2.png)・[Rubyとの比較](Preview/Ruby_Emerald_Comparison_6x_v2.png)・[左下配置の背景・UI合成](Preview/Emerald_Enchantment_Preview_v2.png)・[作業域拡大](Preview/Emerald_Enchantment_Detail_v2.png)。

#### 初版（配置変更前の記録）

- [Aseprite編集データ](Enchantment/CH_Emerald_Enchantment.aseprite)・[透過PNG](Enchantment/CH_Emerald_Enchantment.png)。64×96px、1フレーム、17層。描画範囲はx11–45、y27–85の35×59px。1,318不透明px、22色、半透明なし。原点(201,126)、足元基準(32,85)で、背景上の足元は(233,211)。
- 灰白のローブに深緑の裏地と縁、腰に研究ポーチ。深緑の長髪は腕の後ろへ流し、細い青灰の眼鏡越しに緑の半眼を見せる。左の魔法陣へ低く手を差し出した姿勢。体格は衣装の重なりと腰の絞りで表現。
- 色面は髪・緑布の #213437・#2A4945・#205A4F・#327867・#42917C・#60B79B、ローブの #FFF5E6・#E4DFD2・#CDD0C9・#A0A1AA・#626477・#353746、肌の #F7DEC2・#FFDCBA・#F5AF7B・#DA805E・#9E5149 が中心。輪郭、革、金具には #20212B・#483243・#694A3D・#91664E・#D6AC59 を使用。
- 奥から Long_Hair → Coat_Back → Back_Leg → Front_Leg → Body → Back_Arm → Coat_Front → Equipment → Props → Head → Face → Front_Hair → Eyes → Mouth → Glasses → Front_Arm → Front_Hand。髪・ローブ・肌・腕は重なる部分まで描き込んだ。待機・瞬き・呼吸・髪や裾の揺れ・詠唱を作る段階で、可動範囲と隠れた箇所を再確認する。
- [Rubyと同倍率・同じ靴底位置での比較](Preview/Ruby_Emerald_Comparison_6x.png)・[背景とUIの合成](Preview/Emerald_Enchantment_Preview.png)・[作業域の拡大](Preview/Emerald_Enchantment_Detail.png)。合成は既存キャプチャのUIを SampleScene の配置に合わせた静止プレビュー。武器枠、素材枠3個、実行ボタン、右一覧、下部帯の7領域に本体の不透明ピクセルが重ならないことを確認した。動的な詳細ポップアップと別解像度の実機表示は今後検証する。
- 眼鏡の細い橋・レンズと上瞼の視認性、ローブと長髪の可動時の重なりは、今回の試作の承認後に固有基準へ追記する候補。

### Topaz

- Shop/CH_Topaz_Shop.aseprite。64×96、原点(211,95)、足(32,85)、本体約34×76。正面例外。短い琥珀ボブ、白シャツ、黄褐色のベストと短いジャケット、真鍮留め、ベルトと会計ポーチ。片目に透ける丸い金縁と片側だけの細い鎖。左右の目の高さを合わせる。
- 本人基準の Left_Arm / Right_Arm、Left_Leg / Right_Leg、Monocle、Monocle_Chain。全身を描き、下半身は前景で隠す。瞬き・呼吸・口形・笑顔・接客の腕・商品紹介・モノクル直しに備える。

### Sapphire

- Battle/CH_Sapphire_Battle.aseprite。64×96、原点(3,131)、足(32,85)、本体約45×68。紺の短い上着、銀縁の短い外套と分割裾、細身パンツとブーツ。脚長で軸を前へ、髪は後方へ。研究者より軽い衣装で戦闘への移行を示す。
- 共通部位に Ponytail、Cape、Robe_Parts。現段階は素手。戦闘待機・呼吸・瞬き・髪や外套の揺れ・走行・詠唱・攻撃・回避・被ダメージに備える。魔法の道具や効果は仕様が決まってから別層にする。

## 確認ゲート

Ruby v20を比較の基準とする。Emeraldは原寸・整数倍・背景UI合成・保存データ再読込を確認済みで、レビュー待ち。残るキャラクターは次の指示に従う。全員の完成時に同倍率・同じ足元で、設備を除いて4人を並べ、身長・顔・服・体格・色を抜いた輪郭を比較する。
