using NUnit.Framework.Interfaces;
using System.Collections.Generic;
using UnityEngine;


namespace App.BaseSystem.DataStores.ScriptableObjects.Status
{
    [CreateAssetMenu(menuName = "ScriptableObject/Data/EquipmentStatus")]
    public class D_Eq_StatusData : BaseData
    {
        public Rarity SeeRarity
        {
            get => rarity;
            set => rarity = value;
        }
        [SerializeField, Header("レア度")]
        private Rarity rarity;

        public enum Weapon_Or_Armor
        {
            Weapon,
            Armor
        }

        public Weapon_Or_Armor SeeWeapon_Or_Armor
        {
            get => weapon_Or_Armor;
            set => weapon_Or_Armor = value;
        }

        [SerializeField, Header("武器か防具")]
        private Weapon_Or_Armor weapon_Or_Armor;

        public enum Attribute
        {
            //上から無、火、水、木、金、土
            None,
            Fire,
            Water,
            Tree,
            Metal,
            Soil,
        }
        public Attribute SeeAttribute//参照時はこれを呼ぶ
        {
            get => attribute;
            set => attribute = value;
        }
        [SerializeField, Header("属性")]
        private Attribute attribute;
        public int MaxHp
        {
            get => maxhp;
            set => maxhp = value;
        }
        [SerializeField, Header("最大耐久度")]
        private int maxhp;

        public int Hp
        {
            get => hp;
            set => hp = Mathf.Clamp(value, 0, maxhp); // 0 <= hp <= maxhp
        }
        //[HideInInspector]
        [SerializeField]
        private int hp;
        public int MaxMp
        {
            get => maxmp;
            set => maxmp = value;
        }
        [SerializeField, Header("最大MP")]
        private int maxmp;

        public int Mp
        {
            get => mp;
            set => mp = Mathf.Clamp(value, 0, maxmp); // 0 <= hp <= maxmp
        }
        [SerializeField]
        private int mp;

        public int Attack
        {
            get => attack;
            set => attack = value;
        }
        [SerializeField, Header("攻撃力")]
        private int attack;

        public int Magic
        {
            get => magic;
            set => magic = value;
        }
        [SerializeField, Header("魔力")]
        private int magic;

        public int Defense
        {
            get => defense;
            set => defense = value;
        }
        [SerializeField, Header("防御力")]
        private int defense;

        public int MagicDefense
        {
            get => magicDefense;
            set => magicDefense = value;
        }
        [SerializeField, Header("魔法防御力")]
        private int magicDefense;

        public int Speed
        {
            get => speed;
            set => speed = value;
        }
        [SerializeField, Header("速度")]
        private int speed;

        public float CriticalRate
        {
            get => criticalRate;
            set => criticalRate = value;
        }
        [SerializeField, Header("クリティカル率")]
        private float criticalRate;

        [SerializeField, Header("アクセサリー1")]
        public D_It_StatusData Accessories1;
        [SerializeField, Header("アクセサリー2")]
        public D_It_StatusData Accessories2;


        [SerializeField, Header("付与スキルリスト(エンチャント)")]
        public List<D_Sk_StatusData> SkillList = new List<D_Sk_StatusData>();

        [SerializeField, Header("受けているスキルバフ")]
        public List<ActiveBuff<D_Sk_StatusData>> ActiveBuffs = new();//スキルバフのデータ管理
        
        [SerializeField, Header("受けているアイテムバフ")]
        public List<ActiveBuff<D_It_StatusData>> ActiveBuffs_It = new();//アイテムバフのデータ管理

        public int Price
        {
            get => price;
            set => price = value;
        }
        [SerializeField, Header("値段")]
        private int price;

        /// <summary>武器のステータスから価格を再計算する。</summary>
        public void RecalculatePriceFromStats()
        {
            Price = Mathf.CeilToInt(MaxHp + MaxMp + Attack + Magic + Defense + MagicDefense + Speed + CriticalRate);
        }

        public enum Abnormalstatus
        {
            None
        }

        [SerializeField, Header("データアイコン画像")]
        public Sprite DataIcon;
        // 鍛冶で選んだ画像の保存用キー。
        public string ForgedIconKey { get; set; }

        // 鍛冶の出来はレア度や命名後の表示名とは独立して保持する。
        public enum Quality { None, Poor, Normal, Good, Skilled, Master, Legendary }
        public Quality SeeQuality { get; set; } // 作成時の品質
        public string OriginalName { get; set; } // 命名前の自動生成名
        public int ForgingScore { get; set; } = -1; // 旧セーブなど点数が不明な場合は-1

        /// <summary>従来の称号と同じ境界で品質を決める。</summary>
        public static Quality GetForgingQuality(int score) => score switch
        {
            >= 60 => Quality.Legendary,
            >= 50 => Quality.Master,
            >= 35 => Quality.Skilled,
            >= 20 => Quality.Good,
            >= 10 => Quality.Normal,
            >= 0 => Quality.Poor,
            _ => Quality.None
        };

        /// <summary>自動命名と旧データの照合で共通の称号を使う。</summary>
        public static string GetWeaponPrefix(Quality quality) => quality switch
        {
            Quality.Legendary => "伝説の",
            Quality.Master => "名工の",
            Quality.Skilled => "熟練の",
            Quality.Good => "良質な",
            Quality.Normal => "普通の",
            Quality.Poor => "粗悪な",
            _ => string.Empty
        };

        [SerializeField, Header("外見")]
        public GameObject Character;
        public GameObject B_Icon;
        // エンチャント解除時に元の値へ戻せるよう、武器作成時の能力値を一度だけ保存する。
        // 現在値とエンチャントを外す際に使う元の値を保存する。
        [System.Serializable]
        public sealed class SaveStats
        {
            public bool HasOriginalStats;
            public int MaxHp, OriginalMaxHp;
            public int Hp, OriginalHp;
            public int MaxMp, OriginalMaxMp;
            public int Mp, OriginalMp;
            public int Attack, OriginalAttack;
            public int Magic, OriginalMagic;
            public int Defense, OriginalDefense;
            public int MagicDefense, OriginalMagicDefense;
            public int Speed, OriginalSpeed;
            public float CriticalRate, OriginalCriticalRate;
        }

        public SaveStats CaptureSaveStats() => new SaveStats
        {
            HasOriginalStats = hasOriginalStats,
            MaxHp = MaxHp, OriginalMaxHp = originalMaxHp,
            Hp = Hp, OriginalHp = originalHp,
            MaxMp = MaxMp, OriginalMaxMp = originalMaxMp,
            Mp = Mp, OriginalMp = originalMp,
            Attack = Attack, OriginalAttack = originalAttack,
            Magic = Magic, OriginalMagic = originalMagic,
            Defense = Defense, OriginalDefense = originalDefense,
            MagicDefense = MagicDefense, OriginalMagicDefense = originalMagicDefense,
            Speed = Speed, OriginalSpeed = originalSpeed,
            CriticalRate = CriticalRate, OriginalCriticalRate = originalCriticalRate,
        };

        public void RestoreSaveStats(SaveStats stats)
        {
            hasOriginalStats = stats.HasOriginalStats;
            MaxHp = stats.MaxHp;
            originalMaxHp = stats.OriginalMaxHp;
            Hp = stats.Hp;
            originalHp = stats.OriginalHp;
            MaxMp = stats.MaxMp;
            originalMaxMp = stats.OriginalMaxMp;
            Mp = stats.Mp;
            originalMp = stats.OriginalMp;
            Attack = stats.Attack;
            originalAttack = stats.OriginalAttack;
            Magic = stats.Magic;
            originalMagic = stats.OriginalMagic;
            Defense = stats.Defense;
            originalDefense = stats.OriginalDefense;
            MagicDefense = stats.MagicDefense;
            originalMagicDefense = stats.OriginalMagicDefense;
            Speed = stats.Speed;
            originalSpeed = stats.OriginalSpeed;
            CriticalRate = stats.CriticalRate;
            originalCriticalRate = stats.OriginalCriticalRate;
        }

        [SerializeField, HideInInspector] private bool hasOriginalStats;
        [SerializeField, HideInInspector] private int originalMaxHp;
        [SerializeField, HideInInspector] private int originalHp;
        [SerializeField, HideInInspector] private int originalMaxMp;
        [SerializeField, HideInInspector] private int originalMp;
        [SerializeField, HideInInspector] private int originalAttack;
        [SerializeField, HideInInspector] private int originalMagic;
        [SerializeField, HideInInspector] private int originalDefense;
        [SerializeField, HideInInspector] private int originalMagicDefense;
        [SerializeField, HideInInspector] private int originalSpeed;
        [SerializeField, HideInInspector] private float originalCriticalRate;

        /// <summary>武器作成時の能力値を保存する。既存値は上書きしない。</summary>
        public void SaveOriginalStats()
        {
            if (hasOriginalStats) return;

            originalMaxHp = MaxHp;
            originalHp = Hp;
            originalMaxMp = MaxMp;
            originalMp = Mp;
            originalAttack = Attack;
            originalMagic = Magic;
            originalDefense = Defense;
            originalMagicDefense = MagicDefense;
            originalSpeed = Speed;
            originalCriticalRate = CriticalRate;
            hasOriginalStats = true;
        }

        /// <summary>保存した能力値へ、スキルリスト内のバフ倍率を適用し直す。</summary>
        public void RecalculateEnchantedStats()
        {
            //SaveOriginalStats();

            float attackMultiplier = 1f;
            float magicMultiplier = 1f;
            float defenseMultiplier = 1f;
            float magicDefenseMultiplier = 1f;
            float speedMultiplier = 1f;
            float criticalMultiplier = 1f;

            if (SkillList != null)
            {
                foreach (D_Sk_StatusData skill in SkillList)
                {
                    if (skill == null || skill.SeeKinds != D_Sk_StatusData.Kinds.Buff) continue;

                    switch (skill.SeeBuff_DeBuff_Kinds)
                    {
                        case D_Sk_StatusData.Buff_DeBuff_Kinds.Attack: attackMultiplier *= skill.Efficacy1; break;
                        case D_Sk_StatusData.Buff_DeBuff_Kinds.Magic: magicMultiplier *= skill.Efficacy1; break;
                        case D_Sk_StatusData.Buff_DeBuff_Kinds.Defense: defenseMultiplier *= skill.Efficacy1; break;
                        case D_Sk_StatusData.Buff_DeBuff_Kinds.MagicDefense: magicDefenseMultiplier *= skill.Efficacy1; break;
                        case D_Sk_StatusData.Buff_DeBuff_Kinds.Speed: speedMultiplier *= skill.Efficacy1; break;
                        case D_Sk_StatusData.Buff_DeBuff_Kinds.Critical: criticalMultiplier *= skill.Efficacy1; break;
                    }
                }
            }

            Attack = Mathf.RoundToInt(originalAttack * attackMultiplier);
            Magic = Mathf.RoundToInt(originalMagic * magicMultiplier);
            Defense = Mathf.RoundToInt(originalDefense * defenseMultiplier);
            MagicDefense = Mathf.RoundToInt(originalMagicDefense * magicDefenseMultiplier);
            Speed = Mathf.RoundToInt(originalSpeed * speedMultiplier);
            CriticalRate = originalCriticalRate * criticalMultiplier;

            // エンチャント後のステータスを売却価格にも反映する。
            RecalculatePriceFromStats();
        }
    }
}