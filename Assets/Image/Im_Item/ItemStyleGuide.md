# アイテム素材スタイルガイド

ゲームのインベントリで、名前を隠しても素材の種類と特徴が伝わるアイコンを作る。登録データと照合した承認済み28点を基に、種類・材質別の描き方、5段階のレアリティ、強化結晶、局所発光の制作基準を定める。確認済みの適用範囲は第18章の参考素材を参照する。

## 1. 参考資料
- 制作プロンプトは `C:/Users/kouma/Downloads/ドット絵生成プロンプト/` の「ゲーム素材制作 共通ベースプロンプト.txt」と「アイテム素材専用プロンプト.txt」。共通色は前者の第13章、共通描画基準は第14章。
- [WeaponStyleGuide.md](../../Resources/Im_Equipment/WeaponStyleGuide.md) の輪郭・ピクセル配置、色彩・材質・陰影、レアリティ間の比較表を参照。武器の長軸、刀身比率、構え、サイズ上限は適用しない。
- 同じゲームの実物を比較するには [参考素材一覧](#18-参考素材と承認状況) を使用する。説明に反する共有アイコンや英語のファイル名を、外見の根拠にしない。

## 2. 基本画風
精細な16bit風の静止画。透明背景に一点だけ、正面または斜め横から描く。中央付近に最も重要な部位を置く。文字、数値、レアリティ枠、床、落ち影、手を描き込まない。

## 3. キャンバス・密度
- 原則64×64 px・1フレーム。重心をキャンバス中央付近に置き、四辺に透明の余白を確保する。細長い木材は斜め、鉱石・インゴットは横長、結晶群は上向きの稜を活かす。同系統は表示サイズと重心を揃える。
- 初稿は承認済み参考のうち外形が近いものを原寸で置き、最長辺と重心を合わせてから形に応じて調整する。木の棒の節や結晶の先端には余白を残し、インゴットの厚みや鉱石の横幅を保つ。
- 大きな明面と影を先に組み、木目・割れ目・反射は数箇所にまとめる。1 px単位の境界と短い段差を使い、原寸と32 px相当で主要な面と外形が読めることを確認する。レアリティごとに解像度やドットの細かさを変えない。
- 参考6点の実測は、不透明範囲の最長辺が45〜55 px、最も狭い辺の余白が4〜9 px、使用色が5〜9色。これらは配置や色数を比較するための観察値。[個別の実測値](#実測と画風の照合) を参照する。

## 4. Unityデータの引き方（実装確認済み）
1. [All Item List.asset](../../Databases/Dbs_Item/All%20Item%20List.asset) は `Dbs_It_StatusDataBases.List`。検索側の [For search_Item.asset](../../Databases/Dbs_Item/Db_Item/For%20search_Item.asset) は `Db_It_StatusDataBase.ItemList`。各参照のGUIDを [D_Item/](../../Databases/Dbs_Item/Db_Item/D_Item/) の `.asset.meta` と照合する。`Possessed_Item.asset` は所持側であり、同じ素材を別品として加算しない。
2. 各 `.asset` は `D_It_StatusData : BaseData` のScriptableObject。`BaseData.Id / Name / ItemDescription`（保存名 `id / name / ItemDescription`）と `SeeRarity / SeeKinds / SeeAttribute`（`rarity / kinds / attribute`）を読む。必要なときだけ `EfficacyItemDescription` や `SeeBuff_DeBuff_Kinds` で用途を確認する。表示名はUnityの `m_Name` と異なる場合がある。
3. `ItemUI.Initialize(D_It_StatusData, …)` が `DataIcon` のSpriteを `itemImage.sprite` に直接設定する。レアリティ色は別のUI画像。ファイルを置くだけでは割り当ては変わらない。`Effect` はゲーム用GameObject参照で、AsepriteのEffectレイヤーとは別。
4. 調査時の検索リストは30参照、解決できる登録は28品。所持側の28参照は同じ28品。検索側の未解決GUIDは `c0f14ef513f4ac84aaa6d500650afaa9` と `dfa347809c7d75040804effd2da0b3cb`。個別データ29ファイルのうち `Test item.asset` は両リスト外。確認できた登録は Material 21・EnchantMaterial 7、Common 15・Uncommon 6・Rare 4・Epic 2・Legendary 1。ほかのKindsはこの集合に0件。七つの強化結晶はすべてID 0なので、管理はGUID・ファイル名・表示名を併記する。
5. 登録28品の `DataIcon` には旧「石」のGUIDが10品、旧「鉄」が8品、旧「木の棒」が2品、未設定が8品。現在のファイル上では旧3画像のGUIDに対応するアセットが見つからないため、Unityで表示用Spriteの参照解決を確認する。承認済み編集元は第18章を参照し、ゲーム側への割当は別工程で扱う。

## 5. アイテム名から形を決める
判断順は **データの明記 → 名前と説明から読める特徴 → 同系統の既存画像 → 本ガイド → 武器ガイドの共通画風 → 共通プロンプト**。名称の末尾を手掛かりに「束」「片」「鉱」「核」などの外形を先に作る。例えば「森ゴブリンの鍛鉄片」は整った延べ棒よりも、鍛えた面と割れた端の組み合わせが合う。

## 6. 説明テキストから外見を決める
色、材質、部位、生育・加工状態、属性、発光の明記を抜き出す。制作票は「原文」「そこから決めた形・配色」「指定のない意匠」を分ける。「淡く光る」と「魔力を帯びる」は異なる。後者では反射や内部の層でもよい。数値効果を紋章や新しい属性に置き換えない。英名 `ThunderCrystal` の日本語設定は「翠晶石」なので雷や黄色い放電は描かない。

## 7. 種類別の描画基準
下記は読み取れた登録28品を重複なしで振り分けた**制作上の分類**。C#のKindsとは区別する。

| Kinds | 描く対象 | 件数 | 正式基準 |
|---|---|---:|---|
| Material | 石・鉱石 | 3 | 石は一塊の割れ面、鉱石は母岩と幅が変わる鉱脈で区別する。夜光鉱は鉱脈に沿った淡い局所光。 |
| Material | 金属・加工片 | 3 | 鉄は直線的なインゴット、鍛鉄片は鍛造面と角張った破断面、古い刃は欠けと局所的な錆で判別させる。 |
| Material | 結晶・樹液由来の凝塊 | 3 | 翠晶石は根元を共有する成長面、琥珀は滴形と樹脂の層、霊銀樹の凝晶は樹液の流れに沿う連続した結晶稜で分ける。 |
| Material | 木・草 | 5 | 棒は節と切り口、枝材は分岐と折り口、心材は厚い割り材と年輪を使う。薬草の束は葉・揃えた茎・結び目が32 px相当で分かるように配置する。 |
| Material | 魔物の部位 | 3 | 牙は太い根元から先端へ弧を描く。甲殻片は重なる硬い板と厚い破断面、翼膜は薄い面、太い折れ筋と波打つ縁を描く。 |
| Material | 晶核・芯核・胞子核等 | 4 | 外側の材質と内部の形を分ける。晶核は結晶面、芯核は根の包み、胞子核は菌質層と内側の粒、原初核は根の外形と種で見分けられるようにする。 |
| EnchantMaterial | 強化結晶 | 7 | 同じ光源と面の描き方で小さな結晶の系統に揃える。用途は高さ・傾き・稜・面の幅の違いで表し、色を外した縮小表示でも確認する。 |

## 8. 材質の描き分け

| 材質 | 正式基準 |
|---|---|
| 木 | BrownとLight Brownを軸に、長手に沿う明暗、短い木目、端の切り口で木質を表す。反射は細く途切れさせる。 |
| 石・母岩 | Dark Gray・Gray・Light Grayで大きな割れ面を分ける。短い亀裂と角の欠けを添える。 |
| 鉱脈 | 赤銅鉱では灰色の母岩に赤茶と銅橙を重ねる。筋の幅と途切れを作り、最も明るい反射を鉱物の一部に絞る。 |
| 鉄材 | 低彩度の青灰色の側面に、灰白色の面取りと細い反射を合わせる。上面・側面・端面の境をはっきりさせる。 |
| 結晶 | 翠晶石では暗緑、中間の緑、明るい稜を段階的な色面で組む。成長面と短い内部反射で結晶の厚みを示す。 |
| 琥珀 | 赤茶の外皮、橙〜黄の内部、流れに沿う短い色面で凝固した樹脂を表す。透け感は不透明色の明度差で出す。 |
| 草・葉 | 広い緑の明暗と短い葉脈で描く。朝露は葉面の青い小滴と短い反射で示す。 |
| 牙・甲殻・翼膜 | 牙は象牙色の面と内側の影。甲殻は節ごとの広い色面と縁の厚み。翼膜は面を横切る折れと柔らかな明暗で描く。 |
| 古木の心材 | 木口の扇状の年輪と、長手方向に続く濃い芯の色をつなぐ。 |
| 菌質・胞子 | 外側の菌質を色面で重ね、内側の粒のまとまりと区別する。 |

## 9. レアリティの扱い
データの材質・色・形状・由来を優先し、同系統を並べて成長・構造・加工の違いを確認する。レアリティの表示色はUI側が担当する。高レアリティは、32 px相当でも分かる外形や断面の違いを先に作り、色・反射はその構造に沿わせる。発光はデータに記された性質に応じて第12章を適用する。

## 10. レアリティ比較表
| レアリティ | 外形・材質・光の正式基準 |
|---|---|
| Common | 木の棒、石、赤銅鉱や薬草など、採取物や基本素材の形を明瞭にする。節、割れ面、鉱脈など、判別に役立つ細部に反射を絞る。 |
| Uncommon | 鉄は面取りと反射、翠晶石は成長面と稜、厚翼膜は折れで特徴を出す。夜光鉱では設定に沿う淡い発光を鉱脈に絞る。 |
| Rare | 希少な由来を外皮・内層の区別に反映する。琥珀の樹脂層、芯核の木質、魔晶核の裂け目、凝晶の連なる稜など、素材ごとに主な特徴を置く。 |
| Epic | 材質と構造の両方に出自を反映する。千年樹の心材は割り材の形・年輪・濃い芯、王胞子核は菌質の層・胞子が集まる断面を一体にする。 |
| Legendary | 固有の由来を外形の段階から読み分けられるようにする。原初核では枝分かれする根が種を包む姿に意匠を集約し、核の内層と根の構造を等倍と縮小で確認する。 |

## 11. 共通カラーパレット
[GamePalette.gpl](../Palette/GamePalette.gpl) は共通プロンプト第13章の基準23色。無彩色は石と境界、暖色は赤銅・樹脂、寒色は金属や結晶、自然色は植物系に使う。紫・金・桃も素材の指定に従う。1品に全色は使わない。追加色には対象部位と理由を残す。下位レアリティの素材を識別色で塗り替えない。

## 12. 輪郭・陰影・光源
左上の明面、中間面、右下の影を最低3段階の目安で置く。濃い有彩色の輪郭を基本に、光の当たる角で短く弱める。透明から不透明へ明瞭に切り替え、アンチエイリアス・ぼかし・意図しない半透明や孤立点は使わない。反射は光を受ける面、発光は説明に根拠のある部位に限定する。

局所発光の正式な参考は夜光鉱。鉱脈を本体レイヤーに描き、淡い発光は `Effect` で上から色を重ねる。承認例では25 pxの色が変化し、輪郭と透過は一致する。この画素数は観察値。Effectを非表示にしても形と材質が読める状態で保存し、表示あり・なしを等倍と縮小で確認する。翠晶石のように魔力が記されている品では、設定に合う内部の面や反射も選べる。外周のオーラや粒子は今回の承認例の適用範囲外。

## 13. 同系統の統一
同じ材質は鉱石・加工片・武器で中間色と反射の硬さを照合する。その上で鉱脈、加工面、使用痕で区別する。インベントリで隣接する品は色を消しても形の違いが残るようにする。

## 14. 編集レイヤー
Baseは輪郭と塊、Materialは成分や色面、Shadowは影、Highlightは受光面、Detailは内部の層や細部。発光・魔力表現を加える場合は独立したEffectに置き、非表示でも物体として成立させる。不要な空レイヤーを作らない。

## 15. 保存と命名
既存の `Assets/Image/Im_Item/` 直下に日本語名の編集元を置く。編集元は `<表示名>.aseprite`、透過PNGも同じ語幹にする。同名のクリスタルはレア度を添えて区別する。確認画像は既存の `Preview/` に置く。Aseprite Importerの設定、既存画像とDataIconは維持する。

## 16. 制作手順
1. 入力は**アイテムIDまたはゲーム内の表示名**。第4章の手順で検索リストのGUIDを個別データに解決し、数値は `id`、表示名はエスケープを復元した `name` に完全一致させる。一致が1件ならそのアセットで制作を始める。例として「101」は `Wooden stick.asset`、「翠晶石」は `ThunderCrystal.asset`。
2. 複数一致なら、候補の表示名・ID・ファイルを示し、表示名またはファイルで対象を確定する。ID 0には強化結晶7品が該当する。0件なら名前の表記と登録リストを照合し、見つかった候補は確認用に提示する。登録先を特定できた品だけを制作に進める。
3. GUID、ID、表示名、説明原文、Kinds、レアリティ、属性、現行DataIconを制作票に記録する。同じ種類または材質の承認済み参考を選び、食い違う場合はデータの明記を優先する。必須の見た目と、制作者が選んだ配色・構図・加工状態を分けて書く。
4. 原寸で近いアイテムと武器を比較し、外形、主な面、余白、色、Effectの要否を決める。AsepriteMCPで透明キャンバスに、外形→材質→影→反射・細部の順で描く。必要に応じてAseprite CLI/Luaを併用する。
5. 編集元・透過PNG・確認用プレビューを第15章に沿って保存する。編集元を開き直し、合成結果とPNGを画素単位で照合する。32 px相当・原寸・整数倍で見比べる。
6. 承認後に参考素材一覧を更新する。ゲーム側への割当は別工程として扱う。

## 17. 完成品チェック
- [ ] 表示名・説明・レアリティ・種類と矛盾しない。未記載の能力や由来を描き足していない。
- [ ] IDまたは表示名から個別データを一意に特定し、GUID・参照ファイル・表示名を記録した。説明で指定された特徴と、制作時の判断を区別できる。
- [ ] シルエットだけで種類を識別でき、材質の差が原寸・縮小でも残る。隣のアイコンの色違いに見えない。
- [ ] 武器と並べたときの色面の大きさ、左上光源、階段状の輪郭が揃う。
- [ ] 原則64×64 px・1フレーム。重心、四辺の透明な余白、原寸と32 px相当での識別性を確認した。輪郭は明瞭で、ぼかしや不要な半透明がなく、本体のみが描かれている。
- [ ] 同系統と比べてデータ由来の材質・形・加工が伝わる。発光に設定の根拠があり、Effectを使った場合も非表示で材質と外形が読める。
- [ ] 高レアリティは明色や装飾を外しても外形・断面・材質の構成に由来が表れる。強化結晶は色に加えて稜と面の向きで見分けられ、薬草は結び目と茎が32 px相当で読める。
- [ ] 局所発光はEffect表示の有無で本体の透過が揃う。発光箇所と非表示時の材質を比較した。
- [ ] Asepriteを開き直し、レイヤーとPNGとの画素一致を確認した。保存名、個別データの参照元、承認状況を記録した。

## 18. 参考素材と承認状況

### 承認済みアイテム28点

編集元はすべて `Assets/Image/Im_Item/` 配下。表のリンクを正式な参照先とする。最初の21品は `Material`、強化結晶7品は `EnchantMaterial`。全品の属性は `None`。説明は `ItemDescription` 原文。ファイル名の「試作」「修正版」は制作履歴を示す。

| ID・データ | 表示名・レアリティ | 説明 | 画像への反映・Aseprite編集元 |
|---|---|---|---|
| 101・[Wooden stick.asset](../../Databases/Dbs_Item/Db_Item/D_Item/Wooden%20stick.asset) | 木の棒・Common | 丈夫な木の棒。ゴブリンが持ち歩いていることもある。 | 丈夫そうな太さの斜めの棒。節と切り口、長手に沿う茶色の木目。[木の棒.aseprite](木の棒.aseprite) |
| 102・[Stone.asset](../../Databases/Dbs_Item/Db_Item/D_Item/Stone.asset) | 石・Common | 地面や洞窟で見つかる、一般的な石材。 | 低彩度の一塊。大きな割れ面と短い亀裂で自然石を示す。[石.aseprite](石.aseprite) |
| 103・[Iron.asset](../../Databases/Dbs_Item/Db_Item/D_Item/Iron.asset) | 鉄・Uncommon | 鍛冶の基礎となる金属素材。 | 従来のインゴット形を踏襲し、明るい面取り、暗い側面、短い反射で鉄の厚みを示す。[鉄.aseprite](鉄.aseprite) |
| 104・[CopperOre.asset](../../Databases/Dbs_Item/Db_Item/D_Item/CopperOre.asset) | 森の赤銅鉱・Common | 森の浅い地層から採れる、ありふれた赤銅鉱。 | 横長の母岩を赤銅色の鉱脈が横切る。短い強反射を鉱物部分に置く。[森の赤銅鉱.aseprite](森の赤銅鉱.aseprite) |
| 114・[ThunderCrystal.asset](../../Databases/Dbs_Item/Db_Item/D_Item/ThunderCrystal.asset) | 翠晶石・Uncommon | 森の地中で育つ、魔力を帯びた緑色の結晶。 | 共通の根元から伸びる高さの違う緑の結晶。短い内部反射で魔力を示唆する。[翠晶石.aseprite](翠晶石.aseprite) |
| 115・[StarsteelOre.asset](../../Databases/Dbs_Item/Db_Item/D_Item/StarsteelOre.asset) | 古森の琥珀塊・Rare | 古森の樹液が長い年月をかけて固まった琥珀。 | 滴形、暗い外皮、橙〜黄色の内部を走る層で、長く固まった樹脂を表す。[古森の琥珀塊.aseprite](古森の琥珀塊.aseprite) |
| 105・[OakSpiritwood.asset](../../Databases/Dbs_Item/Db_Item/D_Item/OakSpiritwood.asset) | 若木の枝材・Common | 森で手に入る、軽く加工しやすい若木の枝。 | 分岐と淡い木口で、木の棒より若く細い枝を表す。[若木の枝材.aseprite](若木の枝材.aseprite) |
| 106・[ManaHerbBundle.asset](../../Databases/Dbs_Item/Db_Item/D_Item/ManaHerbBundle.asset) | 森露草の束・Common | 森の朝露を含んだ薬草。わずかに魔力を帯びる。 | 数枚の葉を広げ、揃えた茎と結び目で束を示す。露は葉に付く小滴として描く。[森露草の束.aseprite](森露草の束.aseprite) |
| 107・[WindWolfFang.asset](../../Databases/Dbs_Item/Db_Item/D_Item/WindWolfFang.asset) | 森狼の牙・Common | 森狼の鋭い牙。武器の刃や穂先を鍛えるための、森でよく見つかる素材。 | 太い根元から細い先端へ曲げ、象牙色の面と濃い内側で牙の厚みを示す。[森狼の牙.aseprite](森狼の牙.aseprite) |
| 108・[RockbeastShell.asset](../../Databases/Dbs_Item/Db_Item/D_Item/RockbeastShell.asset) | 苔角獣の甲殻片・Common | 苔角獣の背を覆う硬い甲殻の欠片。防具や武器の芯材に使われる。 | 苔の付いた硬い板を重ね、縁に褐色の破断面を残す。[苔角獣の甲殻片.aseprite](苔角獣の甲殻片.aseprite) |
| 109・[FireLizardScale.asset](../../Databases/Dbs_Item/Db_Item/D_Item/FireLizardScale.asset) | ゴブリンの錆びた刃・Common | 森ゴブリンが使い古した、錆びた粗末な刃。 | 古い刃の欠け、鈍い金属面、赤茶の錆を分ける。[ゴブリンの錆びた刃.aseprite](ゴブリンの錆びた刃.aseprite) |
| 110・[MithrilSand.asset](../../Databases/Dbs_Item/Db_Item/D_Item/MithrilSand.asset) | 森ゴブリンの鍛鉄片・Uncommon | 森ゴブリンが鍛えた鉄の欠片。少量ながら丈夫。 | 灰白の鍛造面と青灰の破断面を組み合わせる。[森ゴブリンの鍛鉄片.aseprite](森ゴブリンの鍛鉄片.aseprite) |
| 111・[MoonSilverOre.asset](../../Databases/Dbs_Item/Db_Item/D_Item/MoonSilverOre.asset) | 夜光鉱・Uncommon | 夜の森で淡く光る、少し珍しい鉱石。 | 母岩の中の青い鉱脈だけを淡く発光させる。[夜光鉱.aseprite](夜光鉱.aseprite) |
| 112・[SpiritTreeBranch.asset](../../Databases/Dbs_Item/Db_Item/D_Item/SpiritTreeBranch.asset) | 深森の魔木枝・Uncommon | 森の奥で長い年月を過ごした魔木の枝。 | 古い枝の分岐、濃い樹皮、短い木目で若木と区別する。[深森の魔木枝.aseprite](深森の魔木枝.aseprite) |
| 113・[WyvernScale.asset](../../Databases/Dbs_Item/Db_Item/D_Item/WyvernScale.asset) | 大森バットの厚翼膜・Uncommon | 大きな森バットの厚く丈夫な翼膜。 | 紫褐色の膜に太い折れ筋と波打つ縁を残す。[大森バットの厚翼膜.aseprite](大森バットの厚翼膜.aseprite) |
| 116・[DragonboneCore.asset](../../Databases/Dbs_Item/Db_Item/D_Item/DragonboneCore.asset) | 樹精の芯核・Rare | 樹精の中心部に宿る、濃い魔力を持つ芯核。 | 曲がった根の木質部で、暗緑の芯を一部包む。[樹精の芯核.aseprite](樹精の芯核.aseprite) |
| 117・[AbyssCrystalCore.asset](../../Databases/Dbs_Item/Db_Item/D_Item/AbyssCrystalCore.asset) | 深森の魔晶核・Rare | 森の深部で稀に見つかる、魔力を蓄えた晶核。 | 暗い紫の晶面を割り、中心に青い内部面を露出させる。[深森の魔晶核.aseprite](深森の魔晶核.aseprite) |
| 118・[SpiritSilverIngot.asset](../../Databases/Dbs_Item/Db_Item/D_Item/SpiritSilverIngot.asset) | 霊銀樹の凝晶・Rare | 霊銀樹の樹液が結晶化した、希少な鍛冶素材。 | 樹液が流れた向きを、根元でつながる銀青色の結晶稜で表す。[霊銀樹の凝晶.aseprite](霊銀樹の凝晶.aseprite) |
| 119・[AzureOrichalcum.asset](../../Databases/Dbs_Item/Db_Item/D_Item/AzureOrichalcum.asset) | 千年樹の心材・Epic | 千年を越える古木の中心部から採れる、強靭な木材。 | 角のある厚い割り材。扇状の年輪と赤褐色の芯を木口から長手へつなぐ。[千年樹の心材.aseprite](千年樹の心材.aseprite) |
| 120・[ElderDragonHeart.asset](../../Databases/Dbs_Item/Db_Item/D_Item/ElderDragonHeart.asset) | マタンゴの王胞子核・Epic | 森のボス、マタンゴに由来する強力な胞子核。 | 菌質の層が重なり、露出した内側に橙色の胞子が集まる。[マタンゴの王胞子核.aseprite](マタンゴの王胞子核.aseprite) |
| 121・[DivineStarIron.asset](../../Databases/Dbs_Item/Db_Item/D_Item/DivineStarIron.asset) | 世界樹の原初核・Legendary | 森の伝承に語られる世界樹。その始まりの力を宿す核。 | 枝分かれする根が明るい種を包む。根・種・外形に始まりの意匠を集約する。[世界樹の原初核.aseprite](世界樹の原初核.aseprite) |
| 150・[Crystal.asset](../../Databases/Dbs_Item/Db_Item/D_Item/Crystal.asset) | クリスタル・Common | 粗い魔力を帯びた小さな結晶。エンチャント素材として使われる。 | 小さな粗い結晶群。[クリスタル.aseprite](クリスタル.aseprite) |
| 151・[Crystal_Attack.asset](../../Databases/Dbs_Item/Db_Item/D_Item/Crystal_Attack.asset) | 攻撃クリスタル・Common | エンチャント時に攻撃系スキルが選ばれやすくなる素材。 | 縦長の尖った主稜。[攻撃クリスタル.aseprite](攻撃クリスタル.aseprite) |
| 156・[Crystal_Critical.asset](../../Databases/Dbs_Item/Db_Item/D_Item/Crystal_Critical.asset) | 会心クリスタル・Common | エンチャント時に会心系スキルが選ばれやすくなる素材。 | 角が張るひし形の面。[会心クリスタル.aseprite](会心クリスタル.aseprite) |
| 153・[Crystal_Defense.asset](../../Databases/Dbs_Item/Db_Item/D_Item/Crystal_Defense.asset) | 防御クリスタル・Common | エンチャント時に防御系スキルが選ばれやすくなる素材。 | 低く幅のある面。[防御クリスタル.aseprite](防御クリスタル.aseprite) |
| 152・[Crystal_Magic.asset](../../Databases/Dbs_Item/Db_Item/D_Item/Crystal_Magic.asset) | 魔力クリスタル・Common | エンチャント時に魔力系スキルが選ばれやすくなる素材。 | 高さと向きの異なる二つの結晶面。[魔力クリスタル.aseprite](魔力クリスタル.aseprite) |
| 154・[Crystal_MagicDefense.asset](../../Databases/Dbs_Item/Db_Item/D_Item/Crystal_MagicDefense.asset) | 魔法防御クリスタル・Common | エンチャント時に魔法防御系スキルが選ばれやすくなる素材。 | 広く分かれた稜と暗い接合部。[魔法防御クリスタル.aseprite](魔法防御クリスタル.aseprite) |
| 155・[Crystal_Speed.asset](../../Databases/Dbs_Item/Db_Item/D_Item/Crystal_Speed.asset) | 速度クリスタル・Common | エンチャント時に速度系スキルが選ばれやすくなる素材。 | 一方向に伸びる細長い稜。[速度クリスタル.aseprite](速度クリスタル.aseprite) |

### 全28点の検証記録

全28点のAseprite編集元を開いて確認した。64×64 px・1フレーム・透明背景で、夜光鉱のみEffectを含む6レイヤー、それ以外は5レイヤー。現存する透過PNG13点は、保存されたAsepriteの合成と全画素が一致した。正式な参照先は編集元とする。

- [高レアリティ6種の修正比較](Preview/高レアリティ素材6種_修正比較_Preview.png)
- [森露草の束の修正比較](Preview/森露草の束_修正比較_Preview.png)
- [強化結晶7種の比較](Preview/強化結晶7種_試作_Preview.png)
- [夜光鉱の発光比較](Preview/夜光鉱_Effect比較_Preview.png)

### 初回6点の実測と画風の照合

保存済みのAsepriteを開き、1フレーム目の合成を測定した。6点とも64×64 px・1フレーム・Base、Material、Shadow、Detail、Highlightの5レイヤー。全色が共通23色内で、アルファ値は0または255。同名の透過PNGと全画素が一致した。余白はキャンバス端から絵までの透明ピクセル数。

| 素材 | 不透明範囲（幅×高さ） | 余白（左／上／右／下） | 不透明ピクセル数 | 使用色 |
|---|---|---|---:|---:|
| 木の棒 | 52×50 px | 7／8／5／6 px | 837 | 5 |
| 石 | 51×39 px | 7／14／6／11 px | 1,423 | 5 |
| 鉄 | 55×32 px | 5／18／4／14 px | 1,204 | 7 |
| 森の赤銅鉱 | 51×39 px | 6／13／7／12 px | 1,470 | 9 |
| 翠晶石 | 51×50 px | 7／7／6／7 px | 1,562 | 6 |
| 古森の琥珀塊 | 45×45 px | 10／10／9／9 px | 1,427 | 7 |

[木の棒・石・鉄の修正比較](Preview/木の棒・石・鉄_修正比較_Preview.png) と [森の赤銅鉱・翠晶石・古森の琥珀塊の比較](Preview/アイテム素材3種_試作_Preview.png) を原寸と32 px相当で確認。石と赤銅鉱は外接寸法が同じでも、割れ面と鉱脈で判別できる。棒は長い軸、鉄は角と厚み、翠晶石は三つの尖端、琥珀は滴形と明るい内部が目印になる。

武器は [鉄の剣](../../Resources/Im_Equipment/Common/鉄の剣.aseprite)、[精鋼の片手剣](../../Resources/Im_Equipment/Uncommon/精鋼の片手剣.aseprite)、[月銀の片手剣](../../Resources/Im_Equipment/Rare/月銀の片手剣_試作.aseprite)、[霜脈結晶の片手剣](../../Resources/Im_Equipment/Epic/霜脈結晶の片手剣_試作.aseprite)、[蝕月の誓剣](../../Resources/Im_Equipment/Legendary/蝕月の誓剣_試作.aseprite) の編集元で照合した。左上の明面、段差のある輪郭、青灰色の金属面と鋭い反射、結晶を面ごとに描き分ける技法が共通する。基準素材「鉄の剣」には独自の6色があり、共通色では近い色相と明度差を使う。

アイテム6点の不透明面積はキャンバスの約20〜38%、比較した片手剣5点は約11〜13%。この面積差には岩やインゴットと細長い剣の外形が反映される。描画密度は面のまとまり、輪郭の1 px段差、ハイライトや細部の大きさを見て揃える。
