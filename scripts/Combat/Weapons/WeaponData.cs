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
                    Damage = 20.0f,
                    AttackSpeed = 1f,
                    CritChance = 0f,
                    CritDamage = 1f,
                    ArmorPenetration = 0.0f,
                    PathBG = "",
                    PathTrans = "uid://dn4vvn6bn5737",
                }
            },
            { 
                "Iced Wooden Sword", new MeleeInfo
                {
                    Name = "Iced Wooden Sword",
                    Damage = 20.0f,
                    AttackSpeed = 1f,
                    CritChance = 0f,
                    CritDamage = 1f,
                    ArmorPenetration = 0.0f,
                    PathBG = "",
                    PathTrans = "uid://csm8rlcwgam0f",
                }
            },
            { 
                "Burned Wooden Sword", new MeleeInfo
                {
                    Name = "Burned Wooden Sword",
                    Damage = 20.0f,
                    AttackSpeed = 1f,
                    CritChance = 0f,
                    CritDamage = 1f,
                    ArmorPenetration = 0.0f,
                    PathBG = "",
                    PathTrans = "uid://dvmcxvmxtdm24",
                }
            },
            { 
                "Steel Sword", new MeleeInfo
                {
                    Name = "Steel Sword",
                    Damage = 20.0f,
                    AttackSpeed = 1f,
                    CritChance = 0f,
                    CritDamage = 1f,
                    ArmorPenetration = 0.0f,
                    PathBG = "",
                    PathTrans = "uid://dfep7b0cqpr1j",
                }
            },
            { 
                "Iced Steel Sword", new MeleeInfo
                {
                    Name = "Iced Steel Sword",
                    Damage = 20.0f,
                    AttackSpeed = 1f,
                    CritChance = 0f,
                    CritDamage = 1f,
                    ArmorPenetration = 0.0f,
                    PathBG = "",
                    PathTrans = "uid://dhchypled3x13",
                }
            },
            { 
                "Burned Steel Sword", new MeleeInfo
                {
                    Name = "Burned Steel Sword",
                    Damage = 20.0f,
                    AttackSpeed = 1f,
                    CritChance = 0f,
                    CritDamage = 1f,
                    ArmorPenetration = 0.0f,
                    PathBG = "",
                    PathTrans = "uid://b1vjayvvl15qo",
                }
            },
            { 
                "Longsword", new MeleeInfo
                {
                    Name = "Longsword",
                    Damage = 20.0f,
                    AttackSpeed = 1f,
                    CritChance = 0f,
                    CritDamage = 1f,
                    ArmorPenetration = 0.0f,
                    PathBG = "",
                    PathTrans = "uid://b5eqkl4s4dka8",
                }
            },
            { 
                "Iced Longsword", new MeleeInfo
                {
                    Name = "Iced Longsword",
                    Damage = 20.0f,
                    AttackSpeed = 1f,
                    CritChance = 0f,
                    CritDamage = 1f,
                    ArmorPenetration = 0.0f,
                    PathBG = "",
                    PathTrans = "uid://dkiblvt1ca7l4",
                }
            },
            { 
                "Burned Longsword", new MeleeInfo
                {
                    Name = "Burned Longsword",
                    Damage = 20.0f,
                    AttackSpeed = 1f,
                    CritChance = 0f,
                    CritDamage = 1f,
                    ArmorPenetration = 0.0f,
                    PathBG = "",
                    PathTrans = "uid://bqjteaoxh2hcm",
                }
            },
            { 
                "Wooden Shield", new MeleeInfo
                {
                    Name = "Wooden Shield",
                    Damage = 20.0f,
                    AttackSpeed = 1f,
                    CritChance = 0f,
                    CritDamage = 1f,
                    ArmorPenetration = 0.0f,
                    PathBG = "",
                    PathTrans = "uid://bqytunm8gnba1",
                }
            },
            { 
                "Iced Wooden Shield", new MeleeInfo
                {
                    Name = "Iced Wooden Shield",
                    Damage = 20.0f,
                    AttackSpeed = 1f,
                    CritChance = 0f,
                    CritDamage = 1f,
                    ArmorPenetration = 0.0f,
                    PathBG = "",
                    PathTrans = "uid://d4d54ka1n8okk",
                }
            },
            { 
                "Burned Wooden Shield", new MeleeInfo
                {
                    Name = "Burned Wooden Shield",
                    Damage = 20.0f,
                    AttackSpeed = 1f,
                    CritChance = 0f,
                    CritDamage = 1f,
                    ArmorPenetration = 0.0f,
                    PathBG = "",
                    PathTrans = "uid://deoj1xsbw4yt6",
                }
            },
            { 
                "Knights Shield", new MeleeInfo
                {
                    Name = "Knights Shield",
                    Damage = 20.0f,
                    AttackSpeed = 1f,
                    CritChance = 0f,
                    CritDamage = 1f,
                    ArmorPenetration = 0.0f,
                    PathBG = "",
                    PathTrans = "uid://l43nr30am61t",
                }
            },
            { 
                "Iced Knights Shield", new MeleeInfo
                {
                    Name = "Iced Knights Shield",
                    Damage = 20.0f,
                    AttackSpeed = 1f,
                    CritChance = 0f,
                    CritDamage = 1f,
                    ArmorPenetration = 0.0f,
                    PathBG = "",
                    PathTrans = "uid://cye80ljiymaay",
                }
            },
            { 
                "Burned Knights Shield", new MeleeInfo
                {
                    Name = "Burned Knights Shield",
                    Damage = 20.0f,
                    AttackSpeed = 1f,
                    CritChance = 0f,
                    CritDamage = 1f,
                    ArmorPenetration = 0.0f,
                    PathBG = "",
                    PathTrans = "uid://bcfvndlitlcsu",
                }
            },
            { 
                "Spike Shield", new MeleeInfo
                {
                    Name = "Spike Shield",
                    Damage = 20.0f,
                    AttackSpeed = 1f,
                    CritChance = 0f,
                    CritDamage = 1f,
                    ArmorPenetration = 0.0f,
                    PathBG = "",
                    PathTrans = "uid://c73i2mmo3h123",
                }
            },
            { 
                "Iced Spike Shield", new MeleeInfo
                {
                    Name = "Iced Spike Shield",
                    Damage = 20.0f,
                    AttackSpeed = 1f,
                    CritChance = 0f,
                    CritDamage = 1f,
                    ArmorPenetration = 0.0f,
                    PathBG = "",
                    PathTrans = "uid://ethybqy2avkf",
                }
            },
            { 
                "Burned Spike Shield", new MeleeInfo
                {
                    Name = "Burned Spike Shield",
                    Damage = 20.0f,
                    AttackSpeed = 1f,
                    CritChance = 0f,
                    CritDamage = 1f,
                    ArmorPenetration = 0.0f,
                    PathBG = "",
                    PathTrans = "uid://drne4w5jk86ky",
                }
            },
            { 
                "Wooden Bow", new RangeInfo
                {
                    Name = "Wooden Bow",
                    Damage = 100.0f,
                    MaxDamage = 10.0f,
                    AttackSpeed = 100f,
                    CritChance = 0.1f,
                    CritDamage = 2.0f,
                    ArmorPenetration = 0.0f,
                    MaxChargeTime = 1.0f,
                    MaxProjectileDistance = 120.0f,
                    MinSpread = 1.0f,
                    MaxSpread = 15.0f,
                    PathBG = "uid://b77dl6xi0h5yp",
                    PathTrans = "uid://yghvetn1u65g",
                }
            },
            { 
                "Reinforced Bow", new RangeInfo
                {
                    Name = "Reinforced Bow",
                    Damage = 100.0f,
                    MaxDamage = 10.0f,
                    AttackSpeed = 100f,
                    CritChance = 0.1f,
                    CritDamage = 2.0f,
                    ArmorPenetration = 0.0f,
                    MaxChargeTime = 1.0f,
                    MaxProjectileDistance = 120.0f,
                    MinSpread = 1.0f,
                    MaxSpread = 15.0f,
                    PathBG = "uid://b1hngovfvt8fd",
                    PathTrans = "uid://jqwh1d4gbdl6",
                }
            },
            { 
                "Iced Wooden Bow", new RangeInfo
                {
                    Name = "Iced Wooden Bow",
                    Damage = 100.0f,
                    MaxDamage = 10.0f,
                    AttackSpeed = 100f,
                    CritChance = 0.1f,
                    CritDamage = 2.0f,
                    ArmorPenetration = 0.0f,
                    MaxChargeTime = 1.0f,
                    MaxProjectileDistance = 120.0f,
                    MinSpread = 1.0f,
                    MaxSpread = 15.0f,
                    PathBG = "uid://db2e2bi45tibp",
                    PathTrans = "uid://bu6r371wnqq21",
                }
            },
            { 
                "Iced Reinforced Bow", new RangeInfo
                {
                    Name = "Iced Reinforced Bow",
                    Damage = 100.0f,
                    MaxDamage = 10.0f,
                    AttackSpeed = 100f,
                    CritChance = 0.1f,
                    CritDamage = 2.0f,
                    ArmorPenetration = 0.0f,
                    MaxChargeTime = 1.0f,
                    MaxProjectileDistance = 120.0f,
                    MinSpread = 1.0f,
                    MaxSpread = 15.0f,
                    PathBG = "uid://bsm5i6igox63v",
                    PathTrans = "uid://pgs0hpvvj7ml",
                }
            },
            { 
                "Burned Wooden Bow", new RangeInfo
                {
                    Name = "Burned Wooden Bow",
                    Damage = 100.0f,
                    MaxDamage = 10.0f,
                    AttackSpeed = 100f,
                    CritChance = 0.1f,
                    CritDamage = 2.0f,
                    ArmorPenetration = 0.0f,
                    MaxChargeTime = 1.0f,
                    MaxProjectileDistance = 120.0f,
                    MinSpread = 1.0f,
                    MaxSpread = 15.0f,
                    PathBG = "uid://ct3em3glx5fpw",
                    PathTrans = "uid://btscgjajy4bgg",
                }
            },
            { 
                "Burned Reinforced Bow", new RangeInfo
                {
                    Name = "Burned Reinforced Bow",
                    Damage = 100.0f,
                    MaxDamage = 10.0f,
                    AttackSpeed = 100f,
                    CritChance = 0.1f,
                    CritDamage = 2.0f,
                    ArmorPenetration = 0.0f,
                    MaxChargeTime = 1.0f,
                    MaxProjectileDistance = 120.0f,
                    MinSpread = 1.0f,
                    MaxSpread = 15.0f,
                    PathBG = "uid://csg8mpbka7xcq",
                    PathTrans = "uid://uhxc53txuw5u",
                }
            }
        };
    }
}