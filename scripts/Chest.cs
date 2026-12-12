using Godot;
using System;

public partial class Chest : Area3D
{
    public override void _Ready()
    {
        BodyEntered += OnBodyEntered;
    }

    private void OnBodyEntered(Node body)
    {
        int gold = GD.RandRange(50, 100);
        if (body.IsInGroup("player"))
        {
            GameManager.Instance.DungeonAddGold(gold);
            GD.Print("Player found a chest with " + gold + " gold.");
            QueueFree();
        }
    }
}
