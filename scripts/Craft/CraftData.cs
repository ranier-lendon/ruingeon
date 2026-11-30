using System.Collections.Generic;

namespace CraftData 
{
    public class CraftInfo
    {
        public string Name { get; set; }
        public Dictionary<string, int> Materials { get; set; }
    }

    public static class CraftDatabase
    {
        public static Dictionary<string, CraftInfo> CraftList = new Dictionary<string, CraftInfo>
        {
            {
                "WoodenSword", new CraftInfo 
                {
                    Name = "Wooden Sword",
                    Materials = new Dictionary<string, int> {},
                }
            },
            {
                "SteelSword", new CraftInfo
                {
                    Name = "Steel Sword",
                    Materials = new Dictionary<string, int>
                    {
                        { "Wood", 10 },
                        { "Steel", 10 },
                    },
                }
            },
            {
                "Longsword", new CraftInfo
                {
                    Name = "Longsword",
                    Materials = new Dictionary<string, int>
                    {
                        { "Wood", 30 },
                        { "Reinforced Steel", 10 }
                    }
                }
            },
            {
                "IcedWoodenSword", new CraftInfo 
                {
                    Name = "Iced Wooden Sword",
                    Materials = new Dictionary<string, int>
                    {
                        { "Iced Wood", 20 },
                    },
                }
            },
            {
                "IcedSteelSword", new CraftInfo
                {
                    Name = "Iced Steel Sword",
                    Materials = new Dictionary<string, int>
                    {
                        { "Iced Wood", 10 },
                        { "Iced Steel", 10 },
                    },
                }
            },
            {
                "IcedLongsword", new CraftInfo
                {
                    Name = "Iced Longsword",
                    Materials = new Dictionary<string, int>
                    {
                        { "Iced Wood", 30 },
                        { "Iced Reinforced Steel", 10 }
                    }
                }
            },
            {
                "BurnedWoodenSword", new CraftInfo 
                {
                    Name = "Burned Wooden Sword",
                    Materials = new Dictionary<string, int>
                    {
                        { "Burned Wood", 20 },
                    },
                }
            },
            {
                "BurnedSteelSword", new CraftInfo
                {
                    Name = "Burned Steel Sword",
                    Materials = new Dictionary<string, int>
                    {
                        { "Burned Wood", 10 },
                        { "Burned Steel", 10 },
                    },
                }
            },
            {
                "BurnedLongsword", new CraftInfo
                {
                    Name = "Burned Longsword",
                    Materials = new Dictionary<string, int>
                    {
                        { "Burned Wood", 30 },
                        { "Burned Reinforced Steel", 10 }
                    }
                }
            },
            {
                "WoodenShield", new CraftInfo 
                {
                    Name = "Wooden Shield",
                    Materials = new Dictionary<string, int>
                    {
                        { "Wood", 40 },
                    },
                }
            },
            {
                "KnightsShield", new CraftInfo
                {
                    Name = "Knights Shield",
                    Materials = new Dictionary<string, int>
                    {
                        { "Steel", 15 },
                    },
                }
            },
            {
                "SpikeShield", new CraftInfo
                {
                    Name = "Spike Shield",
                    Materials = new Dictionary<string, int>
                    {
                        { "Wood", 30 },
                        { "Steel", 30 }
                    }
                }
            },
            {
                "IcedWoodenShield", new CraftInfo 
                {
                    Name = "Iced Wooden Shield",
                    Materials = new Dictionary<string, int>
                    {
                        { "Iced Wood", 40 },
                    },
                }
            },
            {
                "IcedKnightsShield", new CraftInfo
                {
                    Name = "Iced Knights Shield",
                    Materials = new Dictionary<string, int>
                    {
                        { "Iced Steel", 15 },
                    },
                }
            },
            {
                "IcedSpikeShield", new CraftInfo
                {
                    Name = "Iced Spike Shield",
                    Materials = new Dictionary<string, int>
                    {
                        { "Iced Wood", 30 },
                        { "Iced Steel", 30 }
                    }
                }
            },
            {
                "BurnedWoodenShield", new CraftInfo 
                {
                    Name = "Burned Wooden Shield",
                    Materials = new Dictionary<string, int>
                    {
                        { "Burned Wood", 40 },
                    },
                }
            },
            {
                "BurnedKnightsShield", new CraftInfo
                {
                    Name = "Burned Knights Shield",
                    Materials = new Dictionary<string, int>
                    {
                        { "Burned Steel", 15 },
                    },
                }
            },
            {
                "BurnedSpikeShield", new CraftInfo
                {
                    Name = "Burned Spike Shield",
                    Materials = new Dictionary<string, int>
                    {
                        { "Burned Wood", 30 },
                        { "Burned Steel", 30 }
                    }
                }
            },
            {
                "WoodenBow", new CraftInfo 
                {
                    Name = "Wooden Bow",
                    Materials = new Dictionary<string, int>
                    {
                        { "String", 2 },
                        { "Wood", 20 }
                    },
                }
            },
            {
                "ReinforcedBow", new CraftInfo 
                {
                    Name = "Reinforced Bow",
                    Materials = new Dictionary<string, int>
                    {
                        { "String", 5 },
                        { "Reinforced Steel", 10 }
                    },
                }
            },
            {
                "IcedWoodenBow", new CraftInfo 
                {
                    Name = "Iced Wooden Bow",
                    Materials = new Dictionary<string, int>
                    {
                        { "Iced String", 2 },
                        { "Iced Wood", 20 }
                    },
                }
            },
            {
                "IcedReinforcedBow", new CraftInfo 
                {
                    Name = "Iced Reinforced Bow",
                    Materials = new Dictionary<string, int>
                    {
                        { "Iced String", 5 },
                        { "Iced Reinforced Steel", 20 }
                    },
                }
            },
            {
                "BurnedWoodenBow", new CraftInfo 
                {
                    Name = "Burned Wooden Bow",
                    Materials = new Dictionary<string, int>
                    {
                        { "Burned String", 2 },
                        { "Burned Wood", 20 }
                    },
                }
            },
            {
                "BurnedReinforcedBow", new CraftInfo 
                {
                    Name = "Burned Reinforced Bow",
                    Materials = new Dictionary<string, int>
                    {
                        { "Burned String", 5 },
                        { "Burned Reinforced Steel", 20 }
                    },
                }
            },
        };
    }
}