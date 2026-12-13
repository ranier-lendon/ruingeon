using Godot;
using System;
using CraftData;
using PotionData;

public partial class GameManager : Node
{
    public static GameManager Instance { get; private set; }

    [Signal] public delegate void DropCollectEventHandler(string itemID);
    [Signal] public delegate void CraftEventHandler(string itemID);
    [Signal] public delegate void PlayerDiedEventHandler();
    [Signal] public delegate void BossDiedEventHandler();
    [Signal] public delegate void DungeonCompleteEventHandler();
    [Signal] public delegate void ShopEventHandler(string itemID);

    public event Action DropCollected;
    public event Action StashUpdated;
    public event Action PlayerGoldUpdated;
    public event Action DungeonRunGoldUpdated;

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
        BossDied += OnBossDied;
        DungeonComplete += OnDungeonComplete;
        Shop += OnShop;

        LoadGame();
    }

    private void InitializePlayer()
    {
        PlayerProfile = new PlayerProfile(
            "Adventurer", 1, 0, 0
        );

        PlayerRuntime = new PlayerRuntime(
            100, 
            new string[]{"Wooden Sword", "Wooden Bow"},
            new string[]{null, null, null}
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
        PlayerGoldUpdated?.Invoke();
    }

    public void ExitDungeon()
    {
        PlayerProfile.AddLoot(DungeonRun.GetRewards());
        DungeonRun = new DungeonRunState("Dungeon1", 4);
        
        PlayerGoldUpdated?.Invoke();
        StashUpdated?.Invoke();
        SaveGame();
        
        GetTree().ChangeSceneToFile(_lobbyPath);
    }

    public void ContinueDungeon()
    {
        DungeonRun.CurrentFloor++;
        GetTree().ChangeSceneToFile(_dungeonPath);
    }

    private void OnPlayerDied()
    {
        GD.Print("Game Manager: Player Died");
        DungeonRun = new DungeonRunState("Dungeon1", 1);
        EmitSignal(SignalName.PlayerDied);
    }

    public void ResetDungeonRun()
    {
        DungeonRun = new DungeonRunState("Dungeon1", 1);
        PlayerRuntime?.ResetHealth();
    }

    private void OnDropCollect(string itemID)
    {
        DungeonRun.AddItem(itemID, 1);
        DropCollected?.Invoke();
    }

    // CRAFTING
    public void OnCraft(string itemID)
    {
        bool canCraft = true;

        if (CraftDatabase.CraftList.TryGetValue(itemID, out CraftInfo info))
        {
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
                        canCraft = false;
                    }
                }
            }
        }
        else
        {
            GD.PrintErr("GameManager: No item with that ID.");
            return;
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

    public void OnShop(string itemID)
    {
        if (PotionDatabase.PotionList.TryGetValue(itemID, out PotionInfo info))
        {
            if (PlayerProfile.BasicCoin >= info.Cost)
            {
                PlayerProfile.BasicCoin -= info.Cost;
                PlayerProfile.AddItem(itemID, 1);
                StashUpdated?.Invoke();
                PlayerGoldUpdated?.Invoke();
                GD.Print("Successfully Bought: " + itemID);
                GD.Print("Game Manager: Inventory: " + string.Join(", ", PlayerProfile.Inventory));
            }
        }
    }

    private void OnBossDied()
    {
        EmitSignal(SignalName.DungeonComplete);
    }

    private void OnDungeonComplete()
    {
        string nextDungeon = DungeonRun?.CurrentDungeon switch
        {
            "Dungeon1" => "Dungeon2",
            "Dungeon2" => "Dungeon3",
            _ => null
        };

        if (!string.IsNullOrEmpty(nextDungeon))
        {
            PlayerProfile?.UnlockDungeon(nextDungeon);
            SaveGame();
        }
    }

    public void ResetHealth()
    {
        PlayerRuntime.ResetHealth();
    }

    public void AddExp(int amount)
    {
        PlayerProfile.AddExp(amount);
    }

    public void DungeonAddGold(int amount)
    {
        DungeonRun.AddGold(amount); // Unahin ito
        DungeonRunGoldUpdated?.Invoke(); // Bago mag-update ng UI
        GD.Print("Game Manager: Dungeon Gold: " + DungeonRun.AcquiredGold);
    }
}