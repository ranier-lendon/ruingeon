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
                "Wooden Sword", new CraftInfo 
                {
                    Name = "Wooden Sword",
                    Materials = new Dictionary<string, int> {},
                }
            },
            {
                "Steel Sword", new CraftInfo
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
                "Iced Wooden Sword", new CraftInfo 
                {
                    Name = "Iced Wooden Sword",
                    Materials = new Dictionary<string, int>
                    {
                        { "Iced Wood", 20 },
                    },
                }
            },
            {
                "Iced Steel Sword", new CraftInfo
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
                "Iced Longsword", new CraftInfo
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
                "Burned Wooden Sword", new CraftInfo 
                {
                    Name = "Burned Wooden Sword",
                    Materials = new Dictionary<string, int>
                    {
                        { "Burned Wood", 20 },
                    },
                }
            },
            {
                "Burned Steel Sword", new CraftInfo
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
                "Burned Longsword", new CraftInfo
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
                "Wooden Bow", new CraftInfo 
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
                "Reinforced Bow", new CraftInfo 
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
                "Iced Wooden Bow", new CraftInfo 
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
                "Iced Reinforced Bow", new CraftInfo 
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
                "Burned Wooden Bow", new CraftInfo 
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
                "Burned Reinforced Bow", new CraftInfo 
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