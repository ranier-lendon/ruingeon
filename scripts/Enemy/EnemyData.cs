/*
    Enemy Data
    ID = {
        Name = String
        Model = UID
        MovementSpeed = Float
        StopDistance = Float
        DetectionRange = Float
        Damage = Float
        AttackRange = Float
        AttackCooldown = Float
    }
*/

using System.Collections.Generic;

namespace EnemyData 
{
    public class Drop
    {
        public string ItemID { get; set; }
        public float DropChance { get; set; }
        public int MinAmount { get; set; }
        public int MaxAmount { get; set; }
    }
    
    public class EnemyInfo
    {
        public string Name { get; set; }
        public string Model { get; set; }
        public float MovementSpeed { get; set; }
        public float StopDistance { get; set; }
        public float DetectionRange { get; set; }
        public float Health { get; set; }
        public float Damage { get; set; }
        public float AttackRange { get; set; }
        public float AttackCooldown { get; set; }
        public float WalkAnimationSpeed { get; set; }
        public float AttackAnimationSpeed { get; set; }
        public float AnimationBlendTime { get; set; }
        public Drop[] Drops { get; set; }
    }
    
    public static class EnemyDatabase
    {
        public static Dictionary<string, EnemyInfo> EnemyList = new Dictionary<string, EnemyInfo>
        {
            {
                "Goblin", new EnemyInfo
                {
                    Name = "Goblin",
                    Model = "uid://b83enatfa1d1f",
                    MovementSpeed = 4.0f,
                    StopDistance = 1.2f,
                    DetectionRange = 20.0f,
                    Health = 100.0f,
                    Damage = 10.0f,
                    AttackRange = 1.2f,
                    AttackCooldown = 1.0f,
                    WalkAnimationSpeed = 1.0f,
                    AttackAnimationSpeed = 1.0f,
                    AnimationBlendTime = 0.2f,
                    Drops = new Drop[]
                    {
                        new Drop
                        {
                            ItemID = "String",
                            DropChance = 1.0f,
                            MinAmount = 1,
                            MaxAmount = 5,
                        },
                    },
                }
            },
            {
                "GoblinIced", new EnemyInfo
                {
                    Name = "Iced Goblin",
                    Model = "uid://c4o4pdm86w48",
                    MovementSpeed = 4.0f,
                    StopDistance = 1.2f,
                    DetectionRange = 20.0f,
                    Health = 100.0f,
                    Damage = 10.0f,
                    AttackRange = 1.2f,
                    AttackCooldown = 1.0f,
                    WalkAnimationSpeed = 1.0f,
                    AttackAnimationSpeed = 1.0f,
                    AnimationBlendTime = 0.2f,
                    Drops = new Drop[]
                    {
                        new Drop
                        {
                            ItemID = "Iced String",
                            DropChance = 1.0f,
                            MinAmount = 1,
                            MaxAmount = 5,
                        },
                    },
                }
            },
            {
                "GoblinBurned", new EnemyInfo
                {
                    Name = "Burned Goblin",
                    Model = "uid://c11r37cwpnal0",
                    MovementSpeed = 4.0f,
                    StopDistance = 1.2f,
                    DetectionRange = 20.0f,
                    Health = 100.0f,
                    Damage = 10.0f,
                    AttackRange = 1.2f,
                    AttackCooldown = 1.0f,
                    WalkAnimationSpeed = 1.0f,
                    AttackAnimationSpeed = 1.0f,
                    AnimationBlendTime = 0.2f,
                    Drops = new Drop[]
                    {
                        new Drop
                        {
                            ItemID = "Burned String",
                            DropChance = 1.0f,
                            MinAmount = 1,
                            MaxAmount = 5,
                        },
                    },
                }
            },
            {
                "Puglin", new EnemyInfo
                {
                    Name = "Puglin",
                    Model = "uid://b6jb2yfvkaifv",
                    MovementSpeed = 4.0f,
                    StopDistance = 1.2f,
                    DetectionRange = 20.0f,
                    Health = 100.0f,
                    Damage = 10.0f,
                    AttackRange = 1.2f,
                    AttackCooldown = 1.0f,
                    WalkAnimationSpeed = 1.0f,
                    AttackAnimationSpeed = 1.0f,
                    AnimationBlendTime = 0.2f,
                    Drops = new Drop[]
                    {
                        new Drop
                        {
                            ItemID = "Wood",
                            DropChance = 1.0f,
                            MinAmount = 1,
                            MaxAmount = 5,
                        },
                    },
                }
            },
            {
                "PuglinIced", new EnemyInfo
                {
                    Name = "Iced Puglin",
                    Model = "uid://bhpaclf578i4d",
                    MovementSpeed = 4.0f,
                    StopDistance = 1.2f,
                    DetectionRange = 20.0f,
                    Health = 100.0f,
                    Damage = 10.0f,
                    AttackRange = 1.2f,
                    AttackCooldown = 1.0f,
                    WalkAnimationSpeed = 1.0f,
                    AttackAnimationSpeed = 1.0f,
                    AnimationBlendTime = 0.2f,
                    Drops = new Drop[]
                    {
                        new Drop
                        {
                            ItemID = "Iced Wood",
                            DropChance = 1.0f,
                            MinAmount = 1,
                            MaxAmount = 5,
                        },
                    },
                }
            },
            {
                "PuglinBurned", new EnemyInfo
                {
                    Name = "Burned Puglin",
                    Model = "uid://b2nsro8jlalsw",
                    MovementSpeed = 4.0f,
                    StopDistance = 1.2f,
                    DetectionRange = 20.0f,
                    Health = 100.0f,
                    Damage = 10.0f,
                    AttackRange = 1.2f,
                    AttackCooldown = 1.0f,
                    WalkAnimationSpeed = 1.0f,
                    AttackAnimationSpeed = 1.0f,
                    AnimationBlendTime = 0.2f,
                    Drops = new Drop[]
                    {
                        new Drop
                        {
                            ItemID = "Burned Wood",
                            DropChance = 1.0f,
                            MinAmount = 1,
                            MaxAmount = 5,
                        },
                    },
                }
            },
            {
                "SkeletonSwordsman", new EnemyInfo
                {
                    Name = "Skeleton Swordsman",
                    Model = "uid://wgxnm1ofiuyw",
                    MovementSpeed = 4.0f,
                    StopDistance = 1.2f,
                    DetectionRange = 20.0f,
                    Health = 100.0f,
                    Damage = 10.0f,
                    AttackRange = 1.2f,
                    AttackCooldown = 1.0f,
                    WalkAnimationSpeed = 1.0f,
                    AttackAnimationSpeed = 1.0f,
                    AnimationBlendTime = 0.2f,
                    Drops = new Drop[]
                    {
                        new Drop
                        {
                            ItemID = "Wood",
                            DropChance = 1.0f,
                            MinAmount = 1,
                            MaxAmount = 5,
                        },
                        new Drop
                        {
                            ItemID = "Steel",
                            DropChance = 1.0f,
                            MinAmount = 1,
                            MaxAmount = 5,
                        },
                    },
                }
            },
            {
                "SkeletonSwordsmanIced", new EnemyInfo
                {
                    Name = "Iced Skeleton Swordsman",
                    Model = "uid://dqbj0gum8wng0",
                    MovementSpeed = 4.0f,
                    StopDistance = 1.2f,
                    DetectionRange = 20.0f,
                    Health = 100.0f,
                    Damage = 10.0f,
                    AttackRange = 1.2f,
                    AttackCooldown = 1.0f,
                    WalkAnimationSpeed = 1.0f,
                    AttackAnimationSpeed = 1.0f,
                    AnimationBlendTime = 0.2f,
                    Drops = new Drop[]
                    {
                        new Drop
                        {
                            ItemID = "Iced Wood",
                            DropChance = 1.0f,
                            MinAmount = 1,
                            MaxAmount = 5,
                        },
                        new Drop
                        {
                            ItemID = "Iced Steel",
                            DropChance = 1.0f,
                            MinAmount = 1,
                            MaxAmount = 5,
                        },
                    },
                }
            },
            {
                "SkeletonSwordsmanBurned", new EnemyInfo
                {
                    Name = "Burned Skeleton Swordsman",
                    Model = "uid://bsleuyxrdwnkr",
                    MovementSpeed = 4.0f,
                    StopDistance = 1.2f,
                    DetectionRange = 20.0f,
                    Health = 100.0f,
                    Damage = 10.0f,
                    AttackRange = 1.2f,
                    AttackCooldown = 1.0f,
                    WalkAnimationSpeed = 1.0f,
                    AttackAnimationSpeed = 1.0f,
                    AnimationBlendTime = 0.2f,
                    Drops = new Drop[]
                    {
                        new Drop
                        {
                            ItemID = "Burned Wood",
                            DropChance = 1.0f,
                            MinAmount = 1,
                            MaxAmount = 5,
                        },
                        new Drop
                        {
                            ItemID = "Burned Steel",
                            DropChance = 1.0f,
                            MinAmount = 1,
                            MaxAmount = 5,
                        },
                    },
                }
            },
            {
                "SkeletonAxeman", new EnemyInfo
                {
                    Name = "Skeleton Axeman",
                    Model = "uid://u63obpat4qvm",
                    MovementSpeed = 4.0f,
                    StopDistance = 1.2f,
                    DetectionRange = 20.0f,
                    Health = 100.0f,
                    Damage = 10.0f,
                    AttackRange = 1.2f,
                    AttackCooldown = 1.0f,
                    WalkAnimationSpeed = 1.0f,
                    AttackAnimationSpeed = 1.0f,
                    AnimationBlendTime = 0.2f,
                    Drops = new Drop[]
                    {
                        new Drop
                        {
                            ItemID = "Wood",
                            DropChance = 1.0f,
                            MinAmount = 1,
                            MaxAmount = 5,
                        },
                        new Drop
                        {
                            ItemID = "Steel",
                            DropChance = 1.0f,
                            MinAmount = 1,
                            MaxAmount = 5,
                        },
                    },
                }
            },
            {
                "SkeletonAxemanIced", new EnemyInfo
                {
                    Name = "Iced Skeleton Axeman",
                    Model = "uid://m8f37vrk8b6x",
                    MovementSpeed = 4.0f,
                    StopDistance = 1.2f,
                    DetectionRange = 20.0f,
                    Health = 100.0f,
                    Damage = 10.0f,
                    AttackRange = 1.2f,
                    AttackCooldown = 1.0f,
                    WalkAnimationSpeed = 1.0f,
                    AttackAnimationSpeed = 1.0f,
                    AnimationBlendTime = 0.2f,
                    Drops = new Drop[]
                    {
                        new Drop
                        {
                            ItemID = "Iced Wood",
                            DropChance = 1.0f,
                            MinAmount = 1,
                            MaxAmount = 5,
                        },
                        new Drop
                        {
                            ItemID = "Iced Steel",
                            DropChance = 1.0f,
                            MinAmount = 1,
                            MaxAmount = 5,
                        },
                    },
                }
            },
            {
                "SkeletonAxemanBurned", new EnemyInfo
                {
                    Name = "Burned Skeleton Axeman",
                    Model = "uid://jhnoy24cbgir",
                    MovementSpeed = 4.0f,
                    StopDistance = 1.2f,
                    DetectionRange = 20.0f,
                    Health = 100.0f,
                    Damage = 10.0f,
                    AttackRange = 1.2f,
                    AttackCooldown = 1.0f,
                    WalkAnimationSpeed = 1.0f,
                    AttackAnimationSpeed = 1.0f,
                    AnimationBlendTime = 0.2f,
                    Drops = new Drop[]
                    {
                        new Drop
                        {
                            ItemID = "Burned Wood",
                            DropChance = 1.0f,
                            MinAmount = 1,
                            MaxAmount = 5,
                        },
                        new Drop
                        {
                            ItemID = "Burned Steel",
                            DropChance = 1.0f,
                            MinAmount = 1,
                            MaxAmount = 5,
                        },
                    },
                }
            },
            {
                "Werewolf", new EnemyInfo
                {
                    Name = "Werewolf",
                    Model = "uid://bjhsic1hv48ss",
                    MovementSpeed = 4.0f,
                    StopDistance = 1.2f,
                    DetectionRange = 20.0f,
                    Health = 100.0f,
                    Damage = 10.0f,
                    AttackRange = 1.2f,
                    AttackCooldown = 1.0f,
                    WalkAnimationSpeed = 1.0f,
                    AttackAnimationSpeed = 1.0f,
                    AnimationBlendTime = 0.2f,
                    Drops = new Drop[]
                    {
                        new Drop
                        {
                            ItemID = "String",
                            DropChance = 1.0f,
                            MinAmount = 1,
                            MaxAmount = 5,
                        },
                    },
                }
            },
            {
                "WerewolfIced", new EnemyInfo
                {
                    Name = "Iced Werewolf",
                    Model = "uid://bk6v6q3tvucpr",
                    MovementSpeed = 4.0f,
                    StopDistance = 1.2f,
                    DetectionRange = 20.0f,
                    Health = 100.0f,
                    Damage = 10.0f,
                    AttackRange = 1.2f,
                    AttackCooldown = 1.0f,
                    WalkAnimationSpeed = 1.0f,
                    AttackAnimationSpeed = 1.0f,
                    AnimationBlendTime = 0.2f,
                    Drops = new Drop[]
                    {
                        new Drop
                        {
                            ItemID = "Iced String",
                            DropChance = 1.0f,
                            MinAmount = 1,
                            MaxAmount = 5,
                        },
                    },
                }
            },
            {
                "WerewolfBurned", new EnemyInfo
                {
                    Name = "Burned Werewolf",
                    Model = "uid://1fcdgc0qx33c",
                    MovementSpeed = 4.0f,
                    StopDistance = 1.2f,
                    DetectionRange = 20.0f,
                    Health = 100.0f,
                    Damage = 10.0f,
                    AttackRange = 1.2f,
                    AttackCooldown = 1.0f,
                    WalkAnimationSpeed = 1.0f,
                    AttackAnimationSpeed = 1.0f,
                    AnimationBlendTime = 0.2f,
                    Drops = new Drop[]
                    {
                        new Drop
                        {
                            ItemID = "Burned String",
                            DropChance = 1.0f,
                            MinAmount = 1,
                            MaxAmount = 5,
                        },
                    },
                }
            },
            {
                "DemonKnight", new EnemyInfo
                {
                    Name = "Demon Knight",
                    Model = "uid://dut3triy5htv5",
                    MovementSpeed = 4.0f,
                    StopDistance = 1.2f,
                    DetectionRange = 20.0f,
                    Health = 100.0f,
                    Damage = 10.0f,
                    AttackRange = 1.2f,
                    AttackCooldown = 1.0f,
                    WalkAnimationSpeed = 1.0f,
                    AttackAnimationSpeed = 1.0f,
                    AnimationBlendTime = 0.2f,
                    Drops = new Drop[]
                    {
                        new Drop
                        {
                            ItemID = "Reinforced Steel",
                            DropChance = 1.0f,
                            MinAmount = 1,
                            MaxAmount = 5,
                        },
                    },
                }
            },
            {
                "DemonKnightIced", new EnemyInfo
                {
                    Name = "Iced Demon Knight",
                    Model = "uid://cbvci7flwok6l",
                    MovementSpeed = 4.0f,
                    StopDistance = 1.2f,
                    DetectionRange = 20.0f,
                    Health = 100.0f,
                    Damage = 10.0f,
                    AttackRange = 1.2f,
                    AttackCooldown = 1.0f,
                    WalkAnimationSpeed = 1.0f,
                    AttackAnimationSpeed = 1.0f,
                    AnimationBlendTime = 0.2f,
                    Drops = new Drop[]
                    {
                        new Drop
                        {
                            ItemID = "Iced Reinforced Steel",
                            DropChance = 1.0f,
                            MinAmount = 1,
                            MaxAmount = 5,
                        },
                    },
                }
            },
            {
                "DemonKnightBurned", new EnemyInfo
                {
                    Name = "Burned Demon Knight",
                    Model = "uid://pydg46hf0iq8",
                    MovementSpeed = 4.0f,
                    StopDistance = 1.2f,
                    DetectionRange = 20.0f,
                    Health = 100.0f,
                    Damage = 10.0f,
                    AttackRange = 1.2f,
                    AttackCooldown = 1.0f,
                    WalkAnimationSpeed = 1.0f,
                    AttackAnimationSpeed = 1.0f,
                    AnimationBlendTime = 0.2f,
                    Drops = new Drop[]
                    {
                        new Drop
                        {
                            ItemID = "Burned Reinforced Steel",
                            DropChance = 1.0f,
                            MinAmount = 1,
                            MaxAmount = 5,
                        },
                    },
                }
            },
            {
                "Behemoth", new EnemyInfo
                {
                    Name = "Behemoth",
                    Model = "uid://ti0e25au71qa",
                    MovementSpeed = 4.0f,
                    StopDistance = 1.2f,
                    DetectionRange = 20.0f,
                    Health = 100.0f,
                    Damage = 10.0f,
                    AttackRange = 1.2f,
                    AttackCooldown = 1.0f,
                    WalkAnimationSpeed = 1.0f,
                    AttackAnimationSpeed = 1.0f,
                    AnimationBlendTime = 0.2f,
                    Drops = new Drop[]
                    {
                        new Drop
                        {
                            ItemID = "Wood",
                            DropChance = 1.0f,
                            MinAmount = 1,
                            MaxAmount = 5,
                        },
                        new Drop
                        {
                            ItemID = "String",
                            DropChance = 1.0f,
                            MinAmount = 1,
                            MaxAmount = 5,
                        },
                        new Drop
                        {
                            ItemID = "Steel",
                            DropChance = 1.0f,
                            MinAmount = 1,
                            MaxAmount = 5,
                        },
                        new Drop
                        {
                            ItemID = "Reinforced Steel",
                            DropChance = 1.0f,
                            MinAmount = 1,
                            MaxAmount = 5,
                        },
                    },
                }
            },
            {
                "BehemothIced", new EnemyInfo
                {
                    Name = "Iced Behemoth",
                    Model = "uid://cuga7nsx0ljup",
                    MovementSpeed = 4.0f,
                    StopDistance = 1.2f,
                    DetectionRange = 20.0f,
                    Health = 100.0f,
                    Damage = 10.0f,
                    AttackRange = 1.2f,
                    AttackCooldown = 1.0f,
                    WalkAnimationSpeed = 1.0f,
                    AttackAnimationSpeed = 1.0f,
                    AnimationBlendTime = 0.2f,
                    Drops = new Drop[]
                    {
                        new Drop
                        {
                            ItemID = "Iced Wood",
                            DropChance = 1.0f,
                            MinAmount = 1,
                            MaxAmount = 5,
                        },
                        new Drop
                        {
                            ItemID = "Iced String",
                            DropChance = 1.0f,
                            MinAmount = 1,
                            MaxAmount = 5,
                        },
                        new Drop
                        {
                            ItemID = "Iced Steel",
                            DropChance = 1.0f,
                            MinAmount = 1,
                            MaxAmount = 5,
                        },
                        new Drop
                        {
                            ItemID = "Iced Reinforced Steel",
                            DropChance = 1.0f,
                            MinAmount = 1,
                            MaxAmount = 5,
                        },
                    },
                }
            },
            {
                "BehemothBurned", new EnemyInfo
                {
                    Name = "Burned Behemoth",
                    Model = "uid://ct8yklv2w7k3m",
                    MovementSpeed = 4.0f,
                    StopDistance = 1.2f,
                    DetectionRange = 20.0f,
                    Health = 100.0f,
                    Damage = 10.0f,
                    AttackRange = 1.2f,
                    AttackCooldown = 1.0f,
                    WalkAnimationSpeed = 1.0f,
                    AttackAnimationSpeed = 1.0f,
                    AnimationBlendTime = 0.2f,
                    Drops = new Drop[]
                    {
                        new Drop
                        {
                            ItemID = "Burned Wood",
                            DropChance = 1.0f,
                            MinAmount = 1,
                            MaxAmount = 5,
                        },
                        new Drop
                        {
                            ItemID = "Burned String",
                            DropChance = 1.0f,
                            MinAmount = 1,
                            MaxAmount = 5,
                        },
                        new Drop
                        {
                            ItemID = "Burned Steel",
                            DropChance = 1.0f,
                            MinAmount = 1,
                            MaxAmount = 5,
                        },
                        new Drop
                        {
                            ItemID = "Burned Reinforced Steel",
                            DropChance = 1.0f,
                            MinAmount = 1,
                            MaxAmount = 5,
                        },
                    },
                }
            },
        };
    }
}