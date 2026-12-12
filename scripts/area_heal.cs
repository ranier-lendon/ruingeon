using Godot;
using System;

public partial class area_heal : Area3D
{
    [Export] private float healAmount = 25f;

    private bool _isTriggered = false;

    public override void _Ready()
    {
        BodyEntered += OnBodyEntered;
    }

    private void OnBodyEntered(Node3D body)
    {
        if (body.IsInGroup("player") && !_isTriggered)
        {
            GameManager.Instance?.PlayerRuntime?.Heal(healAmount);
            _isTriggered = true;
        }
    }
}
