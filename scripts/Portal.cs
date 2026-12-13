using Godot;
using System;

public partial class Portal : Area3D
{
    [Export] public string Path = "res://scenes/dungeon.tscn";
    [Export] public Control ChooseDungeonUI;
    [Export] public Button Dungeon1Button;
    [Export] public Button Dungeon2Button;
    [Export] public Button Dungeon3Button;
    [Export] public Button CloseButton;

    public override void _Ready()
    {
        BodyEntered += PortalBodyEntered;
        BodyExited += PortalBodyExited;

        if (ChooseDungeonUI != null)
        {
            ChooseDungeonUI.Hide();
        }

        if (Dungeon1Button != null) Dungeon1Button.Pressed += () => EnterDungeon("Dungeon1");
        if (Dungeon2Button != null) Dungeon2Button.Pressed += () => EnterDungeon("Dungeon2");
        if (Dungeon3Button != null) Dungeon3Button.Pressed += () => EnterDungeon("Dungeon3");
        if (CloseButton != null) CloseButton.Pressed += () => ChooseDungeonUI?.Hide();
    }

    private void PortalBodyEntered(Node3D body)
    {
        if (!body.IsInGroup("player")) return;

        RefreshDungeonButtons();
        ChooseDungeonUI?.Show();
    }

    private void PortalBodyExited(Node3D body)
    {
        if (!body.IsInGroup("player")) return;

        ChooseDungeonUI?.Hide();
    }

    private void RefreshDungeonButtons()
    {
        var unlocked = GameManager.Instance?.PlayerProfile?.UnlockedDungeon;

        UpdateButtonState(Dungeon1Button, unlocked == null || unlocked.Contains("Dungeon1"));
        UpdateButtonState(Dungeon2Button, unlocked != null && unlocked.Contains("Dungeon2"));
        UpdateButtonState(Dungeon3Button, unlocked != null && unlocked.Contains("Dungeon3"));
    }

    private static void UpdateButtonState(Button button, bool isUnlocked)
    {
        if (button == null) return;

        button.Disabled = !isUnlocked;
        button.Text = isUnlocked ? "Enter" : "Locked";
    }

    private void EnterDungeon(string dungeonId)
    {
        if (GameManager.Instance?.PlayerProfile?.UnlockedDungeon is { } unlocked && !unlocked.Contains(dungeonId))
        {
            return;
        }

        if (GameManager.Instance?.DungeonRun != null)
        {
            GameManager.Instance.DungeonRun.CurrentDungeon = dungeonId;
        }

        GetTree().ChangeSceneToFile(Path);
    }
}
