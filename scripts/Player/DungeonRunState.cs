using Godot;
using System;
using System.Collections.Generic;

public class DungeonRunState
{
    public string CurrentDungeon { get; set; }
    public int CurrentFloor { get; set; }
    public Dictionary<string, int> AcquiredItems { get; set; }
    public int AcquiredGold { get; set; }

    public DungeonRunState(string currentDungeon, int currentFloor)
    {
        CurrentDungeon = currentDungeon;
        CurrentFloor = currentFloor;
        AcquiredItems = new Dictionary<string, int>();
        AcquiredGold = 0;
    }

    public void AddItem(string itemName, int amount)
    {
        if (AcquiredItems.ContainsKey(itemName))
        {
            AcquiredItems[itemName] += amount;
        }
        else
        {
            AcquiredItems.Add(itemName, amount);
        }
    }

    public void AddGold(int amount)
    {
        AcquiredGold += amount;
        GD.Print("Dungeon Run: Gold: " + AcquiredGold);
    }

    public DungeonRewards GetRewards()
    {
        return new DungeonRewards 
        {
            Items = AcquiredItems,
            Gold = AcquiredGold,
            BonusExp = 50,
        };
    }
}

public class DungeonRewards
{
    public Dictionary<string, int> Items { get; set; } = new();
    public int Gold { get; set; }
    public int BonusExp { get; set; }
}