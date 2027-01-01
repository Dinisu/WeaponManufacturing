using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using App.BaseSystem.DataStores.ScriptableObjects.Status;
using UnityEngine;

// Unity のデータ取得と復元はメインスレッド、ファイル書き込みはワーカーで行う。
public sealed class SaveManager
{
    private const int Version = 1;
    private const float SaveDelay = 5f;
    private const float PlayTimeInterval = 60f;
    private readonly GameManager game;
    private readonly string path;
    private readonly Dictionary<D_It_StatusData, int> reserved = new();
    private readonly Dictionary<string, D_It_StatusData> items = new();
    private readonly Dictionary<string, D_Sk_StatusData> skills = new();
    private readonly Dictionary<string, D_Eq_StatusData> templates = new();
    private readonly Dictionary<D_Eq_StatusData, string> restoredTemplateKeys = new();
    private Db_It_StatusDataBase ownedItems;
    private Db_Eq_StatusDataBase ownedWeapons;
    private Db_Eq_StatusDataBase equippedWeapons;
    private Task<Exception> writing;
    private float saveAt = float.PositiveInfinity;
    private float savedPlayTime;
    private bool primaryIsValid;
    private bool ready;
    private bool newerSave;

    public int BestProgress { get; private set; }

    public SaveManager(GameManager owner)
    {
        game = owner;
        path = Path.Combine(Application.persistentDataPath, "player-save.json");
    }

    public void Initialize()
    {
        if (ready || newerSave)
            return;

        var itemStore = UnityEngine.Object.FindAnyObjectByType<Dss_It_StatusDataStores>(FindObjectsInactive.Include);
        var equipmentStore = UnityEngine.Object.FindAnyObjectByType<Dss_Eq_StatusDataStores>(FindObjectsInactive.Include);
        var skillStore = UnityEngine.Object.FindAnyObjectByType<Dss_Sk_StatusDataStores>(FindObjectsInactive.Include);
        if (itemStore?.DataBases == null || equipmentStore?.DataBases == null || skillStore?.DataBases == null)
            return;

        ownedItems = itemStore.FindDatabaseWithName("Possessed_Item");
        var catalog = itemStore.FindDatabaseWithName("For search_Item");
        ownedWeapons = equipmentStore.FindDatabaseWithName("Possessed Equipment");
        equippedWeapons = equipmentStore.FindDatabaseWithName("Equipped weapon");
        var enchantments = skillStore.FindDatabaseWithName("Enchant_Sk_List");
        if (ownedItems == null || catalog == null || ownedWeapons == null || equippedWeapons == null || enchantments == null)
            return;

        // アセット名を保存キーに使う。表示名や重複する既存 ID に依存しない。
        foreach (var item in catalog.ItemList)
            if (item != null) items[item.name] = item;
        foreach (var item in ownedItems.ItemList)
            if (item != null) items[item.name] = item;
        foreach (var skill in enchantments.ItemList)
            if (skill != null) skills[skill.name] = skill;
        foreach (var weapon in ownedWeapons.ItemList)
            if (weapon != null && !string.IsNullOrEmpty(weapon.name)) templates[weapon.name] = weapon;
        foreach (var weapon in equippedWeapons.ItemList)
            if (weapon != null && !string.IsNullOrEmpty(weapon.name)) templates[weapon.name] = weapon;

        primaryIsValid = TryLoad(path);
        if (!primaryIsValid && !newerSave && TryLoad(path + ".bak"))
            MarkDirty();

        savedPlayTime = game.PlayTime;
        ready = !newerSave;
    }

    // 選択中に画面側で減らした個数を、保存する時だけ加算して戻す。
    public void Reserve(D_It_StatusData item)
    {
        reserved.TryGetValue(item, out int count);
        reserved[item] = count + 1;
    }

    public void ReleaseReservation(D_It_StatusData item)
    {
        if (item == null || !reserved.TryGetValue(item, out int count))
            return;
        if (count == 1)
            reserved.Remove(item);
        else
            reserved[item] = count - 1;
    }

    /// <summary>メイン画面を破棄する際、鍛冶・付与・売却の未確定分だけを所持数に戻す。</summary>
    public void ReturnReservedItems()
    {
        foreach (var pair in reserved)
            if (pair.Key != null)
                pair.Key.Number += pair.Value;
        reserved.Clear();
    }

    public void RecordProgress(float progress)
    {
        int distance = Mathf.FloorToInt(progress);
        if (distance <= BestProgress)
            return;
        BestProgress = distance;
        MarkDirty();
    }

    public void MarkDirty()
    {
        if (float.IsPositiveInfinity(saveAt))
            saveAt = Time.realtimeSinceStartup + SaveDelay;
    }

    public void Tick()
    {
        if (!ready)
            return;
        CollectWriteResult();
        if (game.PlayTime - savedPlayTime >= PlayTimeInterval)
            MarkDirty();
        if (writing == null && Time.realtimeSinceStartup >= saveAt)
            QueueWrite();
    }

    // 中断時は最新の状態を直列に書き込み、OS を待たせる時間は短く制限する。
    public void Flush()
    {
        if (!ready)
            return;
        CollectWriteResult();
        if (game.PlayTime != savedPlayTime || !float.IsPositiveInfinity(saveAt))
            QueueWrite();
        writing?.Wait(150);
        CollectWriteResult();
    }

    private void CollectWriteResult()
    {
        if (writing == null || !writing.IsCompleted)
            return;
        Exception error = writing.Result;
        writing = null;
        if (error == null)
        {
            primaryIsValid = true;
            return;
        }
        Debug.LogWarning($"セーブの書き込みに失敗しました。{error.Message}");
        MarkDirty();
    }

    private void QueueWrite()
    {
        string json = JsonUtility.ToJson(Capture());
        Task<Exception> previous = writing;
        bool keepPrimary = primaryIsValid;
        writing = Task.Run(() =>
        {
            bool preservePrimary = previous != null ? previous.Result == null || keepPrimary : keepPrimary;
            try
            {
                WriteFile(path, json, preservePrimary);
                return null;
            }
            catch (Exception error)
            {
                return error;
            }
        });
        saveAt = float.PositiveInfinity;
        savedPlayTime = game.PlayTime;
    }

    private static void WriteFile(string savePath, string json, bool keepPrimary)
    {
        string temporary = savePath + ".tmp";
        string backup = savePath + ".bak";
        using (var stream = new FileStream(temporary, FileMode.Create, FileAccess.Write))
        {
            byte[] bytes = System.Text.Encoding.UTF8.GetBytes(json);
            stream.Write(bytes, 0, bytes.Length);
            stream.Flush(true);
        }

        if (File.Exists(savePath))
        {
            if (keepPrimary)
            {
                File.Delete(backup);
                File.Move(savePath, backup);
            }
            else
                File.Delete(savePath);
        }
        File.Move(temporary, savePath);
    }

    private SaveData Capture()
    {
        var data = new SaveData
        {
            version = Version,
            money = game.PlayerMoney,
            playTime = game.PlayTime,
            bestProgress = BestProgress,
            items = new(),
            weapons = new(),
            equipped = new()
        };
        var seen = new HashSet<D_It_StatusData>();
        foreach (var item in ownedItems.ItemList)
        {
            if (item == null || !seen.Add(item))
                continue;
            reserved.TryGetValue(item, out int pending);
            data.items.Add(new ItemEntry { key = item.name, count = item.Number + pending });
        }

        // 装備欄には同じ保存データ内の武器番号を記録し、復元した同一個体を参照する。
        var indices = new Dictionary<D_Eq_StatusData, int>();
        foreach (var weapon in ownedWeapons.ItemList)
            CaptureWeapon(weapon, data, indices);
        foreach (var weapon in equippedWeapons.ItemList)
            if (weapon != null) data.equipped.Add(CaptureWeapon(weapon, data, indices));
        return data;
    }

    private int CaptureWeapon(D_Eq_StatusData weapon, SaveData data, Dictionary<D_Eq_StatusData, int> indices)
    {
        if (weapon == null)
            return -1;
        if (indices.TryGetValue(weapon, out int index))
            return index;

        var entry = new WeaponEntry
        {
            template = GetTemplateKey(weapon),
            id = weapon.Id,
            name = weapon.Name,
            originalName = weapon.OriginalName,
            quality = weapon.SeeQuality,
            forgingScore = weapon.ForgingScore,
            description = weapon.ItemDescription,
            rarity = weapon.SeeRarity,
            kind = weapon.SeeWeapon_Or_Armor,
            attribute = weapon.SeeAttribute,
            price = weapon.Price,
            iconName = weapon.DataIcon != null ? weapon.DataIcon.name : "",
            iconKey = weapon.ForgedIconKey,
            accessory1 = weapon.Accessories1 != null ? weapon.Accessories1.name : "",
            accessory2 = weapon.Accessories2 != null ? weapon.Accessories2.name : "",
            stats = weapon.CaptureSaveStats(),
            enchantments = new()
        };
        if (weapon.SkillList != null)
            foreach (var skill in weapon.SkillList)
                if (skill != null) entry.enchantments.Add(skill.name);
        index = data.weapons.Count;
        data.weapons.Add(entry);
        indices.Add(weapon, index);
        return index;
    }

    private string GetTemplateKey(D_Eq_StatusData weapon)
    {
        if (restoredTemplateKeys.TryGetValue(weapon, out var key))
            return key;
        return !string.IsNullOrEmpty(weapon.name) &&
            templates.TryGetValue(weapon.name, out var template) && template == weapon ? weapon.name : "";
    }

    private bool TryLoad(string source)
    {
        if (!File.Exists(source))
            return false;
        try
        {
            var data = JsonUtility.FromJson<SaveData>(File.ReadAllText(source));
            if (data != null && data.version > Version)
            {
                newerSave = true;
                Debug.LogWarning("新しいバージョンのセーブデータを保持します。");
                return false;
            }
            if (data == null || data.version != Version || data.items == null ||
                data.weapons == null || data.equipped == null ||
                data.items.Exists(item => item == null || string.IsNullOrEmpty(item.key) || item.count < 0) ||
                data.weapons.Exists(weapon => weapon == null || weapon.stats == null || weapon.enchantments == null) ||
                data.equipped.Exists(index => index < 0 || index >= data.weapons.Count))
                throw new InvalidDataException("セーブデータの形式が正しくありません。");

            var restoredWeapons = data.weapons.ConvertAll(RestoreWeapon);
            ownedItems.ItemList.Clear();
            foreach (var entry in data.items)
            {
                if (!items.TryGetValue(entry.key, out var item))
                {
                    Debug.LogWarning($"セーブ内のアイテムが見つかりません。{entry.key}");
                    continue;
                }
                item.Number = entry.count;
                ownedItems.ItemList.Add(item);
            }
            ownedWeapons.ItemList.Clear();
            ownedWeapons.ItemList.AddRange(restoredWeapons);
            equippedWeapons.ItemList.Clear();
            foreach (int index in data.equipped)
                equippedWeapons.ItemList.Add(restoredWeapons[index]);
            game.PlayerMoney = data.money;
            game.PlayTime = data.playTime;
            BestProgress = data.bestProgress;
            return true;
        }
        catch (Exception error)
        {
            Debug.LogWarning($"セーブデータを読み込めませんでした。{error.Message}");
            return false;
        }
    }

    private D_Eq_StatusData RestoreWeapon(WeaponEntry entry)
    {
        var weapon = !string.IsNullOrEmpty(entry.template) && templates.TryGetValue(entry.template, out var template)
            ? UnityEngine.Object.Instantiate(template)
            : ScriptableObject.CreateInstance<D_Eq_StatusData>();
        if (!string.IsNullOrEmpty(entry.template))
            restoredTemplateKeys[weapon] = entry.template;
        weapon.Id = entry.id;
        weapon.Name = entry.name;
        weapon.OriginalName = entry.originalName;
        weapon.SeeQuality = entry.quality;
        weapon.ForgingScore = entry.forgingScore;
        if (string.IsNullOrEmpty(entry.originalName))
        {
            // 旧セーブには点数がない。称号と画像名が完全に一致する場合だけ品質を復元する。
            weapon.ForgingScore = -1;
            if (string.IsNullOrEmpty(entry.template) && !string.IsNullOrEmpty(entry.iconName))
            {
                foreach (D_Eq_StatusData.Quality quality in Enum.GetValues(typeof(D_Eq_StatusData.Quality)))
                {
                    if (quality == D_Eq_StatusData.Quality.None ||
                        entry.name != D_Eq_StatusData.GetWeaponPrefix(quality) + entry.iconName)
                        continue;

                    weapon.SeeQuality = quality;
                    weapon.OriginalName = entry.name;
                    break;
                }
            }
        }
        weapon.ItemDescription = entry.description;
        weapon.SeeRarity = entry.rarity;
        weapon.SeeWeapon_Or_Armor = entry.kind;
        weapon.SeeAttribute = entry.attribute;
        weapon.Price = entry.price;
        weapon.RestoreSaveStats(entry.stats);
        // 新規武器は固定キーを優先し、既存セーブは従来の Sprite 名で復元する。
        weapon.ForgedIconKey = entry.iconKey;
        var savedIcon = WeaponIconCatalog.FindByKey(entry.rarity, entry.iconKey);
        if (savedIcon != null)
        {
            weapon.DataIcon = savedIcon;
        }
        else if (!string.IsNullOrEmpty(entry.iconName) && (weapon.DataIcon == null || weapon.DataIcon.name != entry.iconName))
        {
            weapon.DataIcon = WeaponIconCatalog.FindSavedIconByName(entry.rarity, entry.iconName);
        }
        if (!string.IsNullOrEmpty(entry.accessory1) && items.TryGetValue(entry.accessory1, out var first))
            weapon.Accessories1 = first;
        if (!string.IsNullOrEmpty(entry.accessory2) && items.TryGetValue(entry.accessory2, out var second))
            weapon.Accessories2 = second;
        weapon.SkillList = new List<D_Sk_StatusData>();
        foreach (var key in entry.enchantments)
        {
            if (!string.IsNullOrEmpty(key) && skills.TryGetValue(key, out var skill))
                weapon.SkillList.Add(skill);
        }
        return weapon;
    }

    [Serializable]
    private sealed class SaveData
    {
        public int version;
        public int money;
        public float playTime;
        public int bestProgress;
        public List<ItemEntry> items;
        public List<WeaponEntry> weapons;
        public List<int> equipped;
    }

    [Serializable]
    private sealed class ItemEntry
    {
        public string key;
        public int count;
    }

    [Serializable]
    private sealed class WeaponEntry
    {
        // 表示名を変更しても作成時の情報は維持する。
        public string originalName;
        public D_Eq_StatusData.Quality quality;
        public int forgingScore;
        public string template, name, description, iconName, iconKey, accessory1, accessory2;
        public int id, price;
        public Rarity rarity;
        public D_Eq_StatusData.Weapon_Or_Armor kind;
        public D_Eq_StatusData.Attribute attribute;
        public D_Eq_StatusData.SaveStats stats;
        public List<string> enchantments;
    }
}
