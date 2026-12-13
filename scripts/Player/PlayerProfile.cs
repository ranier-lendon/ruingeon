using Godot;
using System;
using System.Collections.Generic;
using System.Text.Json;

public class PlayerProfile : ISaveable
{
    public string ID => "player_profile";
    
    public event Action<int> ExperienceChanged;

    public string Name { get; set; }
    public int Level { get; set; }
    public int Experience { get; set; }
    public int BasicCoin { get; set; }
    public Dictionary<string, int> Inventory { get; set; } = new Dictionary<string, int>();
    public string[] Equipments { get; set; } = new string[4];
    public List<string> UnlockedDungeon { get; set; } = new List<string> { "Dungeon1" };

    public PlayerProfile(
        string name,
        int level,
        int experience,
        int basicCoin)
    {
        Name = name;
        Level = level;
        Experience = experience;
        BasicCoin = basicCoin;
    }

    public object CaptureState()
    {
        return new Dictionary<string, object>
        {
            {"name", Name},
            {"level", Level},
            {"experience", Experience},
            {"basic_coin", BasicCoin},
            {"inventory", Inventory},
            {"unlocked_dungeon", UnlockedDungeon}
        };
    }

    public void RestoreState(object state)
    {
        var element = (JsonElement)state;
        var data = JsonSerializer.Deserialize<Dictionary<string, JsonElement>>(element.GetRawText());
        Name = data["name"].GetString();
        Level = data["level"].GetInt32();
        Experience = data["experience"].GetInt32();
        BasicCoin = data["basic_coin"].GetInt32();
        Inventory = JsonSerializer.Deserialize<Dictionary<string, int>>(data["inventory"].GetRawText());
        if (data.TryGetValue("unlocked_dungeon", out JsonElement unlockedElement))
        {
            UnlockedDungeon = JsonSerializer.Deserialize<List<string>>(unlockedElement.GetRawText()) ?? new List<string> { "Dungeon1" };
        }
        else
        {
            UnlockedDungeon = new List<string> { "Dungeon1" };
        }
        ExperienceChanged?.Invoke(Experience);
    }

    public void UnlockDungeon(string dungeonId)
    {
        if (string.IsNullOrEmpty(dungeonId)) return;
        if (UnlockedDungeon == null) UnlockedDungeon = new List<string> { "Dungeon1" };

        if (!UnlockedDungeon.Contains(dungeonId))
        {
            UnlockedDungeon.Add(dungeonId);
        }
    }

    public void AddExp(int amount)
    {
        Experience += amount;
        Level = (Experience / 100) + 1;

        ExperienceChanged?.Invoke(Experience);
    }

    public void AddLoot(DungeonRewards loots)
    {
        BasicCoin += loots.Gold;
        Experience += loots.BonusExp;
        ExperienceChanged?.Invoke(Experience);

        if (loots.Items == null)
            return;

        foreach (string key in loots.Items.Keys)
        {
            if (Inventory.ContainsKey(key))
                Inventory[key] += loots.Items[key];
            else
                Inventory.Add(key, loots.Items[key]);
        }
    }

    public void AddItem(string itemName, int amount = 1)
    {
        if (Inventory.ContainsKey(itemName))
            Inventory[itemName] += amount;
        else
            Inventory.Add(itemName, amount);
    }
}