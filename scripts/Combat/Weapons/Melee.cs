using Godot;
using System.Collections.Generic;
using WeaponData;
using GameGlobals;

public partial class Melee : Weapon
{
    [Export] public override string Id { get; set; }
    [Export] public float HitDelay = 0.5f;

    private Area3D _hurtBox;
    protected override List<IDamageable> Targets { get; set; } = new();

    private float _hitTimer = 0f;
    private bool _pendingHit = false;

    public override void Setup(PlayerControl player, string weaponId)
    {
        base.Setup(player, weaponId);

        var playerHurtBox = Player?.MeleeHurtBox
            ?? Player?.GetNodeOrNull<Area3D>("Visuals/HurtBox")
            ?? Player?.GetNodeOrNull<Area3D>("HurtBox");

        BindHurtBox(playerHurtBox);
    }

    public override void _ExitTree()
    {
        if (_hurtBox != null && GodotObject.IsInstanceValid(_hurtBox))
        {
            _hurtBox.BodyEntered -= OnHurtBoxBodyEntered;
            _hurtBox.BodyExited -= OnHurtBoxBodyExited;
        }
    }

    public override void _Process(double delta)
    {
        base._Process(delta);

        if (!_pendingHit) return;

        if (Player == null || Player.IsDashing)
        {
            _pendingHit = false;
            _hitTimer = 0f;
            return;
        }

        _hitTimer -= (float)delta;
        if (_hitTimer <= 0f)
        {
            _pendingHit = false;
            AttackMelee();
        }
    }

    private void BindHurtBox(Area3D hurtBox)
    {
        if (hurtBox == null)
        {
            GD.PrintErr("[Melee] Player HurtBox not found!");
            return;
        }

        if (_hurtBox == hurtBox) return;

        if (_hurtBox != null && GodotObject.IsInstanceValid(_hurtBox))
        {
            _hurtBox.BodyEntered -= OnHurtBoxBodyEntered;
            _hurtBox.BodyExited -= OnHurtBoxBodyExited;
        }

        _hurtBox = hurtBox;
        _hurtBox.BodyEntered += OnHurtBoxBodyEntered;
        _hurtBox.BodyExited += OnHurtBoxBodyExited;
        Targets.Clear();
    }

    protected override void OnPlayerAttack()
    {
        Player?.PlayAttackAnimation();

        if (HitDelay <= 0f)
        {
            AttackMelee();
        }
        else
        {
            _pendingHit = true;
            _hitTimer = HitDelay / Mathf.Max(0.01f, Player?.AttackSpeed ?? 1f);
        }
    }

    protected override void AttackMelee()
    {
        if (Player == null) return;

        Targets.RemoveAll(t =>
            t == null ||
            ReferenceEquals(t, Player) ||
            (t is GodotObject go && !GodotObject.IsInstanceValid(go)));

        float damage = Player.Damage;
        float critChance = Player.CritChance;
        float critDamage = Player.CritDamage;
        float armorPenetration = Player.ArmorPenetration;

        foreach (IDamageable target in Targets)
        {
            if (ReferenceEquals(target, Player)) continue;

            float finalDamage = DamageCalculator.CalculateDamage(
                damage, armorPenetration, critChance, critDamage, target);

            target.TakeDamage(finalDamage);
        }
    }

    private void OnHurtBoxBodyEntered(Node3D body)
    {
        if (body == null || ReferenceEquals(body, Player)) return;

        if (body is IDamageable damageable && !Targets.Contains(damageable))
        {
            Targets.Add(damageable);
        }
    }

    private void OnHurtBoxBodyExited(Node3D body)
    {
        if (body is IDamageable damageable && Targets.Contains(damageable))
        {
            Targets.Remove(damageable);
        }
    }
}