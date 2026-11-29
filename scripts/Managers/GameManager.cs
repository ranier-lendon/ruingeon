using Godot;
using System;

public partial class GameManager : Node
{
    public static GameManager Instance { get; private set; }

    [Signal] public delegate void DropCollectEventHandler(string itemID);

    public PlayerProfile PlayerProfile { get; private set; }
    public PlayerRuntime PlayerRuntime { get; private set; }
    public DungeonRunState DungeonRun { get; private set; }

    public override void _Ready()
    {
        Instance = this;
        InitializePlayer();

        PlayerRuntime.Died += OnPlayerDied;
        DropCollect += OnDropCollect;
    }

    private void InitializePlayer()
    {
        PlayerProfile = new PlayerProfile(
            "Adventurer", 1, 0, 0, 0
        );

        PlayerRuntime = new PlayerRuntime(100, new string[]{"Rusty Sword", null}, null);
    }

    public void ExitDungeon()
    {
        PlayerProfile.AddLoot(DungeonRun.GetRewards());
    }

    private void OnPlayerDied()
    {
        GD.Print("Game Manager: Player Died");
    }

    private void OnDropCollect(string itemID)
    {
        GD.Print("Game Manager: Drop Collected: " + itemID);
        DungoenRun.AddItem(itemID);
    }
}