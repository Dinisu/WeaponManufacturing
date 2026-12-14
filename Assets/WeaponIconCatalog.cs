using System;
using System.Collections.Generic;
using App.BaseSystem.DataStores.ScriptableObjects.Status;
using UnityEngine;

public static class WeaponIconCatalog
{
    private enum Appearance { Magic, Heavy, Quick, Power, Balanced }

    /*
     |  判定順  |                武器の特徴                |   選ばれる外見   |
     |----------|------------------------------------------|------------------|
     |   Magic  | 魔力が攻撃力の1.25倍以上                 | 杖               |
     |   Heavy  | 攻撃力が魔力の1.25倍以上で、素早さが低い | ハンマー・メイス |
     |   Quick  | 素早さが高い                             | 短剣・槍         |
     |   Power  | 攻撃力が魔力の1.25倍以上                 | 大剣・斧         |
     | Balanced | その他                                   | 片手剣           |
     */

    // キーはセーブから参照するため固定。画像を差し替えるときは Sprite 名を更新する。
    private readonly struct IconEntry
    {
        public readonly string Key;
        public readonly Rarity Rarity;
        public readonly Appearance Style;
        public readonly string SpriteName;

        public IconEntry(string key, Rarity rarity, Appearance style, string spriteName)
        {
            Key = key;
            Rarity = rarity;
            Style = style;
            SpriteName = spriteName;
        }
    }

    // 各レア度の先頭に、狙った系統の画像がない場合に使う既定の片手剣を置く。
    // Sprite 名はインポート設定に合わせる（ファイル名と異なる場合がある）。
    private static readonly IconEntry[] Entries =
    {
        new("common.sword", Rarity.Common, Appearance.Balanced, "鉄の剣"),
        new("common.staff", Rarity.Common, Appearance.Magic, "魔石の杖"),
        new("common.hammer", Rarity.Common, Appearance.Heavy, "ハンマー"),
        new("common.mace", Rarity.Common, Appearance.Heavy, "メイス"),
        new("common.dagger", Rarity.Common, Appearance.Quick, "鉄の短剣"),
        new("common.spear", Rarity.Common, Appearance.Quick, "槍"),
        new("common.greatsword", Rarity.Common, Appearance.Power, "大剣"),
        new("common.axe", Rarity.Common, Appearance.Power, "片刃斧"),
        new("common.alternate-sword", Rarity.Common, Appearance.Balanced, "片手剣"),

        new("uncommon.sword", Rarity.Uncommon, Appearance.Balanced, "精鋼の片手剣"),
        new("uncommon.staff", Rarity.Uncommon, Appearance.Magic, "銀縁の木杖"),
        new("uncommon.mace", Rarity.Uncommon, Appearance.Heavy, "精鋼のメイス"),
        new("uncommon.dagger", Rarity.Uncommon, Appearance.Quick, "精鋼の短剣"),
        new("uncommon.spear", Rarity.Uncommon, Appearance.Quick, "精鋼の槍"),
        new("uncommon.greatsword", Rarity.Uncommon, Appearance.Power, "精鋼の大剣"),
        new("uncommon.axe", Rarity.Uncommon, Appearance.Power, "精鋼の片刃斧"),

        new("rare.sword", Rarity.Rare, Appearance.Balanced, "月銀の片手剣"),
        new("rare.staff", Rarity.Rare, Appearance.Magic, "紫晶の木杖"),
        new("rare.mace", Rarity.Rare, Appearance.Heavy, "隕鉄のメイス"),
        new("rare.dagger", Rarity.Rare, Appearance.Quick, "黒銀の短剣"),
        new("rare.spear", Rarity.Rare, Appearance.Quick, "紫鋼の槍"),
        new("rare.greatsword", Rarity.Rare, Appearance.Power, "赤銅象嵌の大剣"),
        new("rare.axe", Rarity.Rare, Appearance.Power, "青銅象嵌の片刃斧"),

        new("epic.sword", Rarity.Epic, Appearance.Balanced, "霜脈結晶の片手剣"),
        new("epic.staff", Rarity.Epic, Appearance.Magic, "潮晶環の杖"),
        new("epic.mace", Rarity.Epic, Appearance.Heavy, "重核合金のメイス"),
        new("epic.dagger", Rarity.Epic, Appearance.Quick, "影玻璃の短剣"),
        new("epic.spear", Rarity.Epic, Appearance.Quick, "風紋晶の槍"),
        new("epic.greatsword", Rarity.Epic, Appearance.Power, "熔炉黒鋼の大剣"),
        new("epic.axe", Rarity.Epic, Appearance.Power, "雷導鋼の片刃斧"),

        new("legendary.sword", Rarity.Legendary, Appearance.Balanced, "蝕月の誓剣"),
        new("legendary.staff", Rarity.Legendary, Appearance.Magic, "白樹の継枝"),
        new("legendary.mace", Rarity.Legendary, Appearance.Heavy, "鐘楼の番人"),
        new("legendary.dagger", Rarity.Legendary, Appearance.Quick, "鴉印の鍵刃"),
        new("legendary.spear", Rarity.Legendary, Appearance.Quick, "星針の標"),
        new("legendary.greatsword", Rarity.Legendary, Appearance.Power, "暁門の封剣"),
        new("legendary.axe", Rarity.Legendary, Appearance.Power, "日環の斧"),
    };

    private static readonly Dictionary<Rarity, Sprite[]> Sprites = new();

    public static Sprite Select(D_Eq_StatusData weapon, float statMultiplier, out string key)
    {
        // 丸め前の素早さを基準にし、高レア度にも重い武器の外見を割り当てる。
        int baseSpeed = Mathf.RoundToInt(weapon.Speed / statMultiplier);
        Appearance style = Classify(weapon.Attack, weapon.Magic, baseSpeed);
        var candidates = new List<(string Key, Sprite Icon)>();
        Sprite fallback = null;
        string fallbackKey = "";
        foreach (var entry in Entries)
        {
            if (entry.Rarity != weapon.SeeRarity || (entry.Style != style && entry.Style != Appearance.Balanced))
                continue;

            Sprite icon = FindByName(entry.Rarity, entry.SpriteName);
            if (icon == null)
                continue;

            if (entry.Style == Appearance.Balanced && fallback == null)
            {
                fallback = icon;
                fallbackKey = entry.Key;
            }
            if (entry.Style == style)
                candidates.Add((entry.Key, icon));
        }

        if (candidates.Count == 0)
        {
            key = fallbackKey;
            return fallback;
        }

        var chosen = candidates[UnityEngine.Random.Range(0, candidates.Count)];
        key = chosen.Key;
        return chosen.Icon;
    }

    // 魔力、重い物理武器、速い武器、攻撃寄り、標準の順に判定する。
    private static Appearance Classify(int attack, int magic, int baseSpeed)
    {
        if (magic > 0 && magic >= attack * 1.25f)
            return Appearance.Magic;

        bool attackFocused = attack > 0 && attack >= magic * 1.25f;
        if (attackFocused && baseSpeed <= 3)
            return Appearance.Heavy;
        if (baseSpeed >= 6)
            return Appearance.Quick;
        return attackFocused ? Appearance.Power : Appearance.Balanced;
    }

    public static Sprite FindByKey(Rarity rarity, string key)
    {
        if (string.IsNullOrEmpty(key))
            return null;
        foreach (var entry in Entries)
            if (entry.Rarity == rarity && entry.Key == key)
                return FindByName(rarity, entry.SpriteName);
        return null;
    }

    // 画像キーのない旧セーブは、保存当時の Sprite 名を現在の名前に置き換える。
    public static Sprite FindSavedIconByName(Rarity rarity, string savedName)
    {
        string spriteName = savedName switch
        {
            "ハンマー_試作_修正版" => "ハンマー",
            "メイス_試作" => "メイス",
            "大剣_比率再制作_完成版" => "大剣",
            "斧_片刃版_形状修正版" => "片刃斧",
            "杖_魔石付き_試作" => "魔石の杖",
            "槍_比率再制作_完成版" => "槍",
            "片手剣_新規試作" => "片手剣",
            "片手剣_鉄の剣基準_試作" => "鉄の短剣",
            "熔炉黒鋼の大剣_試作" => "熔炉黒鋼の大剣",
            "重核合金のメイス_修正版" => "重核合金のメイス",
            "重核合金のメイス" => "重核の戦棍",
            "雷導鋼の片刃斧_修正版" => "雷導鋼の片刃斧",
            "雷導鋼の片刃斧" => "雷鋼の戦斧",
            "霜脈結晶の片手剣_試作" => "霜脈結晶の片手剣",
            "風紋晶の槍_試作" => "風紋晶の槍",
            "暁門の封剣_試作" => "暁門の封剣",
            "蝕月の誓剣_試作" => "蝕月の誓剣",
            "月銀の片手剣_試作" => "月銀の片手剣",
            "紫鋼の槍_試作" => "紫鋼の槍",
            "赤銅象嵌の大剣_試作" => "赤銅象嵌の大剣",
            "隕鉄のメイス_修正版" => "隕鉄のメイス",
            "黒銀の短剣_修正版" => "黒銀の短剣",
            "杖_魔石付き" => "魔石の杖",
            "短剣_鉄の剣基準" => "鉄の短剣",
            "斧_片刃版_形状" => "片刃斧",
            "片手剣_新規" => "片手剣",
            "重核合金のメイス_旧版" => "重核の戦棍",
            "雷導鋼の片刃斧_旧版" => "雷鋼の戦斧",
            _ => savedName,
        };
        return FindByName(rarity, spriteName);
    }


    public static Sprite FindByName(Rarity rarity, string spriteName)
    {
        if (!Sprites.TryGetValue(rarity, out var icons))
        {
            icons = Resources.LoadAll<Sprite>($"Im_Equipment/{rarity}");
            Sprites.Add(rarity, icons);
        }
        return Array.Find(icons, icon => icon.name == spriteName);
    }
}
