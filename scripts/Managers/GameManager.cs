using Godot;
using System;
using CraftData;

public partial class GameManager : Node
{
    public static GameManager Instance { get; private set; }

    [Signal] public delegate void DropCollectEventHandler(string itemID);
    [Signal] public delegate void CraftEventHandler(string itemID);

    public event Action DropCollected;
    public event Action StashUpdated;

    public PlayerProfile PlayerProfile { get; private set; }
    public PlayerRuntime PlayerRuntime { get; private set; }
    public DungeonRunState DungeonRun { get; private set; }

    private string _lobbyPath = "uid://bijs4wx0exdv0";
    private string _dungeonPath = "uid://blq0sxgkmlosh";

    public override void _Ready()
    {
        Instance = this;
        InitializePlayer();

        PlayerRuntime.Died += OnPlayerDied;
        DropCollect += OnDropCollect;
        Craft += OnCraft;

        LoadGame();
    }

    private void InitializePlayer()
    {
        PlayerProfile = new PlayerProfile(
            "Adventurer", 1, 0, 0
        );

        PlayerRuntime = new PlayerRuntime(
            100, 
            new string[]{"Rusty Sword", null}, 
            null
        );
        DungeonRun = new DungeonRunState("Dungeon1", 1);
    }

    private void SaveGame()
    {
        SaveManager.Register(PlayerProfile);
        SaveManager.Save();
    }

    private void LoadGame()
    {
        SaveManager.Register(PlayerProfile);
        SaveManager.Load();
    }

    public void ExitDungeon()
    {
        PlayerProfile.AddLoot(DungeonRun.GetRewards());
        GetTree().ChangeSceneToFile(_lobbyPath);
        SaveGame();
        StashUpdated?.Invoke();
        //GD.Print("Game Manager: Inventory: " + string.Join(", ", PlayerProfile.Inventory));
    }

    public void ContinueDungeon()
    {
        DungeonRun.CurrentFloor++;
        GetTree().ChangeSceneToFile(_dungeonPath);
    }

    private void OnPlayerDied()
    {
        GD.Print("Game Manager: Player Died");
    }

    private void OnDropCollect(string itemID)
    {
        GD.Print("Game Manager: Drop Collected: " + itemID);
        DungeonRun.AddItem(itemID, 1);
        DropCollected?.Invoke();
    }

    // CRAFTING
    public void OnCraft(string itemID)
    {
        bool canCraft = true;

        if (!CraftDatabase.CraftList.TryGetValue(itemID, out CraftInfo info))
        {
            GD.PrintErr("No item with that ID.");
            return;
        }

        foreach (var item in info.Materials)
        {
            if (PlayerProfile.Inventory.TryGetValue(item.Key, out int playerStoredAmount))
            {
                if (playerStoredAmount >= item.Value)
                {
                    canCraft = canCraft && true;
                }
                else
                {
                    canCraft = canCraft && false;
                }
            }
        }

        if (canCraft)
        {
            foreach (var item in info.Materials)
            {
                PlayerProfile.Inventory[item.Key] -= item.Value;
            }
            PlayerProfile.AddItem(itemID, 1);
            StashUpdated?.Invoke();
            GD.Print("Successfully Bought: " + itemID);
            GD.Print("Game Manager: Inventory: " + string.Join(", ", PlayerProfile.Inventory));
        }
    }
}