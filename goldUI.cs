using Godot;
using System;

public partial class goldUI : Control
{
    public enum GoldSource
    {
        PlayerProfile,
        DungeonRun
    }

    [Export] public GoldSource Source { get; set; }
    [Export] public Label GoldLabel { get; set; }

    public override void _ExitTree()
    {
        if (Source == GoldSource.PlayerProfile)
        {
            GameManager.Instance.PlayerGoldUpdated -= OnGoldUpdated;
        }

        else if (Source == GoldSource.DungeonRun)
        {
            GameManager.Instance.DungeonRunGoldUpdated -= OnGoldUpdated;
        }
    }

    public override void _Ready()
    {
        if (Source == GoldSource.PlayerProfile)
        {
            GameManager.Instance.PlayerGoldUpdated += OnGoldUpdated;
        }
        else if (Source == GoldSource.DungeonRun)
        {
            GameManager.Instance.DungeonRunGoldUpdated += OnGoldUpdated;
        }
        OnGoldUpdated();
    }

    private void OnGoldUpdated()
    {
        if (Source == GoldSource.PlayerProfile)
        {
            GoldLabel.Text = GameManager.Instance.PlayerProfile.BasicCoin.ToString();
        }
        else if (Source == GoldSource.DungeonRun)
        {
            GoldLabel.Text = GameManager.Instance.DungeonRun.AcquiredGold.ToString();
        }
    }
}
