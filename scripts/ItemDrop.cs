using Godot;
using System;

public partial class ItemDrop : RigidBody3D
{
    [Export] public Area3D area3D;
    public string ItemID { get; set; }

    public override void _Ready()
    {
        area3D.BodyEntered += OnBodyEntered;
    }

    private void OnBodyEntered(Node body)
    {
        if (body.IsInGroup("player"))
        {
            GD.Print("ItemDrop: Body Entered");
            GameManager.Instance.EmitSignal(GameManager.SignalName.DropCollect, ItemID);
            QueueFree();
        }
    }
}
