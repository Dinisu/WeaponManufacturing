using App.BaseSystem.DataStores.ScriptableObjects.Status;
using NUnit.Framework.Interfaces;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;
using static UnityEditor.Progress;

public class MenuManager : MonoBehaviour
{
    [SerializeField, Header("表示背景")]
    private List<BackgroundData> backgrounds;
    [SerializeField, Header("アイテム表示プレハブ")]
    private GameObject data_UI;
    [SerializeField, Header("売買表示プレハブ")]
    private GameObject buyAndSellDataUI;

    private Db_It_StatusDataBase db_PlayerItem;//所持アイテムデータベース
    private Db_It_StatusDataBase db_Merchandise;//購入商品データベース
    private Db_Eq_StatusDataBase db_PossessedEq;//所持装備データベース
    private Db_Eq_StatusDataBase db_EquippedWeapon;
    private Dss_It_StatusDataStores dss_It_StatusDataStores;
    private Dss_Eq_StatusDataStores dss_Eq_StatusDataStores;

    [SerializeField] private BlacksmithManager blacksmithManager;
    [SerializeField] private WarehouseManager warehouseManager;
    [SerializeField] private BattleManager battleManager;
    // Enchantment画面の選択UIを管理する。未設定時はシーン内から検索する。
    [SerializeField] private EnchantmentManager enchantmentManager;
    [SerializeField] private BuyAndSellManager buyAndSellManager;
    [SerializeField] private DetailsPanelManager detailsPanelManager; // ホバー中の素材・装備詳細を表示する。

    private void Awake()
    {
        dss_It_StatusDataStores = FindAnyObjectByType<Dss_It_StatusDataStores>();
        dss_Eq_StatusDataStores = FindAnyObjectByType<Dss_Eq_StatusDataStores>();
        // Inspector参照がない場合も、シーンに配置されたManagerを取得する。
        if (enchantmentManager == null)
        {
            enchantmentManager = FindAnyObjectByType<EnchantmentManager>();
        }
        if (detailsPanelManager == null)
        {
            detailsPanelManager = FindAnyObjectByType<DetailsPanelManager>();
        }

        // FindDatabaseWithName を使用して Player_Item データベースを取得
        db_PlayerItem = dss_It_StatusDataStores?.FindDatabaseWithName("Possessed_Item");
        db_Merchandise = dss_It_StatusDataStores?.FindDatabaseWithName("For search_Item");
        db_PossessedEq = dss_Eq_StatusDataStores?.FindDatabaseWithName("Possessed Equipment");
        db_EquippedWeapon = dss_Eq_StatusDataStores?.FindDatabaseWithName("Equipped weapon");
    }
    /// <summary>
    /// 表示背景の種類
    /// </summary>
    public enum BackgroundType
    {
        Battle,
        Blacksmith,
        Enchantment,
        BuyAndSell,
        Warehouse
    }

    [System.Serializable]

    public class BackgroundData//表示背景の管理クラス
    {
        public BackgroundType type;       //種類
        public GameObject background;     //背景
        public Transform displayFields;  //アイテムなどのUIを表示する場所
        public List<GameObject> itemList = new List<GameObject>(); //displayFieldsに表示しているアイテムリスト
    }

    private void Start()
    {
        // 起動時にすでに表示されている画面にもBGMを設定する。
        foreach (var data in backgrounds)
        {
            if (data.background != null && data.background.activeInHierarchy)
            {
                SetScreenAudio(data.type, false);
                break;
            }
        }
    }

    private void SetScreenAudio(BackgroundType screen, bool playDecision)
    {
        var audio = GameManager.Instance?.Audio;
        // メニューから戦闘に戻る場合も、現在のステージとボスに対応する曲を復元する。
        audio?.SetScreen(screen, battleManager?.CurrentBattleTrack ?? GameAudioManager.BattleTrack.Forest,
            battleManager?.CurrentStageMusic);
        if (playDecision)
            audio?.PlayEffect(GameAudioManager.Effect.Decision);
    }

    /// <summary>
    /// 戦闘画面に移行
    /// </summary>
    public void Next_Battle()
    {
        detailsPanelManager?.HideDetails();
        buyAndSellManager?.CancelPendingTransaction();
        foreach (var data in backgrounds)
        {
            if (data.type == BackgroundType.Battle)
            {
                data.background.SetActive(true);

                UIGeneration(BackgroundType.Battle);
                SetScreenAudio(BackgroundType.Battle, true);
            }
            else
            {
                data.background.SetActive(false);
            }
        }
    }

    /// <summary>
    /// 鍛冶画面に移行
    /// </summary>
    public void Next_Blacksmit()
    {
        detailsPanelManager?.HideDetails();
        buyAndSellManager?.CancelPendingTransaction();
        foreach (var data in backgrounds)
        {
            if (data.type == BackgroundType.Blacksmith)
            {
                data.background.SetActive(true);

                UIGeneration(BackgroundType.Blacksmith);
                SetScreenAudio(BackgroundType.Blacksmith, true);
            }
            else
            {
                data.background.SetActive(false);
            }
        }
    }

    /// <summary>
    /// エンチャント画面に移行
    /// </summary>
    public void Next_Enchantment()
    {
        detailsPanelManager?.HideDetails();
        buyAndSellManager?.CancelPendingTransaction();
        foreach (var data in backgrounds)
        {
            if (data.type == BackgroundType.Enchantment)
            {
                data.background.SetActive(true);

                UIGeneration(BackgroundType.Enchantment);
                SetScreenAudio(BackgroundType.Enchantment, true);
            }
            else
            {
                data.background.SetActive(false);
            }
        }
    }

    /// <summary>
    /// 売買画面に移行
    /// </summary>
    public void Next_BuyAndSell()
    {
        detailsPanelManager?.HideDetails();
        buyAndSellManager?.CancelPendingTransaction();
        foreach (var data in backgrounds)
        {
            if (data.type == BackgroundType.BuyAndSell)
            {
                data.background.SetActive(true);
                buyAndSellManager?.Begin(buyAndSellDataUI, db_PlayerItem, db_Merchandise,
                    db_PossessedEq, db_EquippedWeapon);
                SetScreenAudio(BackgroundType.BuyAndSell, true);
            }
            else
            {
                data.background.SetActive(false);
            }
        }
    }

    public void Next_Warehouse()
    {
        detailsPanelManager?.HideDetails();
        buyAndSellManager?.CancelPendingTransaction();
        foreach (var data in backgrounds)
        {
            if (data.type == BackgroundType.Warehouse)
            {
                data.background.SetActive(true);

                warehouseManager?.ClearEquippedSlots();
                UIGeneration(BackgroundType.Warehouse);
                SetScreenAudio(BackgroundType.Warehouse, true);
            }
            else
            {
                data.background.SetActive(false);
            }
        }
    }

    /// <summary>
    /// 画面に対応する所持品UI生成
    /// </summary>
    public void UIGeneration(BackgroundType blacksmith)
    {
        // UI一覧を作り直す前に、古いUIに紐付いた詳細表示を閉じる。
        detailsPanelManager?.HideDetails();

        foreach (var data in backgrounds)
        {
            //表示中の画面のUI更新
            if (data.type == blacksmith)
            {
                // 一覧を破棄する前に選択を解除し、素材数を戻す。
                SelectMaterialClear();
                enchantmentManager?.ClearSelection();

                // 古いUI削除
                foreach (var item in data.itemList)
                {
                    Destroy(item);
                }

                data.itemList.Clear();

                // 新しいUI生成,生成する所持品の種類分岐
                switch (data.type)
                {
                    case BackgroundType.Battle:
                        battleManager?.RefreshEquippedWeapons();
                        break;

                    case BackgroundType.Blacksmith:
                        GenerateMaterialItemUI(data);
                        break;

                    case BackgroundType.Enchantment:
                        // エンチャント素材と所持装備を同じ一覧領域へ生成する。
                        GenerateMaterialItemUI(data, D_It_StatusData.Kinds.EnchantMaterial);
                        GenerateEquipmentUI(data);
                        break;
                    case BackgroundType.Warehouse:
                        GenerateMaterialItemUI(data);
                        // 倉庫ではエンチャント用素材も通常素材と一緒に表示する。
                        GenerateMaterialItemUI(data, D_It_StatusData.Kinds.EnchantMaterial);
                        GenerateEquipmentUI(data);
                        break ;
                }

                // 一覧の再生成後、ScrollRectが設定されていれば先頭へ戻す。
                StartCoroutine(ResetScrollPosition(data.displayFields, false));

                break;
            }
        }
    }

    /// <summary>レイアウト反映後に、指定した一覧のスクロール位置を設定する。</summary>
    private IEnumerator ResetScrollPosition(Transform content, bool scrollToBottom)
    {
        yield return null;
        if (content == null)
            yield break;

        Canvas.ForceUpdateCanvases();
        RectTransform contentRect = content as RectTransform;
        if (contentRect != null)
            LayoutRebuilder.ForceRebuildLayoutImmediate(contentRect);
        Canvas.ForceUpdateCanvases();

        ScrollRect scrollRect = content.GetComponentInParent<ScrollRect>();
        if (scrollRect == null || scrollRect.content != contentRect)
            yield break;

        scrollRect.StopMovement();
        scrollRect.verticalNormalizedPosition = scrollToBottom ? 0f : 1f;
    }

    /// <summary>
    /// 選択中の素材アイテムがあれば元に戻す
    /// </summary>
    private void SelectMaterialClear()
    {
        if (blacksmithManager.Material1 != null)
        {
            ItemUI itemUI = blacksmithManager.Material1.GetComponent<ItemUI>();

            if (itemUI != null)
            {
                itemUI.MateriallItem(itemUI.ItemData, blacksmithManager.Material1);
            }
        }

        if (blacksmithManager.Material2 != null)
        {
            ItemUI itemUI = blacksmithManager.Material2.GetComponent<ItemUI>();

            if (itemUI != null)
            {
                itemUI.MateriallItem(itemUI.ItemData, blacksmithManager.Material2);
            }
        }
    }

    /// <summary>
    /// 指定した種類の所持素材UIを生成する。
    /// 種類を省略した場合は鍛冶用のMaterial素材を表示する。
    /// </summary>
    private void GenerateMaterialItemUI(BackgroundData data, D_It_StatusData.Kinds kinds = D_It_StatusData.Kinds.Material)
    {
        if (db_PlayerItem?.ItemList == null)
            return;

        // 画面で扱う素材を、レア度とIDの順に生成する。
        var materials = db_PlayerItem.ItemList
            .Where(item => item != null && item.Number > 0 && item.SeeKinds == kinds)
            .OrderBy(item => item.SeeRarity)
            .ThenBy(item => item.Id);

        foreach (var itemData in materials)
        {

            //data_UIプレハブを生成して、displayFieldsの子オブジェクトとして配置する
            GameObject uiObj = Instantiate(data_UI, data.displayFields);

            // アイテムの画像を表示する子オブジェクトを取得
            ItemUI itemUI = uiObj.GetComponent<ItemUI>();

            // Enchantment画面のUIだけ選択処理をEnchantmentManagerへ接続する。
            itemUI.Initialize(itemData, blacksmithManager, warehouseManager, itemUI, () =>
            {
                if (data.type == BackgroundType.Warehouse)
                {
                    itemUI.SelectWarehouseItem(itemData, uiObj);
                }
                else
                {
                    itemUI.SelectItem(itemData, data_UI);
                }
            }, data.type == BackgroundType.Enchantment ? enchantmentManager : null);
            itemUI.SetNumber(itemData.Number);


            data.itemList.Add(uiObj);
        }
    }
    /// <summary>
    /// 装備UI生成
    /// </summary>
    private void GenerateEquipmentUI(BackgroundData data)
    {
        if (db_PossessedEq?.ItemList == null)
            return;

        db_PossessedEq.ItemList.RemoveAll(item => item == null);
        var equipmentUIs = new List<(D_Eq_StatusData Equipment, GameObject UI)>();

        foreach (var eqData in db_PossessedEq.ItemList)
        {
            //data_UIプレハブを生成して、displayFieldsの子オブジェクトとして配置する
            GameObject uiObj = Instantiate(data_UI, data.displayFields);

            // アイテムの画面を表示する子オブジェクトを取得
            ItemUI itemUI = uiObj.GetComponent<ItemUI>();

            // Enchantment画面の装備UIは、選択対象の武器として扱う。
            itemUI.Initialize(eqData, blacksmithManager, warehouseManager, itemUI, () =>
            {
                if (data.type == BackgroundType.Warehouse)
                {
                    itemUI.SelectWarehouseItem(eqData, uiObj);
                }
                else
                {
                    itemUI.SelectItem(eqData);
                }
            }, data.type == BackgroundType.Enchantment ? enchantmentManager : null);

            data.itemList.Add(uiObj);
            equipmentUIs.Add((eqData, uiObj));

            if (data.type == BackgroundType.Warehouse && db_EquippedWeapon != null && db_EquippedWeapon.ItemList.Contains(eqData))
            {
                warehouseManager.CreateEquippedSlotUI(eqData, uiObj);
            }
        }

        // 装備スロットを従来の順番で復元した後、所持品一覧の装備だけを並べ替える。
        var orderedEquipmentUIs = equipmentUIs
            .OrderBy(entry => entry.Equipment.SeeWeapon_Or_Armor)
            .ThenBy(entry => entry.Equipment.SeeRarity);
        foreach (var entry in orderedEquipmentUIs)
            entry.UI.transform.SetAsLastSibling();
    }
}
