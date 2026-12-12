using System.Collections.Generic;
using GameGlobals;

namespace WeaponData
{
    public class WeaponInfo
    {
        public string Name { get; set; }
        public float Damage { get; set; }
        public float AttackSpeed { get; set; }
        public float CritChance { get; set; }
        public float CritDamage { get; set; }
        public float ArmorPenetration { get; set; }
        public WeaponType Type { get; set; }
        public string PathBG { get; set; }
        public string PathTrans { get; set; }
        public string Model { get; set; }
    }

    public class MeleeInfo : WeaponInfo
    {
        public MeleeInfo()
        {
            Type = WeaponType.Melee;
        }
    }

    public class RangeInfo : WeaponInfo
    {
        public float MaxDamage { get; set; }
        public float MaxChargeTime { get; set; }
        public float MaxProjectileDistance { get; set; }
        public float MinSpread { get; set; }
        public float MaxSpread { get; set; }
        public RangeInfo()
        {
            Type = WeaponType.Range;
        }
    }

    public static class WeaponDatabase
    {
        public static Dictionary<string, WeaponInfo> WeaponList = new Dictionary<string, WeaponInfo>
        {
            { 
                "Wooden Sword", new MeleeInfo
                {
                    Name = "Wooden Sword",
                    Damage = 18.0f,
                    AttackSpeed = 1.2f,
                    CritChance = 0.05f,
                    CritDamage = 1.5f,
                    ArmorPenetration = 0.0f,
                    PathBG = "uid://ckco3wqgfn27k",
                    PathTrans = "uid://dn4vvn6bn5737",
                    Model = "uid://b0wjsp7x365i7",
                }
            },
            { 
                "Iced Wooden Sword", new MeleeInfo
                {
                    Name = "Iced Wooden Sword",
                    Damage = 26.0f,
                    AttackSpeed = 1.25f,
                    CritChance = 0.08f,
                    CritDamage = 1.6f,
                    ArmorPenetration = 2.0f,
                    PathBG = "uid://cbketknf300mw",
                    PathTrans = "uid://csm8rlcwgam0f",
                    Model = "uid://bgu52na7h6peb",
                }
            },
            { 
                "Burned Wooden Sword", new MeleeInfo
                {
                    Name = "Burned Wooden Sword",
                    Damage = 32.0f,
                    AttackSpeed = 1.25f,
                    CritChance = 0.10f,
                    CritDamage = 1.7f,
                    ArmorPenetration = 4.0f,
                    PathBG = "uid://c0h22jro5x0f6",
                    PathTrans = "uid://dvmcxvmxtdm24",
                    Model = "uid://61u44ic1flnd",
                }
            },
            { 
                "Steel Sword", new MeleeInfo
                {
                    Name = "Steel Sword",
                    Damage = 28.0f,
                    AttackSpeed = 1.15f,
                    CritChance = 0.08f,
                    CritDamage = 1.6f,
                    ArmorPenetration = 5.0f,
                    PathBG = "uid://bgask6dsr1ihq",
                    PathTrans = "uid://dfep7b0cqpr1j",
                    Model = "uid://beue6ujl0t0jo",
                }
            },
            { 
                "Iced Steel Sword", new MeleeInfo
                {
                    Name = "Iced Steel Sword",
                    Damage = 38.0f,
                    AttackSpeed = 1.2f,
                    CritChance = 0.12f,
                    CritDamage = 1.75f,
                    ArmorPenetration = 8.0f,
                    PathBG = "uid://4kk7pfeftdmr",
                    PathTrans = "uid://dhchypled3x13",
                    Model = "uid://7l1aiewrksis",
                }
            },
            { 
                "Burned Steel Sword", new MeleeInfo
                {
                    Name = "Burned Steel Sword",
                    Damage = 46.0f,
                    AttackSpeed = 1.2f,
                    CritChance = 0.15f,
                    CritDamage = 1.85f,
                    ArmorPenetration = 10.0f,
                    PathBG = "uid://bp8nvnfq5klgf",
                    PathTrans = "uid://b1vjayvvl15qo",
                    Model = "uid://cd18qeomxbqv7",
                }
            },
            { 
                "Longsword", new MeleeInfo
                {
                    Name = "Longsword",
                    Damage = 42.0f,
                    AttackSpeed = 0.95f,
                    CritChance = 0.12f,
                    CritDamage = 1.8f,
                    ArmorPenetration = 10.0f,
                    PathBG = "uid://cxbajlpp538tc",
                    PathTrans = "uid://b5eqkl4s4dka8",
                    Model = "uid://ctkl8fu552dri",
                }
            },
            { 
                "Iced Longsword", new MeleeInfo
                {
                    Name = "Iced Longsword",
                    Damage = 55.0f,
                    AttackSpeed = 1.0f,
                    CritChance = 0.15f,
                    CritDamage = 1.9f,
                    ArmorPenetration = 14.0f,
                    PathBG = "uid://bgrdte6iv7etv",
                    PathTrans = "uid://dkiblvt1ca7l4",
                    Model = "uid://c40j3dsovy7kf",
                }
            },
            { 
                "Burned Longsword", new MeleeInfo
                {
                    Name = "Burned Longsword",
                    Damage = 68.0f,
                    AttackSpeed = 1.0f,
                    CritChance = 0.18f,
                    CritDamage = 2.0f,
                    ArmorPenetration = 18.0f,
                    PathBG = "uid://biu73bbl20h1n",
                    PathTrans = "uid://bqjteaoxh2hcm",
                    Model = "uid://5bfxs7vnjyv8",
                }
            },
            { 
                "Wooden Bow", new RangeInfo
                {
                    Name = "Wooden Bow",
                    Damage = 12.0f,
                    MaxDamage = 32.0f,
                    AttackSpeed = 1.2f,
                    CritChance = 0.10f,
                    CritDamage = 1.75f,
                    ArmorPenetration = 2.0f,
                    MaxChargeTime = 1.0f,
                    MaxProjectileDistance = 28.0f,
                    MinSpread = 1.5f,
                    MaxSpread = 12.0f,
                    PathBG = "uid://b77dl6xi0h5yp",
                    PathTrans = "uid://yghvetn1u65g",
                    Model = "uid://c3wwo3o04d0al",
                }
            },
            { 
                "Iced Wooden Bow", new RangeInfo
                {
                    Name = "Iced Wooden Bow",
                    Damage = 18.0f,
                    MaxDamage = 46.0f,
                    AttackSpeed = 1.3f,
                    CritChance = 0.12f,
                    CritDamage = 1.85f,
                    ArmorPenetration = 5.0f,
                    MaxChargeTime = 0.95f,
                    MaxProjectileDistance = 32.0f,
                    MinSpread = 1.0f,
                    MaxSpread = 10.0f,
                    PathBG = "uid://db2e2bi45tibp",
                    PathTrans = "uid://bu6r371wnqq21",
                    Model = "uid://csqpw8rkpe14d",
                }
            },
            { 
                "Burned Wooden Bow", new RangeInfo
                {
                    Name = "Burned Wooden Bow",
                    Damage = 22.0f,
                    MaxDamage = 56.0f,
                    AttackSpeed = 1.35f,
                    CritChance = 0.15f,
                    CritDamage = 1.95f,
                    ArmorPenetration = 8.0f,
                    MaxChargeTime = 0.95f,
                    MaxProjectileDistance = 32.0f,
                    MinSpread = 1.0f,
                    MaxSpread = 10.0f,
                    PathBG = "uid://ct3em3glx5fpw",
                    PathTrans = "uid://btscgjajy4bgg",
                    Model = "uid://ch5c4e3nwruev",
                }
            },
            { 
                "Reinforced Bow", new RangeInfo
                {
                    Name = "Reinforced Bow",
                    Damage = 20.0f,
                    MaxDamage = 54.0f,
                    AttackSpeed = 1.3f,
                    CritChance = 0.15f,
                    CritDamage = 2.0f,
                    ArmorPenetration = 8.0f,
                    MaxChargeTime = 1.05f,
                    MaxProjectileDistance = 34.0f,
                    MinSpread = 1.0f,
                    MaxSpread = 10.0f,
                    PathBG = "uid://b1hngovfvt8fd",
                    PathTrans = "uid://jqwh1d4gbdl6",
                    Model = "uid://cpxy47tgs0iul",
                }
            },
            { 
                "Iced Reinforced Bow", new RangeInfo
                {
                    Name = "Iced Reinforced Bow",
                    Damage = 28.0f,
                    MaxDamage = 72.0f,
                    AttackSpeed = 1.4f,
                    CritChance = 0.18f,
                    CritDamage = 2.1f,
                    ArmorPenetration = 12.0f,
                    MaxChargeTime = 1.0f,
                    MaxProjectileDistance = 38.0f,
                    MinSpread = 0.5f,
                    MaxSpread = 8.0f,
                    PathBG = "uid://bsm5i6igox63v",
                    PathTrans = "uid://pgs0hpvvj7ml",
                    Model = "uid://bj7fbn1cpp1lp",
                }
            },
            { 
                "Burned Reinforced Bow", new RangeInfo
                {
                    Name = "Burned Reinforced Bow",
                    Damage = 34.0f,
                    MaxDamage = 86.0f,
                    AttackSpeed = 1.45f,
                    CritChance = 0.22f,
                    CritDamage = 2.25f,
                    ArmorPenetration = 16.0f,
                    MaxChargeTime = 1.0f,
                    MaxProjectileDistance = 40.0f,
                    MinSpread = 0.5f,
                    MaxSpread = 8.0f,
                    PathBG = "uid://csg8mpbka7xcq",
                    PathTrans = "uid://uhxc53txuw5u",
                    Model = "uid://6ckyae1ys72n",
                }
            }
        };
    }
}