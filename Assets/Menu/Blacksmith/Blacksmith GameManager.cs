using App.BaseSystem.DataStores.ScriptableObjects.Status;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using static MenuManager;

public class BlacksmithGameManager : MonoBehaviour
{
    [Header("UI")]
    [SerializeField] private GameObject SystemBanner;
    [SerializeField] private GameObject miniGameUI;
    [SerializeField] private TextMeshProUGUI resultText;
    [SerializeField] private TextMeshProUGUI finishedProductText;

    [Header("各システム")]
    [SerializeField] private BlacksmithManager blacksmithManager;
    [SerializeField] private GaugeController gaugeController;
    [SerializeField] private SuccessAreaController successAreaController;
    [SerializeField] private JudgeController judgeController;

    [Header("制限時間")]
    [SerializeField] private TextMeshProUGUI timeText;
    [SerializeField] private float forgingTime = 10f;

    [Header("判定後待機時間")]
    [SerializeField] private float resultDisplayTime = 0.3f;

    private bool canJudge;

    private float timer;
    private bool isPlaying;

    private D_It_StatusData material1;
    private D_It_StatusData material2;

    private int successCount;
    private int greatCount;
    private int missCount; // 失敗判定の回数

    private Db_Eq_StatusDataBase db_PossessedEq;
    private Dss_Eq_StatusDataStores dss_Eq_StatusDataStores;

    private void Awake()
    {
        dss_Eq_StatusDataStores = FindAnyObjectByType<Dss_Eq_StatusDataStores>();

        // FindDatabaseWithName を使用して Player_Item データベースを取得
        db_PossessedEq = dss_Eq_StatusDataStores.FindDatabaseWithName("Possessed Equipment");
    }

    /// <summary>
    /// 鍛冶開始
    /// </summary>
    public void Blacksmith(D_It_StatusData material1, D_It_StatusData material2)
    {
        this.material1 = material1;
        this.material2 = material2;

        successCount = 0;
        greatCount = 0;
        missCount = 0;

        timer = forgingTime;

        isPlaying = true;
        canJudge = true;

        gaugeController.ResetPointer();

        resultText.text = "";
        finishedProductText.text = "";

        miniGameUI.SetActive(true);
        SystemBanner.SetActive(false);

        successAreaController.CreateArea();
        gaugeController.StartMove();
    }

    private void Update()
    {
        if (!isPlaying)
            return;

        timer -= Time.deltaTime;

        timeText.text = $"残り時間 : {timer:F1}";

        if (timer <= 0)
        {
            timer = 0;
            StartCoroutine(FinishForging());
            return;
        }

        if (canJudge &&
            Mouse.current.leftButton.wasPressedThisFrame)
        {
            StartCoroutine(JudgeCoroutine());
        }
    }

    /// <summary>
    /// 判定
    /// </summary>
    private IEnumerator JudgeCoroutine()
    {
        canJudge = false;

        gaugeController.Stop();

        JudgeResult result = judgeController.Judge();

        switch (result)
        {
            case JudgeResult.Success:
                successCount++;
                GameManager.Instance?.Audio?.PlayEffect(GameAudioManager.Effect.ForgeSuccess);
                resultText.color = Color.yellow;
                resultText.text = "成功！";
                break;

            case JudgeResult.Great:
                greatCount++;
                GameManager.Instance?.Audio?.PlayEffect(GameAudioManager.Effect.ForgeGreat);
                resultText.color = Color.red;
                resultText.text = "大成功！";
                break;

            default:
                GameManager.Instance?.Audio?.PlayEffect(GameAudioManager.Effect.ForgeMiss);
                missCount++; // 失敗はスコアの減点に反映する。
                resultText.color = Color.white;
                resultText.text = "失敗";
                break;
        }

        yield return new WaitForSeconds(resultDisplayTime);

        resultText.color = Color.black;
        resultText.text = "";

        successAreaController.CreateArea();

        gaugeController.StartMove();

        canJudge = true;
    }

    /// <summary>
    /// 鍛冶終了
    /// </summary>
    private IEnumerator FinishForging()
    {
        isPlaying = false;
        canJudge = false;

        // 鍛冶中に選択が取り消された場合は、素材消費と武器作成を確定しない。
        if (blacksmithManager.Material1 == null || blacksmithManager.Material2 == null ||
            blacksmithManager.Material1.GetComponent<ItemUI>().ItemData != material1 ||
            blacksmithManager.Material2.GetComponent<ItemUI>().ItemData != material2)
        {
            miniGameUI.SetActive(false);
            SystemBanner.SetActive(true);
            StartCoroutine(blacksmithManager.AfterForging());
            yield break;
        }

        D_Eq_StatusData weapon = CreateWeapon();
        blacksmithManager.CommitForging();
        GameManager.Instance?.Audio?.PlayEffect(GameAudioManager.Effect.ForgeComplete);
        GameManager.Instance?.Saves?.MarkDirty();

        finishedProductText.text = weapon.Name;

        miniGameUI.SetActive(false);

        yield return new WaitForSeconds(3f);

        //選択中の素材を削除する
        StartCoroutine(blacksmithManager.AfterForging());

        SystemBanner.SetActive(true);
        finishedProductText.text = "";
    }

    /// <summary>
    /// スコアに応じた武器の称号
    /// </summary>
    private string GetWeaponPrefix(int score)
    {
        if (score >= 60)
            return "伝説の";

        if (score >= 50)
            return "名工の";

        if (score >= 35)
            return "熟練の";

        if (score >= 20)
            return "良質な";

        if (score >= 10)
            return "普通の";

        return "粗悪な";
    }

    /// <summary>
    /// 武器生成
    /// </summary>
    private D_Eq_StatusData CreateWeapon()
    {
        RemoveNullEquipment();

        D_Eq_StatusData weapon = ScriptableObject.CreateInstance<D_Eq_StatusData>();

        // 失敗を減点し、結果スコアは0未満にならないようにする。
        int score = Mathf.Max(0, successCount * 3 + greatCount * 5 - missCount * 2);

        string prefix = GetWeaponPrefix(score);

        //ID設定
        weapon.Id = GetNewEquipmentID();

        // ステータス
        // レア度を先に決め、能力値へレア度補正を適用する。
        weapon.SeeRarity = CalculateRarity(
            material1.SeeRarity,
            material2.SeeRarity,
            score);

        float statMultiplier = SetStatus(weapon, material1, material2, score);
        // ステータス合計を武器の価格として設定する。
        // 武器データ共通の計算で、生成時ステータスを価格へ反映する。
        weapon.RecalculatePriceFromStats();

        // エンチャント解除時に戻せるよう、作成時点の武器能力値を保存する。
        weapon.SaveOriginalStats();

        // 属性
        weapon.SeeAttribute =
            (D_Eq_StatusData.Attribute)(Random.value < 0.5f ?
            material1.SeeAttribute :
            material2.SeeAttribute);

        // アイコン
        weapon.DataIcon = WeaponIconCatalog.Select(weapon, statMultiplier, out string iconKey);
        weapon.ForgedIconKey = iconKey;
        string iconName = weapon.DataIcon != null ? weapon.DataIcon.name : "武器";
        weapon.Name = $"{prefix}{iconName}";

        db_PossessedEq.ItemList.Add(weapon);

        Debug.Log($"武器生成：{weapon.Name}");

        Debug.Log($"成功:{successCount}");
        Debug.Log($"大成功:{greatCount}");
        Debug.Log($"失敗:{missCount}");
        Debug.Log($"スコア:{score}");

        return weapon;
    }
    /// <summary>
    /// ItemList内のnullを削除
    /// </summary>
    private void RemoveNullEquipment()
    {
        db_PossessedEq.ItemList.RemoveAll(item => item == null);
    }

    /// <summary>
    /// 使用されていないIDを取得
    /// 将来的に独立させいろんなどこから参照出来るようにするかも
    /// </summary>
    private int GetNewEquipmentID()
    {
        int id = 0;

        while (true)
        {
            bool exists = false;

            foreach (var equipment in db_PossessedEq.ItemList)
            {
                if (equipment.Id == id)
                {
                    exists = true;
                    break;
                }
            }

            if (!exists)
                return id;

            id++;
        }
    }

    /// <summary>
    /// 武器ステータスの設定
    /// </summary>
    private float SetStatus(D_Eq_StatusData weapon,D_It_StatusData material1, D_It_StatusData material2,int score)
    {
        //スコア10→10％上昇
        // スコア補正は1点ごとに0.5%、最大1.5倍とする。
        float scoreRate = 1f + Mathf.Clamp(score, 0, 100) * 0.005f;
        float rate = scoreRate * GetRarityMultiplier(weapon.SeeRarity);

        weapon.MaxHp =
            Mathf.RoundToInt((material1.Equipment.MaxHpup + material2.Equipment.MaxHpup) * rate);

        weapon.MaxMp =
            Mathf.RoundToInt((material1.Equipment.MaxMpup + material2.Equipment.MaxMpup) * rate);

        weapon.Attack =
            Mathf.RoundToInt((material1.Equipment.Attackup + material2.Equipment.Attackup) * rate);

        weapon.Magic =
            Mathf.RoundToInt((material1.Equipment.Magicup + material2.Equipment.Magicup) * rate);

        weapon.Defense =
            Mathf.RoundToInt((material1.Equipment.Defenseup + material2.Equipment.Defenseup) * rate);

        weapon.MagicDefense =
            Mathf.RoundToInt((material1.Equipment.MagicDefenseup + material2.Equipment.MagicDefenseup) * rate);

        weapon.Speed =
            Mathf.RoundToInt((material1.Equipment.Speedup + material2.Equipment.Speedup) * rate);

        weapon.CriticalRate =
            Mathf.RoundToInt((material1.Equipment.Criticalup + material2.Equipment.Criticalup) * rate);
        return rate;
    }

    /// <summary>レア度に応じた武器ステータス補正倍率を返す。</summary>
    private float GetRarityMultiplier(Rarity rarity)
    {
        switch (rarity)
        {
            case Rarity.Common: return 1.1f;
            case Rarity.Uncommon: return 1.2f;
            case Rarity.Rare: return 1.5f;
            case Rarity.Epic: return 2.0f;
            case Rarity.Legendary: return 3.0f;
            default: return 1.1f;
        }
    }
    /// <summary>素材とスコアから武器のレア度を算出する。</summary>
    private Rarity CalculateRarity(Rarity r1,Rarity r2,int score)
    {
        int a = (int)r1;
        int b = (int)r2;

        if (a == b)
            return (Rarity)a;

        int min = Mathf.Min(a, b);
        int max = Mathf.Max(a, b);

        // 材料レア度の最大までの補間をスコア条件110点に合わせる。
        float t = Mathf.Clamp01(score / 110f);

        int rarity =
            Mathf.RoundToInt(Mathf.Lerp(min, max, t));

        return (Rarity)rarity;
    }

}
