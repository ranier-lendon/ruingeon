using Godot;
using System;
using System.Collections.Generic;
using GameGlobals;
using WeaponData;

public abstract partial class Weapon : Node
{
    private float _attackTimer = 0f;

    public abstract string Id { get; set; }
    protected WeaponInfo Info { get; set; }
    protected PlayerControl Player { get; set; }
    protected virtual List<IDamageable> Targets { get; set; }

    public override void _Process(double delta)
    {
        if (_attackTimer > 0f)
            _attackTimer -= (float)delta;
    }

    public virtual void Setup(PlayerControl player, string weaponId)
    {
        Player = player;
        if (!string.IsNullOrEmpty(weaponId))
            Id = weaponId;

        if (!string.IsNullOrEmpty(Id) && WeaponDatabase.WeaponList.TryGetValue(Id, out var info))
        {
            Info = info;
        }
    }

    public virtual void Init(WeaponType type)
    {
        if (string.IsNullOrEmpty(Id) || !WeaponDatabase.WeaponList.ContainsKey(Id))
            return;

        Info = WeaponDatabase.WeaponList[Id];

        if (type != Info.Type)
        {
            GD.PushError($"Weapon type {type} does not match weapon type {Info.Type}");
            return;
        }

        Player ??= GetNodeOrNull<PlayerControl>("../../Player");
    }

    public virtual void TryAttack()
    {
        if (Player == null || _attackTimer > 0f) return;
        _attackTimer = 1f / Mathf.Max(0.01f, Player.AttackSpeed);
        OnPlayerAttack();
    }

    public virtual void TryRangeAttack(float chargeTimer)
    {
        if (Player == null || _attackTimer > 0f) return;
        _attackTimer = 1f / Mathf.Max(0.01f, Player.AttackSpeed);
        OnPlayerAttack(chargeTimer);
    }

    protected virtual void OnPlayerAttack() { }
    protected virtual void OnPlayerAttack(float chargeTimer) { }

    protected virtual void AttackMelee()
    {
        if (Player == null || Targets == null) return;

        Targets.RemoveAll(t => t == null || (t is GodotObject go && !GodotObject.IsInstanceValid(go)));

        float damage = Player.Damage;
        float critChance = Player.CritChance;
        float critDamage = Player.CritDamage;
        float armorPenetration = Player.ArmorPenetration;

        foreach (IDamageable target in Targets)
        {
            float finalDamage = DamageCalculator.CalculateDamage(
                damage, armorPenetration, critChance, critDamage, target);

            target.TakeDamage(finalDamage);
        }
    }

    protected virtual void AttackRange(float chargeTimer)
    {
        if (Player == null || Info is not RangeInfo rangeInfo) return;

        Projectile arrow = ProjectileManager.Instance.GetProjectile();

        float chargePercent = Mathf.Clamp(chargeTimer / rangeInfo.MaxChargeTime, 0f, 1f);

        float damage = Mathf.Lerp(Info.Damage, rangeInfo.MaxDamage, chargePercent);
        float maxDistance = Mathf.Lerp(3f, rangeInfo.MaxProjectileDistance, chargePercent);
        float spread = Mathf.Lerp(rangeInfo.MaxSpread, rangeInfo.MinSpread, chargePercent);
        float spreadOffset = Mathf.DegToRad((float)GD.RandRange(-spread, spread));
        Vector3 direction = Player.FacingDirection.Rotated(Vector3.Up, spreadOffset);

        arrow.Setup(
            Player.GlobalPosition + new Vector3(0f, 2f, 0f),
            direction,
            damage,
            Player.CritChance,
            Player.CritDamage,
            Player.ArmorPenetration,
            maxDistance
        );
    }
}