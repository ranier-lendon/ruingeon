using ItemData;
using WeaponData;
using GameGlobals;
using System.Collections.Generic;
using Godot;

public static class ItemLookup
{
    public static string GetGroup(string name)
    {
        if (string.IsNullOrEmpty(name))
        {
            return "";
        }

        if (ItemDatabase.ItemList.ContainsKey(name))
        {
            return "Materials";
        }

        if (WeaponDatabase.WeaponList.TryGetValue(name, out WeaponInfo data))
        {
            switch (data.Type)
            {
                case WeaponType.Melee:
                    return "Sword";
                case WeaponType.Range:
                    return "Bow";
                default:
                    return "Shield";
            }
        }

        return "";
    }

    public static string GetTextureUid(string name, TextureType type)
    {
        if (string.IsNullOrEmpty(name))
        {
            return null;
        }

        switch (type)
        {
            case TextureType.Transparent:
                if (ItemDatabase.ItemList.TryGetValue(name, out ItemInfo data))
                {
                    return data.PathTrans;
                }

                if (WeaponDatabase.WeaponList.TryGetValue(name, out WeaponInfo data))
                {
                    return "";
                }
                break;
            case TextureType.Background:
                if (ItemDatabase.ItemList.TryGetValue(name, out ItemInfo data))
                {
                    return data.PathBg;
                }

                if (WeaponDatabase.WeaponList.TryGetValue(name, out WeaponInfo data))
                {
                    return "";
                }
                break;
            default:
                return "";
        }

        return null;
    }
}