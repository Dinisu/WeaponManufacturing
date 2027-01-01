using App.BaseSystem.DataStores.ScriptableObjects.Status;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using static MenuManager;

public class BlacksmithGameManager : MonoBehaviour
{
    [Header("UI")]
    [SerializeField] private GameObject SystemBanner;
    [SerializeField] private GameObject miniGameUI;
    [SerializeField] private TextMeshProUGUI resultText;
    [SerializeField] private GameObject finishedProductCard;
    [SerializeField] private TextMeshProUGUI finishedProductText;
    [SerializeField] private Image finishedProductIcon;
    [SerializeField] private TextMeshProUGUI finishedProductRarity;

    [Header("武器の命名")]
    [SerializeField] private GameObject resultButtons; // 完成時の操作ボタン
    [SerializeField] private GameObject nameInputPanel; // 命名中の入力欄と操作ボタン
    [SerializeField] private TMP_InputField weaponNameInput; // 新しい武器名
    [SerializeField] private TextMeshProUGUI characterCount; // 入力文字数
    [SerializeField, Min(1)] private int maxNameLength = 8; // 武器名の上限
    private D_Eq_StatusData finishedWeapon; // 今回完成した武器

    [Header("各システム")]
    [SerializeField] private BlacksmithManager blacksmithManager;
    [SerializeField] private GaugeController gaugeController;
    [SerializeField] private SuccessAreaController successAreaController;
    [SerializeField] private JudgeController judgeController;

    [Header("制限時間")]
    [SerializeField] private TextMeshProUGUI timeText;
    [SerializeField] private Image timeFill;
    [SerializeField] private float forgingTime = 10f;

    [Header("判定後待機時間")]
    [SerializeField] private float resultDisplayTime = 0.3f;

    [SerializeField] private Sprite forgeSpark;
    private bool canJudge;

    private float timer;
    private int displayedTimeTenths = -1;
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
        weaponNameInput.characterLimit = Mathf.Max(1, maxNameLength);
        weaponNameInput.onValueChanged.AddListener(UpdateNameCharacterCount);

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
        displayedTimeTenths = -1;
        UpdateTimeDisplay();

        isPlaying = true;
        canJudge = true;

        gaugeController.ResetPointer();

        resultText.text = "";
        HideFinishedProduct();

        miniGameUI.SetActive(true);
        SystemBanner.SetActive(false);

        successAreaController.CreateArea();
        gaugeController.StartMove();
    }

    private void Update()
    {
        if (!isPlaying)
            return;

        timer = Mathf.Max(0f, timer - Time.deltaTime);
        UpdateTimeDisplay();

        if (timer <= 0)
        {
            FinishForging();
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
        if (result == JudgeResult.Success || result == JudgeResult.Great)
        {
            var gauge = (RectTransform)gaugeController.transform;
            var point = new Vector3(gaugeController.GetPointerPosition(), gauge.rect.yMax - 2f);
            PixelEffect.Flash(forgeSpark, gauge, gauge.TransformPoint(point), 0.25f);
        }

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

        // 完成後に最後の判定処理からゲージを再開しない。
        if (!isPlaying)
            yield break;

        resultText.color = Color.black;
        resultText.text = "";

        successAreaController.CreateArea();

        gaugeController.StartMove();

        canJudge = true;
    }

    /// <summary>
    /// 鍛冶終了
    /// </summary>
    private void FinishForging()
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
            return;
        }

        D_Eq_StatusData weapon = CreateWeapon();
        blacksmithManager.CommitForging();
        GameManager.Instance?.Audio?.PlayEffect(GameAudioManager.Effect.ForgeComplete);
        GameManager.Instance?.Saves?.MarkDirty();

        ShowFinishedProduct(weapon);

        miniGameUI.SetActive(false);
    }

    // 入力欄を開くまでは自動生成した名前を表示する。
    public void OpenWeaponNameInput()
    {
        if (finishedWeapon == null) return;

        resultButtons.SetActive(false);
        nameInputPanel.SetActive(true);
        UpdateNameCharacterCount(weaponNameInput.text);
        weaponNameInput.Select();
        weaponNameInput.ActivateInputField();
    }

    // 文字数は入力欄の上限に合わせて表示する。
    private void UpdateNameCharacterCount(string value)
    {
        characterCount.text = $"{value.Length} / {weaponNameInput.characterLimit}";
    }

    // 表示先で装飾タグや改行に解釈される文字を除き、空欄なら元の名前を残す。
    public void ConfirmWeaponName()
    {
        if (finishedWeapon == null || !nameInputPanel.activeSelf) return;

        string newName = weaponNameInput.text.Replace("<", "").Replace(">", "")
            .Replace("\r", "").Replace("\n", "").Replace("\\", "").Trim();
        if (newName.Length > 0 && newName != finishedWeapon.Name)
        {
            finishedWeapon.Name = newName;
            GameManager.Instance?.Saves?.MarkDirty();
        }
        CloseFinishedProduct();
    }

    // 入力内容を破棄して自動生成名で確定する。
    public void CancelWeaponName()
    {
        CloseFinishedProduct();
    }

    // 時間では閉じず、明示的な操作で一度だけ鍛冶画面へ戻す。
    public void CloseFinishedProduct()
    {
        if (finishedWeapon == null) return;

        HideFinishedProduct();
        SystemBanner.SetActive(true);
        StartCoroutine(blacksmithManager.AfterForging());
    }

    // 秒数の桁を固定し、残り3秒から数字とバーを黄色にする。
    private void UpdateTimeDisplay()
    {
        int tenths = Mathf.CeilToInt(Mathf.Max(0f, timer) * 10f);
        bool isLow = tenths <= 30;
        if (tenths != displayedTimeTenths)
        {
            string numberColor = isLow ? "#F5C45E" : "#FFF5E6";
            timeText.text = $"残り <color={numberColor}><size=120%>{tenths / 10:00}.{tenths % 10}</size></color> 秒";
            displayedTimeTenths = tenths;
        }

        if (timeFill != null)
        {
            float remaining = forgingTime > 0f ? Mathf.Clamp01(timer / forgingTime) : 0f;
            timeFill.rectTransform.anchorMax = new Vector2(remaining, 1f);
            timeFill.color = isLow ? new Color32(245, 196, 94, 255) : new Color32(163, 226, 220, 255);
        }
    }

    // 完成した武器の画像、名前、レア度をカードに表示する。
    private void ShowFinishedProduct(D_Eq_StatusData weapon)
    {
        finishedWeapon = weapon;
        resultButtons.SetActive(true);
        nameInputPanel.SetActive(false);
        finishedProductText.text = weapon.Name;
        if (finishedProductIcon != null)
        {
            finishedProductIcon.sprite = weapon.DataIcon;
            finishedProductIcon.enabled = weapon.DataIcon != null;
        }
        if (finishedProductRarity != null)
        {
            // 完成カードのレア度の横に品質を表示する。
            finishedProductRarity.text = $"{weapon.SeeRarity}  {DetailsPanelManager.FormatQuality(weapon.SeeQuality)}";
            // 倉庫と同じ品質色の系統を、暗い下地で読める明るさにする。
            finishedProductRarity.color = weapon.SeeRarity switch
            {
                Rarity.Uncommon => new Color32(149, 230, 133, 255),
                Rarity.Rare => new Color32(130, 189, 255, 255),
                Rarity.Epic => new Color32(213, 163, 255, 255),
                Rarity.Legendary => new Color32(255, 187, 97, 255),
                _ => new Color32(255, 245, 230, 255)
            };
        }
        if (finishedProductCard != null)
            finishedProductCard.SetActive(true);
    }

    private void HideFinishedProduct()
    {
        finishedWeapon = null;
        weaponNameInput.SetTextWithoutNotify(string.Empty);
        nameInputPanel.SetActive(false);
        if (finishedProductCard != null)
            finishedProductCard.SetActive(false);
        if (finishedProductText != null)
            finishedProductText.text = string.Empty;
    }

    private void OnDisable() => HideFinishedProduct();

    /// <summary>
    /// 武器生成
    /// </summary>
    private D_Eq_StatusData CreateWeapon()
    {
        RemoveNullEquipment();

        D_Eq_StatusData weapon = ScriptableObject.CreateInstance<D_Eq_StatusData>();

        // 失敗を減点し、結果スコアは0未満にならないようにする。
        int score = Mathf.Max(0, successCount * 3 + greatCount * 5 - missCount * 2);

        // 命名しても鍛冶結果を確認できるように作成時点で記録する。
        weapon.ForgingScore = score;
        weapon.SeeQuality = D_Eq_StatusData.GetForgingQuality(score);
        string prefix = D_Eq_StatusData.GetWeaponPrefix(weapon.SeeQuality);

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
        weapon.OriginalName = $"{prefix}{iconName}";
        weapon.Name = weapon.OriginalName;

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
