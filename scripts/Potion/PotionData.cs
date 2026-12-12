using System.Collections.Generic;
using GameGlobals;

namespace PotionData
{
    public class PotionInfo
    {
        public string Name { get; set; }
        public int Cost { get; set; }
        public PotionType Type { get; set; }
        public int StatIncrease { get; set; }
        public string PathBG { get; set; }
        public string PathTrans { get; set; }
    }

    public static class PotionDatabase
    {
        public static Dictionary<string, PotionInfo> PotionList = new Dictionary<string, PotionInfo>
        {
            {
                "Minor Health Potion", new PotionInfo
                {
                    Name = "Minor Health Potion",
                    Cost = 15,
                    Type = PotionType.Health,
                    StatIncrease = 25,
                    PathBG = "uid://b3k43p1mogq1x",
                    PathTrans = "uid://do308p8wsa8q0",
                }
            },
            {
                "Greater Health Potion", new PotionInfo
                {
                    Name = "Greater Health Potion",
                    Cost = 35,
                    Type = PotionType.Health,
                    StatIncrease = 50,
                    PathBG = "uid://pobmigd55gpc",
                    PathTrans = "uid://dpp4kcb6q6wg7",
                }
            },
            {
                "Grand Health Potion", new PotionInfo
                {
                    Name = "Grand Health Potion",
                    Cost = 70,
                    Type = PotionType.Health,
                    StatIncrease = 100,
                    PathBG = "uid://d3itr2j8aufv8",
                    PathTrans = "uid://dmx6qb0e0njg0",
                }
            },
            {
                "Minor Speed Potion", new PotionInfo
                {
                    Name = "Minor Speed Potion",
                    Cost = 20,
                    Type = PotionType.Speed,
                    StatIncrease = 2,
                    PathBG = "uid://j2w4735o8014",
                    PathTrans = "uid://dh0hwdpwf6yub",
                }
            },
            {
                "Greater Speed Potion", new PotionInfo
                {
                    Name = "Greater Speed Potion",
                    Cost = 45,
                    Type = PotionType.Speed,
                    StatIncrease = 4,
                    PathBG = "uid://dkxo5l4odhu4i",
                    PathTrans = "uid://baykfdxku6uww",
                }
            },
            {
                "Grand Speed Potion", new PotionInfo
                {
                    Name = "Grand Speed Potion",
                    Cost = 85,
                    Type = PotionType.Speed,
                    StatIncrease = 6,
                    PathBG = "uid://c7mw8yntafqg7",
                    PathTrans = "uid://cmlpx6a04m46s",
                }
            },
            {
                "Minor Defense Potion", new PotionInfo
                {
                    Name = "Minor Defense Potion",
                    Cost = 20,
                    Type = PotionType.Defense,
                    StatIncrease = 10,
                    PathBG = "uid://cood88n80tk72",
                    PathTrans = "uid://dn8lvf01v73ih",
                }
            },
            {
                "Greater Defense Potion", new PotionInfo
                {
                    Name = "Greater Defense Potion",
                    Cost = 45,
                    Type = PotionType.Defense,
                    StatIncrease = 25,
                    PathBG = "uid://cqfy8ievtg14v",
                    PathTrans = "uid://cqgu7wo6hjryf",
                }
            },
            {
                "Grand Defense Potion", new PotionInfo
                {
                    Name = "Grand Defense Potion",
                    Cost = 85,
                    Type = PotionType.Defense,
                    StatIncrease = 50,
                    PathBG = "uid://7kx3eo2gwrqw",
                    PathTrans = "uid://dyglklhire80e",
                }
            },
            {
                "Minor Damage Potion", new PotionInfo
                {
                    Name = "Minor Damage Potion",
                    Cost = 25,
                    Type = PotionType.Damage,
                    StatIncrease = 8,
                    PathBG = "uid://coq2b3cf1ce0h",
                    PathTrans = "uid://brdwfkht05wpv",
                }
            },
            {
                "Greater Damage Potion", new PotionInfo
                {
                    Name = "Greater Damage Potion",
                    Cost = 55,
                    Type = PotionType.Damage,
                    StatIncrease = 16,
                    PathBG = "uid://c17dn4lix0wyw",
                    PathTrans = "uid://bmhpg3h7kdonj",
                }
            },
            {
                "Grand Damage Potion", new PotionInfo
                {
                    Name = "Grand Damage Potion",
                    Cost = 100,
                    Type = PotionType.Damage,
                    StatIncrease = 28,
                    PathBG = "uid://7ef2nyt2rtsf",
                    PathTrans = "uid://dgbuovfo6bvcw",
                }
            }
        };
    }
}