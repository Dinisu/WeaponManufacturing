using App.BaseSystem.DataStores.ScriptableObjects.Status;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class BattleManager : MonoBehaviour
{
    [Header("プレイヤーデータ")]
    [SerializeField] public D_Ch_StatusData statusData; // プレイヤーの基本ステータスデータ

    [Header("魔法関連")]
    [SerializeField] private Sprite fireProjectile;
    [SerializeField] private Sprite missileProjectile;
    [SerializeField] private Sprite magicImpact;
    [SerializeField] private Sprite physicalHit;
    [SerializeField] private D_Sk_StatusData magicMissile; // 使用する魔法データ
    [SerializeField] private Transform magicSpawnPoint; // 魔法生成位置

    [Header("生成プレハブ")]
    [SerializeField] private GameObject magicPrefab; // 魔法のプレハブ
    [SerializeField] private GameObject weaponPrefab; // 武器アイコン用プレハブ

    [Header("武器の生成位置")]
    [SerializeField] private Transform GenerationPosition1;
    [SerializeField] private Transform GenerationPosition2;
    [SerializeField] private Transform GenerationPosition3;
    [SerializeField] private Transform GenerationPosition4;

    [Header("ステージ管理")]
    [SerializeField] private bool enableStageTransition = false; // OFFでは従来の森を周回する
    [SerializeField] private List<BattleStageData> stageList = new(); // 先頭は森、以降は進行順
    [SerializeField] private BattleStageManager stageManager; // パネルと移行演出の管理
    private BattleStageData CurrentStage => stageManager != null ? stageManager.Current : null;
    public bool IsStageTransitioning => stageManager != null && stageManager.IsTransitioning;

    [Header("背景スクロール")]
    [SerializeField] private Transform[] backgroundPanels; // スクロールする背景パネル
    [SerializeField] private float backgroundScrollSpeed = 2f; // 背景スクロール速度
    [SerializeField] private float backgroundLoopWidth = 40f; // パネルループ幅

    [Header("地面スクロール")]
    [SerializeField] private Transform[] groundPanels; // スクロールする地面パネル
    [SerializeField] private float groundScrollSpeed = 2f; // 地面スクロール速度
    [SerializeField] private float groundLoopWidth = 40f; // 地面パネルループ幅

    [Header("敵接近時のスクロール停止")]
    [SerializeField] private float scrollStopDistance = 300f; // 敵がこの距離以内に入るとスクロールを停止

    [Header("敵出現")]
    [SerializeField] private float enemySpawnInterval = 3f; // 敵生成間隔
    [SerializeField] private float enemySpawnX = 12f; // 敵出現X座標（Canvas ルートのローカル座標）
    [SerializeField] private float enemySpawnY = 0f; // 敵出現Y座標（Canvas ルートのローカル座標）
    [SerializeField] private RectTransform enemyCanvasRoot; // 敵を配置する Canvas 内の親
    [SerializeField] private List<D_Ch_StatusData> latePhaseEnemyList = new List<D_Ch_StatusData>(); // 進捗50～100の通常敵リスト
    [SerializeField] private D_Ch_StatusData midBossData; // 進捗50ごとに出現する中ボスデータ
    [SerializeField] private D_Ch_StatusData bossData; // 進捗100ごとに出現するボスデータ

    [Header("敵出現")]
    [SerializeField] private GameObject DropTextList;
    [SerializeField] private GameObject DropText;

    [Header("進捗表示")]
    [SerializeField] private TextMeshProUGUI progressText; // 進捗表示用テキスト
    [SerializeField] private float progressPerSecond = 1f; // 1秒あたりの進捗量

    private Dss_It_StatusDataStores dss_It_StatusDataStores;
    private Dss_Eq_StatusDataStores dss_Eq_StatusDataStores;
    private Dss_Ch_StatusDataStores dss_Ch_StatusDataStores;

    private Db_It_StatusDataBase db_PlayerItem; // 所持アイテムDB
    private Db_Eq_StatusDataBase db_EquippedWeapon; // 所持装備DB
    private Db_Ch_StatusDataBase db_EnemyList; // 敵リストDB
    private HealthGauge playerHealthGauge; // プレイヤーの体力ゲージ。

    private float spawnTimer;
    private float progressDistance;
    private int nextMilestoneProgress = 50; // 次にボス戦を開始する進捗
    private int pendingMilestoneProgress; // 通常敵がいなくなるのを待っている進捗節目
    private int activeMilestoneProgress; // 現在戦闘中のボスの進捗節目
    private GameObject currentMilestoneEnemy; // 現在の中ボスまたはボス
    public bool isPlaying = true; // 戦闘中フラグ
    private bool stopScroll;

    private readonly List<GameObject> spawnedEnemies = new List<GameObject>();
    private readonly List<GameObject> spawnedWeapons = new List<GameObject>();

    private RuntimePlayerData runtimePlayer;

    private void Awake()
    {
        // 発表用のOFF設定では、画像・出現データを含めて既存設定をそのまま使う。
        if (enableStageTransition)
        {
            if (stageManager != null)
                stageManager.Initialize(stageList, backgroundPanels, groundPanels);
            else
                Debug.LogWarning("ステージ管理が未設定のため、従来の森を使用します。", this);
        }

        // DB ストアを検索して、各データベースを取得
        dss_It_StatusDataStores = FindAnyObjectByType<Dss_It_StatusDataStores>();
        dss_Eq_StatusDataStores = FindAnyObjectByType<Dss_Eq_StatusDataStores>();
        dss_Ch_StatusDataStores = FindAnyObjectByType<Dss_Ch_StatusDataStores>();

        db_PlayerItem = dss_It_StatusDataStores?.FindDatabaseWithName("Possessed_Item");
        db_EquippedWeapon = dss_Eq_StatusDataStores?.FindDatabaseWithName("Equipped weapon");
        db_EnemyList = dss_Ch_StatusDataStores?.FindDatabaseWithName("Enemy List");
        RemoveNullEquippedWeapons();

        Debug.Log($"weaponPrefab={(weaponPrefab == null ? "null" : "ok")}, db_EquippedWeapon={(db_EquippedWeapon == null ? "null" : "ok")}, items={db_EquippedWeapon?.ItemList?.Count}");

        if (statusData == null)
        {
            Debug.LogError("[BattleManager] statusData が設定されていません。");
            return;
        }

        // magicMissile が設定されていない場合は、プレイヤーのスキルリストから初期値を取得
        if (magicMissile == null)
        {
            magicMissile = GetDefaultMagic();
        }

        runtimePlayer = CreateRuntimePlayer();
        statusData.Hp = runtimePlayer.Hp;
        UpdatePlayerHealthGauge();

        // 装備中の武器を画面に生成
        SpawnEquippedWeapons();
        UpdateProgressText();
    }

    private void Update()
    {
        if (!isPlaying || runtimePlayer == null)
            return;

        // 演出中は進捗・敵生成・入力を止める。画面を再表示すると同じ位置から再開する。
        if (IsStageTransitioning)
        {
            if (stageManager.TickTransition(Time.deltaTime))
                UpdateBattleMusic();
            return;
        }

        // ボス戦中と節目の敵待機中は進捗を止め、通常時は背景と進捗を進める
        if (!stopScroll && pendingMilestoneProgress == 0 && activeMilestoneProgress == 0)
        {
            ScrollBackground();
            ScrollGround();
            float nextProgress = progressDistance + progressPerSecond * Time.deltaTime;
            if (nextProgress >= nextMilestoneProgress)
            {
                progressDistance = nextMilestoneProgress;
                pendingMilestoneProgress = nextMilestoneProgress;
                nextMilestoneProgress += 50;
                spawnTimer = 0f;
            }
            else
            {
                progressDistance = nextProgress;
            }
            GameManager.Instance?.Saves?.RecordProgress(progressDistance);
            UpdateProgressText();
        }

        // 節目では通常敵が画面からいなくなってから中ボスかボスを1体だけ生成
        if (pendingMilestoneProgress > 0)
        {
            TrySpawnMilestoneEnemy();
        }
        else if (activeMilestoneProgress == 0)
        {
            spawnTimer += Time.deltaTime;
            if (spawnTimer >= (CurrentStage?.enemySpawnInterval ?? enemySpawnInterval))
            {
                spawnTimer = 0f;
                SpawnEnemy();
            }
        }

        CheckEnemyPositions();
        UpdateScrollStopState();

        // Spaceキーで通常魔法を発射
        if (Keyboard.current?.spaceKey.wasPressedThisFrame == true)
        {
            CastMagic();
        }

        // プレイヤー HP が 0 なら戦闘をリセット
        if (runtimePlayer.Hp <= 0)
        {
            StartCoroutine(ResetBattle());
        }
    }

    /// <summary>
    /// プレイヤーのスキルリストから魔法データを取り出す
    /// </summary>
    private D_Sk_StatusData GetDefaultMagic()
    {
        if (statusData.SkillList != null && statusData.SkillList.ItemList != null && statusData.SkillList.ItemList.Count > 0)
        {
            return statusData.SkillList.ItemList[0];
        }
        return null;
    }

    /// <summary>
    /// 実行時プレイヤーデータを生成し、装備補正を反映する
    /// </summary>
    private RuntimePlayerData CreateRuntimePlayer()
    {
        var player = new RuntimePlayerData
        {
            MaxHp = statusData.MaxHp,
            Hp = statusData.Hp > 0 ? statusData.Hp : statusData.MaxHp,
            MaxMp = statusData.MaxMp,
            Mp = statusData.Mp > 0 ? statusData.Mp : statusData.MaxMp,
            Attack = statusData.Attack,
            Magic = statusData.Magic,
            Defense = statusData.Defense,
            MagicDefense = statusData.MagicDefense,
            Speed = statusData.Speed,
            CriticalRate = statusData.CriticalRate
        };

        ApplyEquipmentBonuses(player);
        player.Hp = Mathf.Clamp(player.Hp, 0, player.MaxHp);
        player.Mp = Mathf.Clamp(player.Mp, 0, player.MaxMp);

        return player;
    }

    /// <summary>
    /// 所持装備のステータスをプレイヤーに加算する
    /// </summary>
    private void ApplyEquipmentBonuses(RuntimePlayerData player)
    {
        if (db_EquippedWeapon == null || db_EquippedWeapon.ItemList == null)
            return;

        foreach (var equipment in db_EquippedWeapon.ItemList)
        {
            if (equipment == null)
                continue;

            player.MaxHp += equipment.MaxHp;
            player.MaxMp += equipment.MaxMp;
            player.Attack += equipment.Attack;
            player.Magic += equipment.Magic;
            player.Defense += equipment.Defense;
            player.MagicDefense += equipment.MagicDefense;
            player.Speed += equipment.Speed;
            player.CriticalRate += equipment.CriticalRate;
        }
    }

    /// <summary>プレイヤーと装備中装備を合算した魔力を取得する。</summary>
    public int GetTotalMagicPower()
    {
        int totalMagic = statusData != null ? statusData.Magic : 0;
        if (db_EquippedWeapon?.ItemList == null)
            return totalMagic;

        // 装備変更後も最新の武器魔力を魔法攻撃へ反映する
        foreach (var equipment in db_EquippedWeapon.ItemList)
        {
            if (equipment != null)
                totalMagic += equipment.Magic;
        }

        return totalMagic;
    }

    /// <summary>装備データベースに残った空参照を取り除き、空き枠を正しく数える。</summary>
    private void RemoveNullEquippedWeapons()
    {
        if (db_EquippedWeapon?.ItemList != null)
        {
            db_EquippedWeapon.ItemList.RemoveAll(equipment => equipment == null);
        }
    }

    /// <summary>
    /// 武器プレハブを4つまで生成し、装備データを BattleUI にセットする
    /// </summary>
    private void SpawnEquippedWeapons()
    {
        if (weaponPrefab == null || db_EquippedWeapon == null || db_EquippedWeapon.ItemList == null)
            return;

        var spawnPoints = new[] { GenerationPosition1, GenerationPosition2, GenerationPosition3, GenerationPosition4 };
        int index = 0;

        foreach (var equipment in db_EquippedWeapon.ItemList)
        {
            if (equipment == null)
                continue;

            while (index < spawnPoints.Length && spawnPoints[index] == null)
            {
                Debug.LogWarning($"[BattleManager] GenerationPosition{index + 1} が未設定です。次の位置を探します。");
                index++;
            }

            if (index >= spawnPoints.Length)
            {
                Debug.LogWarning("[BattleManager] 空きの武器生成位置がありません。生成を中止します。");
                break;
            }

            var spawnPoint = spawnPoints[index];
            var weapon = Instantiate(weaponPrefab, spawnPoint);
            if (weapon != null)
            {
                weapon.transform.localPosition = Vector3.zero;
            }

            var battleUI = weapon.GetComponent<BattleUI>();
            if (battleUI != null)
            {
                battleUI.WeaponUsed = equipment;
            }

            SetWeaponVisual(weapon, equipment.DataIcon);

            Debug.Log($"{equipment.Name}を生成しました。");
            spawnedWeapons.Add(weapon);
            index++;
        }
    }

    /// <summary>
    /// 背景を左へスクロールし、画面外になったパネルをループさせる
    /// </summary>
    private void ScrollBackground()
    {
        if (backgroundPanels == null || backgroundPanels.Length == 0)
            return;

        float speed = CurrentStage?.backgroundScrollSpeed ?? backgroundScrollSpeed;
        float width = CurrentStage?.backgroundLoopWidth ?? backgroundLoopWidth;
        foreach (var panel in backgroundPanels)
        {
            if (panel == null)
                continue;

            panel.position += Vector3.left * speed * Time.deltaTime;

            if (panel.position.x < -width)
            {
                panel.position += Vector3.right * width * backgroundPanels.Length;
            }
        }
    }

    /// <summary>
    /// 地面を左へスクロールし、画面外になったパネルをループさせる
    /// </summary>
    private void ScrollGround()
    {
        if (groundPanels == null || groundPanels.Length == 0)
            return;

        float speed = CurrentStage?.groundScrollSpeed ?? groundScrollSpeed;
        float width = CurrentStage?.groundLoopWidth ?? groundLoopWidth;
        foreach (var panel in groundPanels)
        {
            if (panel == null)
                continue;

            panel.position += Vector3.left * speed * Time.deltaTime;

            if (panel.position.x < -width)
            {
                panel.position += Vector3.right * width * groundPanels.Length;
            }
        }
    }

    /// <summary>
    /// 進捗テキストを更新
    /// </summary>
    private void UpdateProgressText()
    {
        if (progressText != null)
        {
            progressText.text = $"進捗: {progressDistance:F1}m";
        }
    }

    /// <summary>
    /// 生成済みの敵を画面外判定で削除する
    /// </summary>
    private void CheckEnemyPositions()
    {
        for (int i = spawnedEnemies.Count - 1; i >= 0; i--)
        {
            var enemy = spawnedEnemies[i];
            if (enemy == null)
            {
                spawnedEnemies.RemoveAt(i);
                continue;
            }

            if (enemy.transform.position.x < -enemySpawnX)
            {
                // ボスが画面外へ抜けた場合は撃破扱いにせず、同じ節目で再出現させる
                if (enemy == currentMilestoneEnemy)
                {
                    pendingMilestoneProgress = activeMilestoneProgress;
                    activeMilestoneProgress = 0;
                    currentMilestoneEnemy = null;
                }

                Destroy(enemy);
                spawnedEnemies.RemoveAt(i);
            }
        }
    }

    /// <summary>
    /// プレイヤーに近い敵がいる間、背景・地面スクロールと進捗を停止する
    /// </summary>
    private void UpdateScrollStopState()
    {
        var player = GameObject.FindWithTag("Player");
        if (player == null)
        {
            stopScroll = false;
            return;
        }

        stopScroll = false;
        foreach (var enemy in spawnedEnemies)
        {
            if (enemy == null)
                continue;

            // UI上の敵とプレイヤーの位置を同じ座標系で比較する
            Vector2 enemyPosition = enemy.transform.position;
            Vector2 playerPosition = player.transform.position;
            if (Vector2.Distance(enemyPosition, playerPosition) <= scrollStopDistance)
            {
                stopScroll = true;
                return;
            }
        }
    }


    /// <summary>
    /// 敵をランダムに生成する
    /// </summary>
    private void SpawnEnemy()
    {
        var enemyTemplate = GetRandomEnemyData();
        SpawnEnemy(enemyTemplate);
    }

    /// <summary>
    /// 指定されたデータを使って敵を生成する
    /// </summary>
    private GameObject SpawnEnemy(D_Ch_StatusData enemyTemplate)
    {
        if (enemyTemplate == null || enemyTemplate.Character == null)
            return null;

        int level = Mathf.Max(1, Mathf.FloorToInt(progressDistance / 10f) + 1);
        var runtimeEnemy = EnemyStatSettings(enemyTemplate, level);

        var spawnPosition = new Vector3(enemySpawnX, enemySpawnY, 0f);
        GameObject enemyObject;

        if (enemyCanvasRoot != null)
        {
            enemyObject = Instantiate(enemyTemplate.Character, enemyCanvasRoot);
            enemyObject.name = $"{enemyTemplate.Name}_Lv{level}";

            var rectTransform = enemyObject.GetComponent<RectTransform>();
            if (rectTransform != null)
            {
                rectTransform.localPosition = spawnPosition;
            }
            else
            {
                enemyObject.transform.localPosition = spawnPosition;
            }
        }
        else
        {
            Debug.LogWarning("[BattleManager] enemyCanvasRoot が設定されていません。Canvas ルートを割り当ててください。");
            enemyObject = Instantiate(enemyTemplate.Character, spawnPosition, Quaternion.identity);
            enemyObject.name = $"{enemyTemplate.Name}_Lv{level}";
        }

        var behavior = enemyObject.GetComponent<EnemyBehavior>();
        if (behavior != null)
        {
            behavior.EnemyData = runtimeEnemy;
        }

        SetEnemyVisual(enemyObject, runtimeEnemy);
        spawnedEnemies.Add(enemyObject);
        return enemyObject;
    }

    // 戦闘画面に戻る場合も、残っているボスに対応したBGMを選ぶ。
    public GameAudioManager.BattleTrack CurrentBattleTrack =>
        currentMilestoneEnemy == null || activeMilestoneProgress == 0
            ? GameAudioManager.BattleTrack.Forest
            : activeMilestoneProgress % 100 == 0
                ? GameAudioManager.BattleTrack.Boss
                : GameAudioManager.BattleTrack.MidBoss;

    // 未指定の曲はGameAudioManagerの既存の通常戦・中ボス・ボス曲に任せる。
    public AudioClip CurrentStageMusic => CurrentBattleTrack switch
    {
        GameAudioManager.BattleTrack.MidBoss => CurrentStage?.midBossBGM,
        GameAudioManager.BattleTrack.Boss => CurrentStage?.bossBGM,
        _ => CurrentStage?.stageBGM
    };

    private void UpdateBattleMusic()
    {
        GameManager.Instance?.Audio?.UpdateBattleTrack(CurrentBattleTrack, CurrentStageMusic);
    }

    /// <summary>
    /// 節目に到達した後、通常敵が残っていなければ中ボスまたはボスを出現させる
    /// </summary>
    private void TrySpawnMilestoneEnemy()
    {
        foreach (var enemy in spawnedEnemies)
        {
            if (enemy != null)
                return;
        }

        D_Ch_StatusData milestoneEnemy = pendingMilestoneProgress % 100 == 0
            ? CurrentStage?.bossData ?? bossData
            : CurrentStage?.midBossData ?? midBossData;
        if (milestoneEnemy == null || milestoneEnemy.Character == null)
        {
            Debug.LogError($"[BattleManager] 進捗{pendingMilestoneProgress}のボスデータまたはCharacterが設定されていません。");
            return;
        }

        currentMilestoneEnemy = SpawnEnemy(milestoneEnemy);
        if (currentMilestoneEnemy == null)
            return;

        activeMilestoneProgress = pendingMilestoneProgress;
        pendingMilestoneProgress = 0;
        UpdateBattleMusic();
    }

    /// <summary>
    /// ボス撃破を受け取り、次の進捗へ進める
    /// </summary>
    public void OnEnemyDefeated(EnemyBehavior defeatedEnemy)
    {
        if (defeatedEnemy == null || defeatedEnemy.gameObject != currentMilestoneEnemy)
            return;

        // 到達や画面外への退出では進めず、100mごとのボス撃破だけを受け付ける。
        bool clearedStage = activeMilestoneProgress > 0 && activeMilestoneProgress % 100 == 0;
        currentMilestoneEnemy = null;
        activeMilestoneProgress = 0;
        if (clearedStage && runtimePlayer.Hp > 0 && CurrentStage != null && stageManager.BeginTransition())
        {
            spawnTimer = 0f;
            stopScroll = false;
            // 撃破済みの敵に向かっていた魔法は次のステージへ持ち越さない。
            if (magicSpawnPoint != null)
            {
                foreach (var spell in magicSpawnPoint.GetComponentsInChildren<MagicUI>(true))
                {
                    spell.gameObject.SetActive(false);
                    Destroy(spell.gameObject);
                }
            }
            return;
        }
        UpdateBattleMusic();
    }

    /// <summary>
    /// 敵リストからランダムで1体取得する
    /// </summary>
    private D_Ch_StatusData GetRandomEnemyData()
    {
        bool useLatePhase = progressDistance % 100f >= 50f;
        // 新ステージの敵は共通DBへ追加せず、現在のステージ内からだけ選ぶ。
        if (CurrentStage != null)
        {
            var candidates = useLatePhase ? CurrentStage.latePhaseEnemyList : CurrentStage.earlyPhaseEnemyList;
            return candidates[Random.Range(0, candidates.Count)];
        }

        var databaseEnemyList = db_EnemyList?.ItemList;
        if (databaseEnemyList == null || databaseEnemyList.Count == 0)
            return null;

        var enemyList = new List<D_Ch_StatusData>();
        foreach (var enemy in databaseEnemyList)
        {
            if (enemy == null || enemy.Character == null)
                continue;

            // Enemy Listには全通常敵を登録し、後半リストで前半・後半の抽選対象を分ける
            bool isLatePhaseEnemy = latePhaseEnemyList.Contains(enemy);
            if (isLatePhaseEnemy == useLatePhase)
                enemyList.Add(enemy);
        }

        return enemyList.Count > 0 ? enemyList[Random.Range(0, enemyList.Count)] : null;
    }

    public void ShowEnemyHit(EnemyBehavior enemy, Vector3 origin, bool magic)
    {
        // 接触した高さを、浮遊・大型を含む実際の表示範囲に収める。
        var image = enemy.GetComponentInChildren<Image>();
        if (!image) return;

        var visual = image.rectTransform;
        Rect bounds = visual.rect;
        float y = Mathf.Clamp(visual.InverseTransformPoint(origin).y, bounds.yMin + 14f, bounds.yMax - 14f);
        Vector3 contact = visual.TransformPoint(new Vector3(bounds.xMin + 12f, y));
        PixelEffect.Flash(magic ? magicImpact : physicalHit, enemyCanvasRoot, contact, 0.2f);
    }

    /// <summary>敵の見た目をアイコンで設定できる場合にセットする。</summary>
    private void SetEnemyVisual(GameObject enemyObject, D_Ch_StatusData enemy)
    {
        var icon = enemy.DataIcon;
        if (enemyObject == null || icon == null)
            return;

        var spriteRenderer = enemyObject.GetComponent<SpriteRenderer>();
        if (spriteRenderer != null)
        {
            spriteRenderer.sprite = icon;
            return;
        }

        var image = enemyObject.GetComponentInChildren<Image>();
        if (image == null)
            return;

        image.type = Image.Type.Simple;
        image.preserveAspect = true;
        image.sprite = icon;

        // 接触・武器・魔法の判定には従来のルート矩形を使い、絵だけを拡大する。
        var visual = image.rectTransform;
        if (enemy.EnemyPixelScale <= 0 || visual == enemyObject.transform)
            return;

        var root = (RectTransform)enemyObject.transform;
        visual.sizeDelta = icon.rect.size * enemy.EnemyPixelScale;
        // 左へ進む大型敵は判定の前端と絵の左端を揃え、接触時のめり込みを防ぐ。
        float offsetX = Mathf.Max(0f, (visual.rect.width - root.rect.width) * 0.5f);
        visual.anchoredPosition = new Vector2(offsetX, enemy.EnemyGroundOffset);
        if (enemyObject.TryGetComponent<DamagePopup>(out var popup))
            popup.AlignAbove(visual, DropTextList != null ? DropTextList.transform as RectTransform : null);
    }

    /// <summary>
    /// 武器の見た目をアイコンで設定する
    /// </summary>
    private void SetWeaponVisual(GameObject weaponObject, Sprite icon)
    {
        if (weaponObject == null || icon == null)
            return;

        var spriteRenderer = weaponObject.GetComponent<SpriteRenderer>();
        if (spriteRenderer != null)
        {
            spriteRenderer.sprite = icon;
            return;
        }

        var image = weaponObject.GetComponent<Image>();
        if (image != null)
        {
            image.type = Image.Type.Simple;
            image.preserveAspect = true;
            image.sprite = icon;
        }
    }

    /// <summary>
    /// 左クリックで魔法を生成して飛ばす
    /// </summary>
    private void CastMagic()
    {
        TryCastMagic(magicMissile);
    }

    /// <summary>指定された魔法データを使って魔法プレハブを生成する。</summary>
    public bool TryCastMagic(D_Sk_StatusData spell, bool isPowerful = false)
    {
        if (!isPlaying || IsStageTransitioning || magicPrefab == null || spell == null || magicSpawnPoint == null)
            return false;

        var magicObject = Instantiate(
            magicPrefab,
            magicSpawnPoint.position,
            magicSpawnPoint.rotation,
            magicSpawnPoint);
        var magicUI = magicObject.GetComponent<MagicUI>();
        if (magicUI == null)
        {
            Destroy(magicObject);
            return false;
        }

        magicUI.ActivationSpell = spell;
        magicUI.IsPowerful = isPowerful;
        // 右の透明余白は火球が1px、ミサイルが2px。
        if (spell.SeeAttribute == D_Sk_StatusData.Attribute.Fire)
            magicUI.SetProjectile(fireProjectile, 1);
        else if (spell.SeeAttribute == D_Sk_StatusData.Attribute.None)
            magicUI.SetProjectile(missileProjectile, 2);
        // スキルに固有の発射音が設定されていれば優先する。
        GameManager.Instance?.Audio?.PlayEffect(GameAudioManager.Effect.MagicCast, spell.SoundEffects);
        return true;
    }

    /// <summary>
    /// プレイヤーが倒れたときに敵と武器を一掃してリセットする
    /// </summary>
    private IEnumerator ResetBattle()
    {
        isPlaying = false;
        stopScroll = true;

        ClearSpawnedEnemies();
        ClearSpawnedWeapons();
        RemoveNullEquippedWeapons();

        progressDistance = 0f;
        spawnTimer = 0f;
        nextMilestoneProgress = 50;
        pendingMilestoneProgress = 0;
        activeMilestoneProgress = 0;
        currentMilestoneEnemy = null;
        stageManager?.ResetToForest();
        UpdateBattleMusic();
        UpdateProgressText();

        yield return new WaitForSeconds(1f);

        runtimePlayer = CreateRuntimePlayer();
        statusData.Hp = runtimePlayer.Hp;
        UpdatePlayerHealthGauge();
        SpawnEquippedWeapons();

        stopScroll = false;
        isPlaying = true;
    }

    /// <summary>
    /// 生成済みの敵をすべて削除する
    /// </summary>
    private void ClearSpawnedEnemies()
    {
        for (int i = spawnedEnemies.Count - 1; i >= 0; i--)
        {
            if (spawnedEnemies[i] != null)
            {
                Destroy(spawnedEnemies[i]);
            }
        }
        spawnedEnemies.Clear();
    }

    /// <summary>
    /// 生成済みの武器をすべて削除する
    /// </summary>
    private void ClearSpawnedWeapons()
    {
        for (int i = spawnedWeapons.Count - 1; i >= 0; i--)
        {
            if (spawnedWeapons[i] != null)
            {
                Destroy(spawnedWeapons[i]);
            }
        }
        spawnedWeapons.Clear();
    }

    /// <summary>
    /// 現在装備中の武器に合わせて BattleManager の武器表示を更新する
    /// </summary>
    public void RefreshEquippedWeapons()
    {
        ClearSpawnedWeapons();
        SpawnEquippedWeapons();
    }

    /// <summary>
    /// 敵ステータスをテンプレートから生成し、レベルに応じて強化する
    /// </summary>
    private D_Ch_StatusData EnemyStatSettings(D_Ch_StatusData enemyData, int level)
    {
        var enemy = ScriptableObject.CreateInstance<D_Ch_StatusData>();
        enemy.Name = enemyData.Name;
        enemy.Id = enemyData.Id;
        enemy.Level = level;
        enemy.SeeAttribute = enemyData.SeeAttribute;
        enemy.DataIcon = enemyData.DataIcon;
        enemy.EnemyPixelScale = enemyData.EnemyPixelScale;
        enemy.EnemyGroundOffset = enemyData.EnemyGroundOffset;
        enemy.Event = enemyData.Event;
        enemy.Character = enemyData.Character;

        enemy.LevelStatus = new D_Ch_StatusData.LevelTable();
        if (enemyData.LevelStatus != null)
        {
            enemy.LevelStatus.MaxHpup = enemyData.LevelStatus.MaxHpup;
            enemy.LevelStatus.MaxMpup = enemyData.LevelStatus.MaxMpup;
            enemy.LevelStatus.Attackup = enemyData.LevelStatus.Attackup;
            enemy.LevelStatus.Magicup = enemyData.LevelStatus.Magicup;
            enemy.LevelStatus.Defenceup = enemyData.LevelStatus.Defenceup;
            enemy.LevelStatus.MagicDefenseup = enemyData.LevelStatus.MagicDefenseup;
            enemy.LevelStatus.Speedup = enemyData.LevelStatus.Speedup;
        }

        var baseHp = enemyData.MaxHp;
        var baseMp = enemyData.MaxMp;
        var baseAttack = enemyData.Attack;
        var baseMagic = enemyData.Magic;
        var baseDefense = enemyData.Defense;
        var baseMagicDefense = enemyData.MagicDefense;
        var baseSpeed = enemyData.Speed;

        var levelBonus = Mathf.Max(0, level - 1);
        enemy.MaxHp = baseHp + enemy.LevelStatus.MaxHpup * levelBonus;
        enemy.Hp = enemy.MaxHp;
        enemy.MaxMp = baseMp + enemy.LevelStatus.MaxMpup * levelBonus;
        enemy.Mp = enemy.MaxMp;
        enemy.Attack = baseAttack + enemy.LevelStatus.Attackup * levelBonus;
        enemy.Magic = baseMagic + enemy.LevelStatus.Magicup * levelBonus;
        enemy.Defense = baseDefense + enemy.LevelStatus.Defenceup * levelBonus;
        enemy.MagicDefense = baseMagicDefense + enemy.LevelStatus.MagicDefenseup * levelBonus;
        enemy.Speed = baseSpeed + enemy.LevelStatus.Speedup * levelBonus;

        enemy.CriticalRate = enemyData.CriticalRate;
        enemy.Accessories1 = enemyData.Accessories1;
        enemy.Accessories2 = enemyData.Accessories2;
        enemy.SkillList = enemyData.SkillList;
        enemy.ActiveBuffs = new List<ActiveBuff<D_Sk_StatusData>>(enemyData.ActiveBuffs ?? new List<ActiveBuff<D_Sk_StatusData>>());
        enemy.ActiveBuffs_It = new List<ActiveBuff<D_It_StatusData>>(enemyData.ActiveBuffs_It ?? new List<ActiveBuff<D_It_StatusData>>());
        enemy.DroppedItems = new List<D_Ch_StatusData.Droppedable>(enemyData.DroppedItems ?? new List<D_Ch_StatusData.Droppedable>());

        return enemy;
    }

    private class RuntimePlayerData
    {
        public int MaxHp;
        public int Hp;
        public int MaxMp;
        public int Mp;
        public int Attack;
        public int Magic;
        public int Defense;
        public int MagicDefense;
        public int Speed;
        public float CriticalRate;
    }

    /// <summary>
    /// 敵を倒した際などのランダムアイテムドロップ
    /// </summary>
    public bool Random_drop(D_It_StatusData dropItem, int rate)
    {
        if (dropItem == null) return false;
        if (db_PlayerItem == null) return false;

        int clampedRate = Mathf.Clamp(rate, 0, 100);
        bool isDropped = Random.Range(0, 100) < clampedRate;
        if (!isDropped) return false;

        D_It_StatusData existingItem = null;
        foreach (var owned in db_PlayerItem.ItemList)
        {
            if (owned == null) continue;
            // 同じ ID を持つ別種のクリスタルを混同しない。
            if (owned == dropItem || owned.name == dropItem.name)
            {
                existingItem = owned;
                break;
            }
        }

        if (existingItem != null)
        {
            existingItem.Number += 1;
            Debug.Log($"アイテムドロップ: {dropItem.Name} を追加 ({dropItem.Number}個目)");
        }
        else
        {
            if (dropItem.Number <= 0)
            {
                dropItem.Number = 1;
            }
            else
            {
                dropItem.Number += 1;
            }
            db_PlayerItem.ItemList.Add(dropItem);
            Debug.Log($"アイテムドロップ: {dropItem.Name} を新規入手 ({dropItem.Number}個)");
        }

        GameManager.Instance?.Saves?.MarkDirty();
        ShowDropText(dropItem.Name);
        GameManager.Instance?.Audio?.PlayEffect(GameAudioManager.Effect.Drop);
        return true;
    }

    /// <summary>入手したアイテム名を通知UIに表示し、数秒後に削除する。</summary>
    private void ShowDropText(string itemName)
    {
        if (DropTextList == null || DropText == null)
            return;

        GameObject dropTextObject = Instantiate(DropText, DropTextList.transform, false);
        TMP_Text text = dropTextObject.GetComponentInChildren<TMP_Text>(true);
        if (text == null)
        {
            Debug.LogWarning("[BattleManager] DropTextにTMP_Textが設定されていません。");
            Destroy(dropTextObject);
            return;
        }

        text.text = $"{itemName}を入手しました";
        Destroy(dropTextObject, 3f);
    }

    // プレイヤーにダメージを与える。EnemyBehavior から呼ばれる。
    public void ApplyPlayerDamage(int amount, GameObject damagedObject = null)
    {
        if (runtimePlayer == null)
            return;

        int previousHp = runtimePlayer.Hp;
        runtimePlayer.Hp = Mathf.Max(0, runtimePlayer.Hp - amount);
        if (runtimePlayer.Hp < previousHp)
        {
            GameManager.Instance?.Audio?.PlayEffect(GameAudioManager.Effect.PlayerHit);
            if (damagedObject)
            {
                Vector3 contact = damagedObject.transform.TransformPoint(new Vector3(42f, -10f));
                PixelEffect.Flash(physicalHit, enemyCanvasRoot, contact, 0.2f, mirror: true);
            }
        }
        statusData.Hp = runtimePlayer.Hp;
        UpdatePlayerHealthGauge(damagedObject);

        if (damagedObject != null)
        {
            var popup = damagedObject.GetComponent<DamagePopup>();
            if (popup != null)
            {
                popup.ShowDamage(amount);
            }
        }
    }

    /// <summary>プレイヤーの現在HPを体力ゲージへ反映する。</summary>
    private void UpdatePlayerHealthGauge(GameObject playerObject = null)
    {
        if (playerHealthGauge == null)
        {
            if (playerObject == null)
                playerObject = GameObject.FindWithTag("Player");

            if (playerObject != null)
                playerHealthGauge = playerObject.GetComponentInChildren<HealthGauge>(true);
        }

        if (playerHealthGauge == null)
            playerHealthGauge = FindAnyObjectByType<HealthGauge>();

        if (playerHealthGauge == null)
            return;

        playerHealthGauge.statusData = statusData;
        playerHealthGauge.GaugeManagement();
    }

    // 敵にダメージを与える。BattleUI から呼ばれる。
    public void ApplyEnemyDamage(int amount, GameObject damagedObject = null,
        GameAudioManager.Effect? hitEffect = GameAudioManager.Effect.WeaponHit)
    {
        if (damagedObject == null)
            return;

        var enemyBehavior = damagedObject.GetComponent<EnemyBehavior>();
        if (enemyBehavior == null || enemyBehavior.EnemyData == null)
            return;

        int previousHp = enemyBehavior.EnemyData.Hp;
        enemyBehavior.EnemyData.Hp = Mathf.Max(0, enemyBehavior.EnemyData.Hp - amount);
        if (enemyBehavior.EnemyData.Hp < previousHp && hitEffect.HasValue)
            GameManager.Instance?.Audio?.PlayEffect(hitEffect.Value);

        var popup = damagedObject.GetComponent<DamagePopup>();
        if (popup != null)
        {
            popup.ShowDamage(amount);
        }
    }
}
