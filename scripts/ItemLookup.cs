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

        if (WeaponDatabase.WeaponList.TryGetValue(name, out WeaponInfo weaponData))
        {
            switch (weaponData.Type)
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
                if (ItemDatabase.ItemList.TryGetValue(name, out ItemInfo itemTransData))
                {
                    return itemTransData.PathTrans;
                }

                if (WeaponDatabase.WeaponList.TryGetValue(name, out WeaponInfo weaponTransData))
                {
                    return weaponTransData.PathTrans;
                }
                break;
            case TextureType.Background:
                if (ItemDatabase.ItemList.TryGetValue(name, out ItemInfo itemBGData))
                {
                    return itemBGData.PathBG;
                }

                if (WeaponDatabase.WeaponList.TryGetValue(name, out WeaponInfo weaponBGData))
                {
                    return weaponBGData.PathBG;
                }
                break;
            default:
                return "";
        }

        return null;
    }
}