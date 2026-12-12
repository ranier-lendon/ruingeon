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
                    MovementSpeed = 5.2f,
                    StopDistance = 1.5f,
                    DetectionRange = 20.0f,
                    Health = 50.0f,
                    Damage = 6.0f,
                    AttackRange = 1.8f,
                    AttackCooldown = 0.9f,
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
                    MovementSpeed = 5.4f,
                    StopDistance = 1.5f,
                    DetectionRange = 20.0f,
                    Health = 70.0f,
                    Damage = 8.0f,
                    AttackRange = 1.8f,
                    AttackCooldown = 0.9f,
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
                    MovementSpeed = 5.6f,
                    StopDistance = 1.5f,
                    DetectionRange = 20.0f,
                    Health = 90.0f,
                    Damage = 11.0f,
                    AttackRange = 1.8f,
                    AttackCooldown = 0.85f,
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
                    MovementSpeed = 4.2f,
                    StopDistance = 1.5f,
                    DetectionRange = 20.0f,
                    Health = 80.0f,
                    Damage = 10.0f,
                    AttackRange = 1.8f,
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
                    MovementSpeed = 4.3f,
                    StopDistance = 1.5f,
                    DetectionRange = 20.0f,
                    Health = 110.0f,
                    Damage = 13.0f,
                    AttackRange = 1.8f,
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
                    MovementSpeed = 4.5f,
                    StopDistance = 1.5f,
                    DetectionRange = 20.0f,
                    Health = 140.0f,
                    Damage = 16.0f,
                    AttackRange = 1.8f,
                    AttackCooldown = 0.95f,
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
                    MovementSpeed = 4.5f,
                    StopDistance = 1.6f,
                    DetectionRange = 20.0f,
                    Health = 95.0f,
                    Damage = 12.0f,
                    AttackRange = 1.9f,
                    AttackCooldown = 0.95f,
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
                    MovementSpeed = 4.6f,
                    StopDistance = 1.6f,
                    DetectionRange = 20.0f,
                    Health = 130.0f,
                    Damage = 16.0f,
                    AttackRange = 1.9f,
                    AttackCooldown = 0.95f,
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
                    MovementSpeed = 4.8f,
                    StopDistance = 1.6f,
                    DetectionRange = 20.0f,
                    Health = 165.0f,
                    Damage = 20.0f,
                    AttackRange = 1.9f,
                    AttackCooldown = 0.9f,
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
                    MovementSpeed = 3.8f,
                    StopDistance = 1.6f,
                    DetectionRange = 20.0f,
                    Health = 120.0f,
                    Damage = 16.0f,
                    AttackRange = 2.0f,
                    AttackCooldown = 1.25f,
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
                    MovementSpeed = 3.9f,
                    StopDistance = 1.6f,
                    DetectionRange = 20.0f,
                    Health = 160.0f,
                    Damage = 21.0f,
                    AttackRange = 2.0f,
                    AttackCooldown = 1.2f,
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
                    StopDistance = 1.6f,
                    DetectionRange = 20.0f,
                    Health = 200.0f,
                    Damage = 26.0f,
                    AttackRange = 2.0f,
                    AttackCooldown = 1.15f,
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
                    MovementSpeed = 6.2f,
                    StopDistance = 1.5f,
                    DetectionRange = 22.0f,
                    Health = 110.0f,
                    Damage = 14.0f,
                    AttackRange = 1.9f,
                    AttackCooldown = 0.8f,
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
                    MovementSpeed = 6.4f,
                    StopDistance = 1.5f,
                    DetectionRange = 22.0f,
                    Health = 150.0f,
                    Damage = 18.0f,
                    AttackRange = 1.9f,
                    AttackCooldown = 0.78f,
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
                    MovementSpeed = 6.6f,
                    StopDistance = 1.5f,
                    DetectionRange = 22.0f,
                    Health = 190.0f,
                    Damage = 23.0f,
                    AttackRange = 1.9f,
                    AttackCooldown = 0.75f,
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
                    MovementSpeed = 3.6f,
                    StopDistance = 1.2f,
                    DetectionRange = 20.0f,
                    Health = 180.0f,
                    Damage = 20.0f,
                    AttackRange = 1.4f,
                    AttackCooldown = 1.2f,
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
                    MovementSpeed = 3.7f,
                    StopDistance = 1.2f,
                    DetectionRange = 20.0f,
                    Health = 240.0f,
                    Damage = 26.0f,
                    AttackRange = 1.4f,
                    AttackCooldown = 1.15f,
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
                    MovementSpeed = 3.9f,
                    StopDistance = 1.2f,
                    DetectionRange = 20.0f,
                    Health = 310.0f,
                    Damage = 32.0f,
                    AttackRange = 1.4f,
                    AttackCooldown = 1.1f,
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
                    MovementSpeed = 3.0f,
                    StopDistance = 2.0f,
                    DetectionRange = 16.0f,
                    Health = 320.0f,
                    Damage = 28.0f,
                    AttackRange = 2.5f,
                    AttackCooldown = 1.5f,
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
                    MovementSpeed = 3.1f,
                    StopDistance = 2.0f,
                    DetectionRange = 18.0f,
                    Health = 420.0f,
                    Damage = 35.0f,
                    AttackRange = 2.5f,
                    AttackCooldown = 1.45f,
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
                    MovementSpeed = 3.2f,
                    StopDistance = 2.0f,
                    DetectionRange = 20.0f,
                    Health = 540.0f,
                    Damage = 44.0f,
                    AttackRange = 2.5f,
                    AttackCooldown = 1.4f,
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