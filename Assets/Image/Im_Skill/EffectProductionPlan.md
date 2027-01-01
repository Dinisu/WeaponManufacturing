# 魔法・エフェクト制作計画　Ver.1.0 Draft

[描画基準](EffectStyleGuide.md) ｜ [再生設計](EffectAnimationPlan.md) ｜ [FX01・02比較](Preview/FX_Magic_Fire_Projectile_01_Physical_Hit_01_review.png)

**判定単位**　1つの独立した表示用途を1件とし、同じ絵の反転や使い回しは増やさない。既存画面に対する提案は **9件**。新規静止画6点（正式採用6、確認待ち0、未制作0）と既存素材を動かす3件。第1〜3節は確認した事実、第4節以降は制作案と実測を区別して記載。

## 1. スキル台帳と参照上の注意

[型定義](../../Databases/S_Db_Script/D_Sk_StatusData.cs) に対応する原本33件。攻撃魔法3件と装備付与30件。名前の異なるリストへの再登録は重複集計しない。魔法専用の別IDは見当たらない。**32件はid=0**。1件は101。スキルと敵は別のID空間。対応付けは原本リンクと .meta のGUIDを使う。全件 Effect は未設定、efficacy2 と criticalRate は0。スキル固有Lv、攻撃回数、状態異常の直接指定は確認できない。

[All Skill List](../../Databases/Dbs_Skill/All%20Skill%20List.asset) の3リストを照合した。

- [Enchant](../../Databases/Dbs_Skill/Db_Skill/Enchant_Sk_List.asset) は30参照。[Maincharacter](../../Databases/Dbs_Skill/Db_Skill/Maincharacter_Sk_List.asset) はマジックミサイル1参照。
- [検索用](../../Databases/Dbs_Skill/Db_Skill/For%20search_Skill.asset) の10参照のうち1件はストーンバレット。9件はAssets内でGUIDを解決できず、9魔法とは数えない。ファイアーボールはシーンのボタンから直接参照。

### 攻撃3件

|原本・id|属性 / 種別 / 対象|レア度|係数 / 速度 / MP / duration|使用経路・関連FX|
|---|---|---|---|---|
|[ファイアーボール](../../Databases/Dbs_Skill/Db_Skill/D_Skill/Fireball.asset) 0|Fire / Attack / 単敵|Uncommon|1.5 / 300 / 0 / 5|プレイヤー、魔法ボタン、FX01→04|
|[マジックミサイル](../../Databases/Dbs_Skill/Db_Skill/D_Skill/Magic%20Missile.asset) 0|None / Attack / 単敵|Common|0.3 / 100 / 0 / 0|プレイヤー、Space、FX03→04|
|[ストーンバレット](../../Databases/Dbs_Skill/Db_Skill/D_Skill/StoneBullet.asset) 101|Soil / Attack / 生値3|項目なし|1.5 / 項目なし / 10 / 0|使用者・発射・着弾経路未確認、保留|

上からGUID `17f064e37b5694e4c9cdff391b01c8f2`、`301fb76ea3c5c3a42b25708267c396c6`、`ed905cc022a8f4447a5c816c1015faf7`。
前2件の説明2欄は空。Icon・DataIcon・B_Icon・SoundEffects は未設定。最後の1件は「石を魔法で飛ばす」「種類：アタック／魔法：中ダメージ／属性：土」。旧項目を含み、対象3は現在の列挙0〜2の範囲外。DataIcon・B_Icon・SoundEffects の参照先も未解決。土弾を描く前に対象、速度、利用経路の確定が必要。

### 装備付与30件

すべてid=0、None、Buff。skillRangeの生値1は単敵だが、実際の使用先は装備。武器への付与を敵への攻撃として扱わない。ItemDescriptionは空、下表はEfficacyItemDescription。速度、MP、durationは0。アイコンと音の参照なし。FX08で共有し、30種の絵は作らない。

|原本|希少度 / 能力|係数|効果説明|GUID先頭|
|---|---|---:|---|---|
|[素朴な力の刻印](../../Databases/Dbs_Skill/Db_Skill/D_EnchantSkill/Enchant_Common_Attack.asset)|Common / Attack|1.1|刻印の力で、装備の攻撃力を元の値の1.1倍に高める。|0ef52d33|
|[微光の魔紋](../../Databases/Dbs_Skill/Db_Skill/D_EnchantSkill/Enchant_Common_Magic.asset)|Common / Magic|1.1|刻印の力で、装備の魔力を元の値の1.1倍に高める。|ecb92830|
|[堅守の印](../../Databases/Dbs_Skill/Db_Skill/D_EnchantSkill/Enchant_Common_Defense.asset)|Common / Defense|1.1|刻印の力で、装備の防御力を元の値の1.1倍に高める。|7be698c8|
|[魔除けの印](../../Databases/Dbs_Skill/Db_Skill/D_EnchantSkill/Enchant_Common_MagicDefense.asset)|Common / MagicDefense|1.1|刻印の力で、装備の魔法防御力を元の値の1.1倍に高める。|ed247c4e|
|[軽足の印](../../Databases/Dbs_Skill/Db_Skill/D_EnchantSkill/Enchant_Common_Speed.asset)|Common / Speed|1.1|刻印の力で、装備の速度を元の値の1.1倍に高める。|799ecdd4|
|[狙いの印](../../Databases/Dbs_Skill/Db_Skill/D_EnchantSkill/Enchant_Common_Critical.asset)|Common / Critical|1.1|刻印の力で、装備のクリティカル率を元の値の1.1倍に高める。|f593a8b3|
|[強撃の刻印](../../Databases/Dbs_Skill/Db_Skill/D_EnchantSkill/Enchant_Uncommon_Attack.asset)|Uncommon / Attack|1.2|刻印に秘められた力が、装備の攻撃力を元の値の1.2倍に高める。|7a5294de|
|[魔力の刻印](../../Databases/Dbs_Skill/Db_Skill/D_EnchantSkill/Enchant_Uncommon_Magic.asset)|Uncommon / Magic|1.2|刻印に秘められた力が、装備の魔力を元の値の1.2倍に高める。|cb9f7e3c|
|[岩肌の刻印](../../Databases/Dbs_Skill/Db_Skill/D_EnchantSkill/Enchant_Uncommon_Defense.asset)|Uncommon / Defense|1.2|刻印に秘められた力が、装備の防御力を元の値の1.2倍に高める。|c9ce1cfe|
|[霊護の刻印](../../Databases/Dbs_Skill/Db_Skill/D_EnchantSkill/Enchant_Uncommon_MagicDefense.asset)|Uncommon / MagicDefense|1.2|刻印に秘められた力が、装備の魔法防御力を元の値の1.2倍に高める。|cb0694d3|
|[俊足の刻印](../../Databases/Dbs_Skill/Db_Skill/D_EnchantSkill/Enchant_Uncommon_Speed.asset)|Uncommon / Speed|1.2|刻印に秘められた力が、装備の速度を元の値の1.2倍に高める。|da7cf10d|
|[会心の刻印](../../Databases/Dbs_Skill/Db_Skill/D_EnchantSkill/Enchant_Uncommon_Critical.asset)|Uncommon / Critical|1.2|刻印に秘められた力が、装備のクリティカル率を元の値の1.2倍に高める。|1a344c67|
|[猛攻のルーン](../../Databases/Dbs_Skill/Db_Skill/D_EnchantSkill/Enchant_Rare_Attack.asset)|Rare / Attack|1.6|ルーンの魔力で、装備の攻撃力を元の値の1.6倍に高める。|bac014b0|
|[魔導のルーン](../../Databases/Dbs_Skill/Db_Skill/D_EnchantSkill/Enchant_Rare_Magic.asset)|Rare / Magic|1.6|ルーンの魔力で、装備の魔力を元の値の1.6倍に高める。|b2b21811|
|[堅牢のルーン](../../Databases/Dbs_Skill/Db_Skill/D_EnchantSkill/Enchant_Rare_Defense.asset)|Rare / Defense|1.6|ルーンの魔力で、装備の防御力を元の値の1.6倍に高める。|842c8e75|
|[魔障のルーン](../../Databases/Dbs_Skill/Db_Skill/D_EnchantSkill/Enchant_Rare_MagicDefense.asset)|Rare / MagicDefense|1.6|ルーンの魔力で、装備の魔法防御力を元の値の1.6倍に高める。|98f4c686|
|[疾駆のルーン](../../Databases/Dbs_Skill/Db_Skill/D_EnchantSkill/Enchant_Rare_Speed.asset)|Rare / Speed|1.6|ルーンの魔力で、装備の速度を元の値の1.6倍に高める。|3aa0ea22|
|[必殺のルーン](../../Databases/Dbs_Skill/Db_Skill/D_EnchantSkill/Enchant_Rare_Critical.asset)|Rare / Critical|1.6|ルーンの魔力で、装備のクリティカル率を元の値の1.6倍に高める。|a5cfba40|
|[豪腕の紋章](../../Databases/Dbs_Skill/Db_Skill/D_EnchantSkill/Enchant_Epic_Attack.asset)|Epic / Attack|2.0|紋章に宿る強大な力が、装備の攻撃力を元の値の2.0倍に高める。|97bf067e|
|[星詠みの紋章](../../Databases/Dbs_Skill/Db_Skill/D_EnchantSkill/Enchant_Epic_Magic.asset)|Epic / Magic|2.0|紋章に宿る強大な力が、装備の魔力を元の値の2.0倍に高める。|c753b795|
|[不壊の紋章](../../Databases/Dbs_Skill/Db_Skill/D_EnchantSkill/Enchant_Epic_Defense.asset)|Epic / Defense|2.0|紋章に宿る強大な力が、装備の防御力を元の値の2.0倍に高める。|2293d2d3|
|[霊壁の紋章](../../Databases/Dbs_Skill/Db_Skill/D_EnchantSkill/Enchant_Epic_MagicDefense.asset)|Epic / MagicDefense|2.0|紋章に宿る強大な力が、装備の魔法防御力を元の値の2.0倍に高める。|57fb3a95|
|[神速の紋章](../../Databases/Dbs_Skill/Db_Skill/D_EnchantSkill/Enchant_Epic_Speed.asset)|Epic / Speed|2.0|紋章に宿る強大な力が、装備の速度を元の値の2.0倍に高める。|2d7624b2|
|[会心極意の紋章](../../Databases/Dbs_Skill/Db_Skill/D_EnchantSkill/Enchant_Epic_Critical.asset)|Epic / Critical|2.0|紋章に宿る強大な力が、装備のクリティカル率を元の値の2.0倍に高める。|f403bd18|
|[覇王の闘気](../../Databases/Dbs_Skill/Db_Skill/D_EnchantSkill/Enchant_Legendary_Attack.asset)|Legendary / Attack|3.0|伝説の加護により、装備の攻撃力を元の値の3.0倍に高める。|8583a31c|
|[神秘の魔力](../../Databases/Dbs_Skill/Db_Skill/D_EnchantSkill/Enchant_Legendary_Magic.asset)|Legendary / Magic|3.0|伝説の加護により、装備の魔力を元の値の3.0倍に高める。|a56012ac|
|[不滅の守護](../../Databases/Dbs_Skill/Db_Skill/D_EnchantSkill/Enchant_Legendary_Defense.asset)|Legendary / Defense|3.0|伝説の加護により、装備の防御力を元の値の3.0倍に高める。|057c31e7|
|[天盾の加護](../../Databases/Dbs_Skill/Db_Skill/D_EnchantSkill/Enchant_Legendary_MagicDefense.asset)|Legendary / MagicDefense|3.0|伝説の加護により、装備の魔法防御力を元の値の3.0倍に高める。|2908ca62|
|[迅雷の加護](../../Databases/Dbs_Skill/Db_Skill/D_EnchantSkill/Enchant_Legendary_Speed.asset)|Legendary / Speed|3.0|伝説の加護により、装備の速度を元の値の3.0倍に高める。|bec799e2|
|[運命を貫く一撃](../../Databases/Dbs_Skill/Db_Skill/D_EnchantSkill/Enchant_Legendary_Critical.asset)|Legendary / Critical|3.0|伝説の加護により、装備のクリティカル率を元の値の3.0倍に高める。|34fb4ce6|

## 2. 戦闘シーンと発動経路

[SampleScene](../../Scenes/SampleScene.unity) のCanvas/Battle Manager。数値は既存1920×1080キャプチャ基準の左上原点。現在の[敵寸法と判定](../Im_Characters/Enemy/MonsterProductionPlan.md)を優先。敵集合Eは101ゴブリン、102バット、103森狼、104苔角獣、105古森の樹守り、106ボスマタンゴ。個別の敵発射魔法は未確認。

- **M** [BattleManager](../../Menu/Battle/Battle%20Manager.cs) の Update がSpaceで既定魔法を選ぶ。playerのSkillList先頭が使えない場合はシーン指定のマジックミサイル。[MagicButton.UseMagic](../../Menu/Battle/Magic%20Button.cs) はファイアーボールを指定。TryCastMagic は戦闘中で原本・Prefab・発射点が有効な場合に生成。発射音あり。強魔法は成功時に5秒の再使用待ち。既存のfillAmountを流用。durationは弾の寿命に使わない。
- [Player](../../Prefab/Player.prefab) のMagicSpawnPointはプレイヤー中心から右50、Y差0。画面上の目安は(310,708)。[Magic](../../Prefab/Magic.prefab) は100×100、中央Pivot、Scale 1、白いSimple Image、PreserveAspect無効でSpriteとMaterial未指定。発射時に親Imageを非表示にし、魔法別の子Imageを元の縦横比で追加する。
- [MagicUI](../../Menu/Battle/Magic%20UI.cs) はSpeed×経過秒で右進。矩形重複またはTriggerで最初の有効敵に1回。isResolvedで二重命中を防ぎ、HitEnemyでプレイヤーと装備の合計魔力×係数を整数丸め。強魔法の命中音あり。命中または画面外で破棄。MP消費分岐なし。低魔力では丸めで0もあり得る。
- **P** [BattleUI](../../Menu/Battle/Battle%20UI.cs) の[Weapon](../../Prefab/Weapon.prefab) は100角。速度500、Speedに応じた間隔1.2/0.6/0.2秒。武器画像を移動し、接触でApplyEnemyDamageにWeaponUsed.Attackを渡す。戻りは0.2秒。斬・突・打の個別分岐やクリティカル専用判定は未確認。
- **E** [EnemyBehavior](../../Menu/Battle/Enemy%20Behavior.cs) と[Enemy](../../Prefab/Enemy.prefab) はプレイヤーとの重複で初回と以降1秒間隔にApplyPlayerDamage（最小1）。HP枯渇時はDie、Random_drop、撃破処理と破棄。ドロップ時に[DropText](../../Prefab/DropText.prefab)を表示し3秒後に破棄。[DamagePopup](../../Menu/Battle/DamagePopup.cs) はDOTweenで60上昇し0.5秒でフェード。プレイヤー死亡時ResetBattleで武器・敵などをリセット、1秒待機。
- 調査したシーンと該当Prefabの表示はUI Image中心。武器のDOTween移動や既存文字演出がある。専用FX管理クラス、該当のSpriteRenderer・Animator/Clip・ParticleSystem・専用Shaderによる魔法再生経路は確認できない。ActiveBuff等の型だけでは時間制の演出を採択しない。

## 3. 工房・非戦闘の調査

- **K** [BlacksmithGameManager](../../Menu/Blacksmith/Blacksmith%20GameManager.cs) はJudgeCoroutineでSuccess / Great / それ以外を文字、色、音で返しゲージを0.3秒停止。FinishForgingで素材無効なら中断。素材と得点からレア度を計算し、属性は素材から選択。CreateWeapon、CommitForging後に完了音とShowFinishedProduct。既存DataIconとレア度文字色を3秒表示。失敗専用の破砕、炉の常時炎、未設置の金床は対象外。
- **N** [EnchantmentManager](../../Menu/Enchantment/Enchantment%20Manager.cs) のEnchantは武器と素材3個、最大3付与。希少度・能力の抽選、スキル追加、RecalculateEnchantedStats、結果通知、ConsumeSelection。武器の防御系は選択制約あり。入力不備・上限の通知は3秒。抽選による失敗や属性を付与する処理は未確認。SelectedWeaponは中央基準(-350,-123)、Pivot中央、100角。画面中心(960,540)から換算した枠中心は(610,663)。選択物の破棄後も残る結果UIを使う。
- ConfirmTradeの数量・音、SelectWarehouseEquipmentの枠・音、MenuManagerの画面切替、開始・敵出現・終了時の既存表示は維持。アイテム能動使用、戦闘回復、状態異常、レベルアップ専用の再生条件は未確認。特殊遷移、環境粒子、レア度別の別絵はC候補に留め、制作数に含めない。

## 4. 採択一覧

M/P/E/K/Nは上記のスクリプトと原本を参照。M火・M無は表の攻撃スキルid=0を原本で区別。属性「共通」は固定属性を持たない演出。空欄相当の「—」は非該当。**FX01〜04・FX06・FX08は静止画承認済み。既存素材を使う他3件は設計済み。採用6点の静止画をUnityに実装。検証結果は第7節。**

|ID / 優先度|名称・分類 / 構成|参照・使用者 → 表示対象 / 条件|属性|新規絵 / 難度 / 状態|
|---|---|---|---|---|
|FX01 S|火球 Magic / Projectile＋短いTrail|戦闘 M火、サファイア → E、発射成功|火|要 / 中 / 静止画承認済み・実装完了|
|FX02 S|物理ヒット Physical / Impact|戦闘 P 全攻撃武器→E、E全6体→サファイア、物理接触確定|共通|要 / 中 / 静止画承認済み・実装完了|
|FX03 S|マジックミサイル Magic / Projectile|戦闘 M無、サファイア → E、発射成功|無|要 / 低 / 静止画承認済み・実装完了|
|FX04 A|魔法共通着弾 Magic / Impact→Dissolve|戦闘 M火・M無 → E、HitEnemy解決時|火・無共用|要 / 中 / 静止画承認済み・実装完了|
|FX05 A|敵退場 Other / Dissolve|戦闘 E全6体、Die確定時の敵Visual|共通|不要 / 低 / 設計済み|
|FX06 A|鍛造火花 Blacksmith / Impact→Burst|鍛冶 K ルビー、全製造武器、成功以上の判定点|共通|要 / 中 / 静止画承認済み・実装完了|
|FX07 A|武器完成 Blacksmith / Release|鍛冶 K ルビー、製造確定時の全完成武器カード|装備依存|不要 / 低 / 設計済み|
|FX08 A|付与完了 Enchant / Release|付与 N エメラルド、上記30原本の該当付与が成功した選択武器枠|無|要 / 中 / 静止画承認済み・実装完了|
|FX09 B|ドロップ通知 Reward / 上昇|戦闘 E全6体、獲得時のShowDropText|共通|不要 / 低 / 設計済み|

Sは3件すべて新規。Aは5件中3件新規。Bは1件中0件新規。Cは0件。計9件。既存音声・UIの基礎動作は加算しない。

## 5. 静止画仕様と保存先

`Assets/Image/Im_Skill/` 直下、基底名に `.aseprite` と `.png` を付ける。確認画像のみPreview/。画素は左上起点、Pivotは境界座標→Unity左下正規化。範囲は不透明部の幅×高さ、表示は同範囲の2倍。FX01〜04・FX06・FX08の素材寸法は実測、表示はUnityの基準解像度で確認。

|ID・基底名|意匠・色|キャンバス / 範囲 / 表示|Pivot / 正規化|方向・再生|
|---|---|---|---|---|
|FX01 [FX_Magic_Fire_Projectile_01](FX_Magic_Fire_Projectile_01.aseprite) [PNG](FX_Magic_Fire_Projectile_01.png)|巻く白熱芯と千切れる炎。基準F|56×32 / 54×28 / 108×56|39,16 / .69643,.5|右進、静止絵移動|
|FX02 [FX_Physical_Hit_01](FX_Physical_Hit_01.aseprite) [PNG](FX_Physical_Hit_01.png)|鋼片と金の飛沫。基準H|32×32 / 28×27 / 56×54|16,16 / .5,.5|被弾時に反転、200msで消去|
|FX03 [FX_Magic_None_Projectile_01](FX_Magic_None_Projectile_01.aseprite) [PNG](FX_Magic_None_Projectile_01.png)|細く抜ける二筋の青白い弾。基準M|40×16 / 36×12 / 72×24|30,8 / .75,.5|右進、静止絵移動|
|FX04 [FX_Magic_Impact_01](FX_Magic_Impact_01.aseprite) [PNG](FX_Magic_Impact_01.png)|前方へ開く弧と白い接触光。基準I。両魔法で同じ絵を使用|32×32 / 28×26 / 56×52|16,16 / .5,.5|単体用、200msで消去|
|FX06 [FX_Blacksmith_Spark_01](FX_Blacksmith_Spark_01.aseprite) [PNG](FX_Blacksmith_Spark_01.png)|白い打点から左右上へ広がる金属火花。基準K|32×24 / 28×20 / 56×40|16,20 / .5,.16667|上方の扇、250msで消去|
|FX08 [FX_Enchant_Success_01](FX_Enchant_Success_01.aseprite) [PNG](FX_Enchant_Success_01.png)|陣から左右を上昇する光と上部の結晶。基準E|100×88 / 95×82 / 190×164|50,40 / .5,.54545|武器枠の背面で一度明滅|

再利用分は専用ファイル、固定キャンバスなし。FX05は敵Visualの表示色・可視矩形・2/3倍を引き継いで下中央固定。FX07は既存武器アイコンとレア度色、FX09は既存の取得文字色を維持。各UIの現在矩形を1倍とし中心を基点とする。具体的な時間と位置は[再生設計](EffectAnimationPlan.md)参照。

## 6. 素材制作時の検査記録（Unity実装前）

火球は発動できる属性魔法で、方向性と自発光を同時に確認できる。物理は攻防で共用でき、火の流れと異なる硬い面と破片を確認できる。各1案のみ。尾の点と鋼片の接続を各1回局所補修した。

|検査|FX01|FX02|FX03|FX04|FX06|FX08|
|---|---|---|---|---|---|---|
|Aseprite再読込|1フレーム、3層|1フレーム、3層|1フレーム、2層|1フレーム、3層|1フレーム、2層|1フレーム、3層|
|可視座標（両端含む）|(1,1)〜(54,28)|(2,1)〜(29,27)|(2,2)〜(37,13)|(2,3)〜(29,28)|(2,2)〜(29,21)|(3,2)〜(97,83)|
|不透明 / 透明画素|765 / 1027|242 / 782|183 / 457|231 / 793|149 / 619|1138 / 7662|
|合成色 / 半透明 / 8近傍孤立|5 / 0 / 0|5 / 0 / 0|5 / 0 / 0|3 / 0 / 0|3 / 0 / 0|5 / 0 / 0|
|再読込合成とPNGの相違|0画素|0画素|0画素|0画素|0画素|0画素|

[既存の森戦闘画面](../../../Previews/Monsters/Unity/01_Forest.png)に火球(840,708)、衝撃(564,744)を仮置き。原寸で進行方向と衝撃の中心が読め、6倍で火舌と破片の間に抜けを確認。白地では芯が溶け込むが赤い縁と鋼片が残り、黒地・森では明部が立つ。配置例では顔とHPを遮らない。2点は独立した例で、火球の着弾を物理ヒットとして扱わない。実機の高速移動、ダメージ数字との同時発生、ボス密集、解像度差は未検証。

[FX03と採用済み火球の比較](Preview/FX_Magic_None_Projectile_01_review.png)　発射条件はM無。横に細く尖る白芯と上下の光条で火球と区別。原寸、最近傍6倍、黒白2倍を目視し、白地では芯が薄く見えても青の外縁で方向を追える。森の同じ位置(840,708)に2倍で単独合成し、サファイアと敵の顔・HPとの余白を確認した。BodyとCoreは通常合成、不透明度100%。色は共通パレットのみ。移動・判定との一致はUnity実装時に確認する。

[FX04の共通着弾比較](Preview/FX_Magic_Impact_01_review.png)　FX01とFX03の白芯を継ぎ、右方に開く弧と飛散する光片で物理の鋼片と区別。色替えなし。代表形は再生案のF2で、ファイルは1コマ。6倍で光条と弧の境界を確認した。白背景では芯の明度差が小さいが青い弧が残る。森のキャプチャ上で各弾の基準点(529,708)と、弾を消してゴブリンの手前(564,720)に表示した着弾を別々に比較。2倍で敵の目、サファイア、HPバーを遮らない。座標は比較用で、実装時は命中点に追従して決める。

[FX06 鍛造火花の比較](Preview/FX_Blacksmith_Spark_01_review.png)　打点の白い芯と外へ飛ぶ火花を別層にし、高く跳ねる筋と横に短く散る粒を描き分けた。原寸、6倍、黒白背景、FX02・04との同倍率比較で確認。白地では白芯が薄くなり、橙の筋が残る。

**判定位置の確認**　[GaugeController](../../Menu/Blacksmith/GaugeController.cs) のPointerを停止し、[JudgeController](../../Menu/Blacksmith/JudgeController.cs) でGreat、Successの順に判定。[判定帯](../../Menu/Blacksmith/SuccessAreaController.cs)の幅と位置は毎回変わる。SampleSceneのBlacksmithMiniGameは中央基準(-525,238)。1920×1080換算でGauge中心(435,302)、幅500、高さ50、Pointerは10×50。ResultTextは中心(459.5,211.14)の200×50。

**表示案**　ゲージ上辺から2px内側、(435＋停止時のPointer相対X,279)にPivotを置く。[既存ゲージの画面抜粋](../Im_UI/Preview/P2_Unity表示確認_Preview.png)を鍛冶背景とルビーに重ね、成功(436,279)は2倍、大成功(503,279)は2.25倍で同じ画像を比較。判定文字は配置確認用の仮表示。両方とも文字枠・ルビーと重ならず、指針上端だけを意図的に覆う。2.25倍ではドット幅が不均一になるので基本は2倍。実機での可読性と音の同期は未確認。

[正式採用6点の比較](Preview/FX_Approved_6_review.png)　全点のキャンバス中心を揃え、6倍・2倍・原寸の各段で同倍率表示。寸法は透明余白を除く。6点の静止画はすべて正式採用。前回の[5点比較](Preview/FX_Approved_5_review.png)も保管。

[FX08 付与完了の比較](Preview/FX_Enchant_Success_01_review.png)　当初の結果カード強調案に代わり、付与成功を示す静止画を1枚追加。既存の陣・カード・武器は含まない。原寸、6倍、黒白2倍、[選択画面](../../../Previews/Characters/V3_1/Unity/03_Emerald.png)と[結果画面](../../../Previews/Characters/V3_1/Unity/04_Emerald_Result.png)に仮合成して確認。左は一覧の剣を選択枠に仮置き、右は成功文の配置例。表示左上(510,583)、描画域X516〜705・Y587〜750。武器枠に原寸5画素が入るため枠を前に描く。白地では白い芯が薄くなるが緑と金の輪郭が残る。上限通知や素材不足では出さない。実機の同期は未検証。

追加時はGUID→発動処理→既存IDとの共有可否→静止画→再生設計の順に確認する。状態は未調査→調査済み→設計済み→試作中→確認待ち↔修正中→静止画承認済み→アニメーション待ち→アニメーション完成→Unity実装待ち→実装完了。不要工程は飛ばす。

## 7. Unity組み込みと画面確認

[実画面の等倍抜粋](../../../Previews/Effects/Unity/FX_Unity_review.png) ｜ [共通表示処理](../../Menu/PixelEffect.cs) ｜ [再生仕様](EffectAnimationPlan.md)

**実装済み**　SampleScene の3管理クラスに承認PNGを直接割り当て。判定・ダメージ・再使用時間・抽選・素材消費のロジックは従来通り。入力を受けない子Imageと短命の表示専用Imageを使用。表示はCanvas基準2倍。

|対象|実際の表示と判定|1920×1080 キャプチャ|
|---|---|---|
|FX01・03|手の高さから右へ発射し、既存判定前端に先端が揃う。火球の尾は発射直後だけ腕と一部重なる。|[発射](../../../Previews/Effects/Unity/Launch.png)・[火球](../../../Previews/Effects/Unity/GoblinsFlight.png)・[ミサイル](../../../Previews/Effects/Unity/BatFlight.png)|
|FX04|初回接触で1回。各敵の表示矩形に収める。画面外では発生なし。|[ゴブリン](../../../Previews/Effects/Unity/GoblinsImpact.png)・[バット](../../../Previews/Effects/Unity/BatImpact.png)・[ボスマタンゴ](../../../Previews/Effects/Unity/MatangoBossImpact.png)|
|FX02|剣の命中と主人公のHP減少で各1回。被弾は左右反転。|[剣](../../../Previews/Effects/Unity/Weapon.png)・[被弾](../../../Previews/Effects/Unity/Player.png)|
|FX06|ゲージ上端から2px内側。成功以上で停止したポインターの横位置と一致。失敗時は出ない。|[成功](../../../Previews/Effects/Unity/Success.png)・[大成功](../../../Previews/Effects/Unity/Great.png)・[失敗](../../../Previews/Effects/Unity/Miss.png)|
|FX08|再計算後に1回。選択枠中心(610,663)の背面。武器の表示だけを短く残し、結果カードを遮らない。未選択時は出ない。|[付与成功](../../../Previews/Effects/Unity/Enchant.png)・[消灯後](../../../Previews/Effects/Unity/EnchantEnd.png)|

**検証条件**　Unity 6000.2.7f2 Editor の Play Mode。セーブ先を分離したコピーで敵・装備・判定位置・素材をテスト用に設定。敵は位置固定、ミサイルは飛行区間の一部を短縮し、接触は通常の判定で確認。画面切替時と表示時間経過後の消去も確認。Webビルド、異なる解像度、低FPSや多重攻撃の負荷は未検証。
