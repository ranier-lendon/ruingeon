using System.Collections.Generic;

namespace ItemData 
{
    public class ItemInfo
    {
        public string Name { get; set; }
        public string PathBG { get; set; }
        public string PathTrans { get; set; }
    }
    /*
    public static String GetPath(string id)
    {
        if (ItemList.ContainsKey(id))
        {
            return ItemList[id].Path;
        }
        return "";
    }

    public static String GetName(string id)
    {
        if (ItemList.ContainsKey(id))
        {
            return ItemList[id].Name;
        }
        return "";
    }*/

    public static class ItemDatabase
    {
        public static Dictionary<string, ItemInfo> ItemList = new Dictionary<string, ItemInfo>
        {
            {
                "Wood", new ItemInfo
                {
                    Name = "Wood",
                    PathBG = "uid://b4tl6c34fdbgm",
                    PathTrans = "uid://bibb4jcko56vu",
                }
            },
            {
                "Iced Wood", new ItemInfo
                {
                    Name = "Iced Wood",
                    PathBG = "uid://ca7dif0aww0tm",
                    PathTrans = "uid://c36s37g1t64p2",
                }
            },
            {
                "Burned Wood", new ItemInfo
                {
                    Name = "Burned Wood",
                    PathBG = "uid://bw7lf3oiq0q8d",
                    PathTrans = "uid://cmhm0nbc1ad2m",
                }
            },
            {
                "Steel", new ItemInfo
                {
                    Name = "Steel",
                    PathBG = "uid://c67fk1ojfkfsg",
                    PathTrans = "uid://d22tovni3vli1",
                }
            },
            {
                "Iced Steel", new ItemInfo
                {
                    Name = "Iced Steel",
                    PathBG = "uid://ci0ppgt8poy6m",
                    PathTrans = "uid://nusqc2yshoe2",
                }
            },
            {
                "Burned Steel", new ItemInfo
                {
                    Name = "Burned Steel",
                    PathBG = "uid://dvyakvejjy6by",
                    PathTrans = "uid://ulb6qiufp77w",
                }
            },
            {
                "Reinforced Steel", new ItemInfo
                {
                    Name = "Reinforced Steel",
                    PathBG = "uid://u3pnux5lcxx1",
                    PathTrans = "uid://bf0ybco8capbq",
                }
            },
            {
                "Iced Reinforced Steel", new ItemInfo
                {
                    Name = "Iced Reinforced Steel",
                    PathBG = "uid://q4utpeqynfy6",
                    PathTrans = "uid://c1nnigvk0f58f",
                }
            },
            {
                "Burned Reinforced Steel", new ItemInfo
                {
                    Name = "Burned Reinforced Steel",
                    PathBG = "uid://cn4sljb3xds6a",
                    PathTrans = "uid://bd2sfks544nx6",
                }
            },
            {
                "String", new ItemInfo
                {
                    Name = "String",
                    PathBG = "uid://dnu3hgsft3pil",
                    PathTrans = "uid://bmqm4oq2ysb88",
                }
            },
            {
                "Iced String", new ItemInfo
                {
                    Name = "Iced String",
                    PathBG = "uid://b8v3juvqigk1v",
                    PathTrans = "uid://thhc4m7ki2y0",
                }
            },
            {
                "Burned String", new ItemInfo
                {
                    Name = "Burned String",
                    PathBG = "uid://dm6vicnptld5e",
                    PathTrans = "uid://dm6vicnptld5e",
                }
            }
        };
    }
}