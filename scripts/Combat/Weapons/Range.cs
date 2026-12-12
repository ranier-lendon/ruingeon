using Godot;
using WeaponData;
using GameGlobals;

public partial class Range : Weapon
{
    [Export] public override string Id { get; set; }

    protected override void OnPlayerAttack(float chargeTimer)
    {
        AttackRange(chargeTimer);
    }
}