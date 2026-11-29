using Godot;
using System;
using System.Collections.Generic;

public class DungeonRunState
{
    public string CurrentDungeon { get; set; }
    public int CurrentFloor { get; set; }
    public List<ItemStack> AcquiredItems { get; set; } = new List<ItemStack>();
    public int AcquiredGold { get; set; }

    public void AddItem(string itemName, int amount)
    {
        ItemStack stack = new ItemStack(itemName, amount);
        AcquiredItems.Add(stack);
    }

    public void AddGold(int amount)
    {
        AcquiredGold += amount;
    }

    public DungeonRewards GetRewards()
    {
        return new DungeonRewards 
        {
            Items = AcquiredItems,
            Gold = AcquiredGold,
        };
    }
}

public class DungeonRewards
{
    public List<ItemStack> Items { get; set; } = new();
    public int Gold { get; set; }
    public int BonusExp { get; set; }
}