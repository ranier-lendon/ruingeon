using Godot;
using System;
using System.Collections.Generic;
using WeaponData;
using PotionData;
using GameGlobals;

public partial class PlayerControl : CharacterBody3D, IGravity, IDamageable, IStats
{
    // IGravity implementation
    [Export] public float GravityScale { get; set; } = 1.0f;

    // Movement & Dash Exports
    [Export] public float MoveSpeed { get; private set; } = 10f;
    [Export] public float RotateSensitivity = 0.005f;
    [Export] public float DashDistance = 8.0f;
    [Export] public float DashDuration = 0.5f;
    [Export] public float DashCooldown = 2.0f;
    [Export] public float DashAnimationSpeed = 1.5f;

    // Base Player Stats
    [Export] public float Damage { get; private set; } = 10f;
    [Export] public float CritChance { get; private set; } = 1f;
    [Export] public float CritDamage { get; private set; } = 2f;
    [Export] public float ArmorPenetration { get; private set; } = 0f;
    [Export] public float AttackSpeed { get; private set; } = 1f;
    [Export] public float Armor { get; private set; } = 0f;
    [Export] public float Luck { get; private set; } = 0f;

    // Animations
    [Export] public string DashAnimation = "UAL1_Standard/Roll";
    [Export] public string IdleAnimation = "UAL1_Standard/Idle";
    [Export] public string RunAnimation = "UAL1_Standard/Sprint";
    [Export] public string AttackAnimation = "UAL1_Standard/Sword_Attack";
    [Export] public string BowHoldAnimation = "BowHold";
    [Export] public string BowReleaseAnimation = "BowRelease";
    [Export] public string BowLoadAnimation = "BowLoad";
    [Export] public string ConsumePotionAnimation = "UAL2_Standard/Consume";
    [Export] public string BlockAnimation = "UAL2_Standard/Shield_OneShot";
    [Export] public string DeathAnimation = "UAL1_Standard/Death01";

    // UI & Combat
    [Export] public Control InventoryUI = null;
    [Export] public Area3D MeleeHurtBox { get; private set; }

    // IStats Health bridged directly to PlayerRuntime
    public float Health => _runtime?.CurrentHealth ?? 0f;
    public float MaxHealth => _runtime?.MaxHealth ?? 100f;

    public bool IsDashing => _isDashing;
    public bool InputLocked { get; private set; } = false;
    public Vector3 FacingDirection => _visuals != null ? _visuals.GlobalTransform.Basis.Z : GlobalTransform.Basis.Z;

    public void SetInputLocked(bool locked)
    {
        InputLocked = locked;
        if (locked)
        {
            _isRotating = false;
            _isChargingRange = false;
            _chargeTimer = 0f;
            _isBlocking = false;
            Vector3 v = Velocity;
            v.X = 0f;
            v.Z = 0f;
            Velocity = v;
            if (!_isAttacking && !_isDashing)
                PlayAnimation(IdleAnimation);
        }
    }

    private PlayerRuntime _runtime;
    private Node3D _visuals;
    private Node3D _primaryAttachment;
    private Node3D _secondaryAttachment;
    private Node _meleeSocket;
    private Node _rangeSocket;
    private Camera3D _camera;
    private AnimationPlayer _animationPlayer;
    private Weapon _currentWeapon;
    private readonly Dictionary<Node, string> _loadedWeaponModels = new();

    // State flags
    private bool _isRotating = false;
    private bool _isDashing = false;
    private bool _isAttacking = false;
    private bool _isChargingRange = false;
    private bool _isBlocking = false;

    private float _dashTimer = 0f;
    private float _dashCooldownTimer = 0f;
    private float _chargeTimer = 0f;
    private Vector3 _dashDirection = Vector3.Zero;

    // Potion effects
    private float _healthRegenRemaining = 0f;
    private float _healthRegenRate = 5f;
    private const float PotionBuffDuration = 10f;
    private float _speedBuffTimer = 0f;
    private float _speedBuffAmount = 0f;
    private float _defenseBuffTimer = 0f;
    private float _defenseBuffAmount = 0f;
    private float _damageBuffTimer = 0f;
    private float _damageBuffAmount = 0f;

    public override void _Ready()
    {
        _visuals = GetNode<Node3D>("Visuals");
        _primaryAttachment = GetNodeOrNull<Node3D>("Visuals/Primary");
        _secondaryAttachment = GetNodeOrNull<Node3D>("Visuals/Secondary");
        _meleeSocket = GetNodeOrNull<Node>("Visuals/Primary/Melee") ?? GetNodeOrNull<Node>("Visuals/Melee");
        _rangeSocket = GetNodeOrNull<Node>("Visuals/Secondary/Range") ?? GetNodeOrNull<Node>("Visuals/Range");
        _camera = GetViewport().GetCamera3D();
        _animationPlayer = GetNodeOrNull<AnimationPlayer>("Visuals/AnimationPlayer");

        if (_animationPlayer != null)
        {
            _animationPlayer.AnimationFinished += OnAnimationFinished;
            PlayAnimation(IdleAnimation);
        }

        _runtime = GameManager.Instance.PlayerRuntime;
        if (_runtime != null)
        {
            _runtime.Died += OnPlayerDied;
            _runtime.WeaponSwapped += OnWeaponSwapped;
            EquipWeapon(_runtime.EquippedWeapon);
        }
    }

    public override void _ExitTree()
    {
        if (_runtime != null)
        {
            _runtime.Died -= OnPlayerDied;
            _runtime.WeaponSwapped -= OnWeaponSwapped;
        }
    }

    public override void _Input(InputEvent @event)
    {
        if (InputLocked) return;

        if (@event.IsActionPressed("rotateCam")) _isRotating = true;
        else if (@event.IsActionReleased("rotateCam")) _isRotating = false;

        if (_isRotating && @event is InputEventMouseMotion motion)
        {
            RotateY(-motion.Relative.X * RotateSensitivity);
        }

        if (@event.IsActionPressed("dash") && !_isDashing && _dashCooldownTimer <= 0f)
        {
            StartDash();
        }

        if ((@event.IsActionPressed("swapWeapon") || @event.IsActionPressed("swapWeapon2")) && !_isAttacking && !_isChargingRange && !_isBlocking)
        {
            _runtime?.SwapWeapon();
        }

        if (@event.IsActionPressed("block") && !_isDashing && !_isAttacking && !_isChargingRange && !_isBlocking && IsShieldWeapon(_currentWeapon?.Id))
        {
            _isBlocking = true;
            PlayAnimation(BlockAnimation, forceRestart: true);
        }

        if (@event.IsActionPressed("inventory") && InventoryUI != null)
        {
            InventoryUI.Visible = !InventoryUI.Visible;
        }

        if (@event.IsActionPressed("potionSlot1")) UsePotion(0);
        if (@event.IsActionPressed("potionSlot2")) UsePotion(1);
        if (@event.IsActionPressed("potionSlot3")) UsePotion(2);
    }

    public override void _UnhandledInput(InputEvent @event)
    {
        if (InputLocked) return;

        if (!@event.IsAction("attack") || _currentWeapon == null || _isDashing) return;

        if (!WeaponDatabase.WeaponList.TryGetValue(_currentWeapon.Id, out var info)) return;

        if (info.Type == WeaponType.Melee && @event.IsActionPressed("attack"))
        {
            _currentWeapon.TryAttack();
        }
        else if (info.Type == WeaponType.Range)
        {
            if (@event.IsActionPressed("attack"))
            {
                _isChargingRange = true;
                _chargeTimer = 0f;
                PlayAnimation(BowLoadAnimation, forceRestart: true);
            }
            else if (@event.IsActionReleased("attack") && _isChargingRange)
            {
                _currentWeapon.TryRangeAttack(_chargeTimer);
                _isChargingRange = false;
                _chargeTimer = 0f;
                _isAttacking = true;
                PlayAnimation(BowReleaseAnimation, forceRestart: true);
            }
        }
    }

    public override void _Process(double delta)
    {
        if (!InputLocked)
        {
            AimAtMouse();
        }

        if (_isChargingRange)
        {
            _chargeTimer += (float)delta;
        }

        UpdatePotionEffects((float)delta);
    }

    public override void _PhysicsProcess(double delta)
    {
        float fDelta = (float)delta;
        GravityComponent.ApplyGravity(this, delta);

        if (_dashCooldownTimer > 0f)
            _dashCooldownTimer -= fDelta;

        Vector3 velocity = Velocity;

        if (InputLocked)
        {
            velocity.X = Mathf.MoveToward(Velocity.X, 0, MoveSpeed);
            velocity.Z = Mathf.MoveToward(Velocity.Z, 0, MoveSpeed);
            if (!_isAttacking && !_isDashing) PlayAnimation(IdleAnimation);
        }
        else if (_isDashing)
        {
            _dashTimer -= fDelta;
            float dashSpeed = DashDistance / DashDuration;
            velocity.X = _dashDirection.X * dashSpeed;
            velocity.Z = _dashDirection.Z * dashSpeed;

            if (_dashTimer <= 0f)
            {
                _isDashing = false;
                _dashTimer = 0f;
            }
        }
        else
        {
            Vector2 inputDir = Input.GetVector("rightward", "leftward", "backward", "forward");
            Vector3 direction = (Transform.Basis * new Vector3(inputDir.X, 0, inputDir.Y)).Normalized();

            if (direction != Vector3.Zero)
            {
                velocity.X = direction.X * MoveSpeed;
                velocity.Z = direction.Z * MoveSpeed;

                if (!_isAttacking && !_isChargingRange && !_isBlocking) PlayAnimation(RunAnimation);
            }
            else
            {
                velocity.X = Mathf.MoveToward(Velocity.X, 0, MoveSpeed);
                velocity.Z = Mathf.MoveToward(Velocity.Z, 0, MoveSpeed);

                if (!_isAttacking && !_isChargingRange && !_isBlocking) PlayAnimation(IdleAnimation);
            }
        }

        Velocity = velocity;
        MoveAndSlide();
    }

    public void PlayAttackAnimation(string animName = null)
    {
        string targetAnim = string.IsNullOrEmpty(animName)
            ? (IsShieldWeapon(_currentWeapon?.Id) ? BlockAnimation : AttackAnimation)
            : animName;
        if (string.IsNullOrEmpty(targetAnim)) return;

        _isAttacking = true;
        PlayAnimation(targetAnim, customSpeed: AttackSpeed, forceRestart: true);
    }

    public void TakeDamage(float amount)
    {
        _runtime?.TakeDamage(amount);
    }

    public void Die()
    {
        QueueFree();
    }

    private void OnPlayerDied()
    {
        Die();
    }

    private void OnWeaponSwapped(string newWeaponId)
    {
        _isAttacking = false;
        _isChargingRange = false;
        _isBlocking = false;
        _chargeTimer = 0f;
        EquipWeapon(newWeaponId);
    }

    private void EquipWeapon(string weaponId)
    {
        if (string.IsNullOrEmpty(weaponId) || !WeaponDatabase.WeaponList.TryGetValue(weaponId, out var info))
        {
            GD.PrintErr($"Weapon ID '{weaponId}' not found in WeaponDatabase!");
            return;
        }

        Damage = info.Damage;
        CritChance = info.CritChance;
        CritDamage = info.CritDamage;
        ArmorPenetration = info.ArmorPenetration;
        AttackSpeed = info.AttackSpeed;

        bool isRange = info.Type == WeaponType.Range;
        Node targetSocket = isRange ? _rangeSocket : _meleeSocket;
        if (targetSocket == null)
        {
            GD.PrintErr($"Socket for {info.Type} not found under Visuals!");
            return;
        }

        LoadWeaponModel(targetSocket, info.Model);
        SetSocketActive(_primaryAttachment, _meleeSocket, !isRange);
        SetSocketActive(_secondaryAttachment, _rangeSocket, isRange);

        _currentWeapon = targetSocket as Weapon ?? (targetSocket.GetChildCount() > 0 ? targetSocket.GetChild(0) as Weapon : null);
        if (_currentWeapon != null)
        {
            _currentWeapon.Setup(this, weaponId);
        }
        else
        {
            GD.PrintErr($"No Weapon script found on socket '{targetSocket.Name}'!");
        }
    }

    private void LoadWeaponModel(Node socket, string modelUid)
    {
        if (socket == null || string.IsNullOrEmpty(modelUid)) return;
        if (_loadedWeaponModels.TryGetValue(socket, out string loadedUid) && loadedUid == modelUid) return;

        PackedScene modelScene = GD.Load<PackedScene>(modelUid);
        if (modelScene == null)
        {
            GD.PrintErr($"Failed to load weapon model '{modelUid}'!");
            return;
        }

        Transform3D modelTransform = Transform3D.Identity;
        if (socket.GetChildCount() > 0 && socket.GetChild(0) is Node3D existingModel)
        {
            modelTransform = existingModel.Transform;
            socket.RemoveChild(existingModel);
            existingModel.QueueFree();
        }

        Node3D newModel = modelScene.Instantiate<Node3D>();
        newModel.Transform = modelTransform;
        newModel.Visible = true;
        socket.AddChild(newModel);
        _loadedWeaponModels[socket] = modelUid;
    }

    private static void SetSocketActive(Node3D attachment, Node socket, bool active)
    {
        if (attachment != null)
        {
            attachment.Visible = active;
        }

        if (socket == null) return;

        if (socket is Node3D socket3D)
        {
            socket3D.Visible = active;
        }

        foreach (Node child in socket.GetChildren())
        {
            if (child is Node3D child3D)
            {
                child3D.Visible = active;
            }
        }
    }

    private static bool IsShieldWeapon(string weaponId)
    {
        return !string.IsNullOrEmpty(weaponId) && weaponId.Contains("Shield", StringComparison.OrdinalIgnoreCase);
    }

    private void UsePotion(int slotIndex)
    {
        if (_runtime == null || _isDashing || _runtime.CurrentHealth <= 0f) return;
        if (_runtime.Potions == null || slotIndex < 0 || slotIndex >= _runtime.Potions.Length) return;

        string potionId = _runtime.Potions[slotIndex];
        if (string.IsNullOrEmpty(potionId)) return;
        if (!PotionDatabase.PotionList.TryGetValue(potionId, out PotionInfo potionInfo)) return;

        switch (potionInfo.Type)
        {
            case PotionType.Health:
                _healthRegenRemaining += potionInfo.StatIncrease;
                _healthRegenRate = Mathf.Max(2f, _healthRegenRemaining / 4f);
                break;
            case PotionType.Speed:
                if (_speedBuffTimer > 0f) MoveSpeed -= _speedBuffAmount;
                _speedBuffAmount = potionInfo.StatIncrease;
                _speedBuffTimer = PotionBuffDuration;
                MoveSpeed += _speedBuffAmount;
                break;
            case PotionType.Defense:
                if (_defenseBuffTimer > 0f) Armor -= _defenseBuffAmount;
                _defenseBuffAmount = potionInfo.StatIncrease;
                _defenseBuffTimer = PotionBuffDuration;
                Armor += _defenseBuffAmount;
                break;
            case PotionType.Damage:
                if (_damageBuffTimer > 0f) Damage -= _damageBuffAmount;
                _damageBuffAmount = potionInfo.StatIncrease;
                _damageBuffTimer = PotionBuffDuration;
                Damage += _damageBuffAmount;
                break;
        }

        _runtime.SetPotion(slotIndex, null);
        PlayAnimation(ConsumePotionAnimation, forceRestart: true);
    }

    private void UpdatePotionEffects(float delta)
    {
        if (_healthRegenRemaining > 0f && _runtime != null && _runtime.CurrentHealth > 0f)
        {
            float healStep = Mathf.Min(_healthRegenRemaining, _healthRegenRate * delta);
            _healthRegenRemaining -= healStep;
            _runtime.Heal(healStep);
        }

        if (_speedBuffTimer > 0f)
        {
            _speedBuffTimer -= delta;
            if (_speedBuffTimer <= 0f)
            {
                MoveSpeed -= _speedBuffAmount;
                _speedBuffAmount = 0f;
            }
        }

        if (_defenseBuffTimer > 0f)
        {
            _defenseBuffTimer -= delta;
            if (_defenseBuffTimer <= 0f)
            {
                Armor -= _defenseBuffAmount;
                _defenseBuffAmount = 0f;
            }
        }

        if (_damageBuffTimer > 0f)
        {
            _damageBuffTimer -= delta;
            if (_damageBuffTimer <= 0f)
            {
                Damage -= _damageBuffAmount;
                _damageBuffAmount = 0f;
            }
        }
    }

    private void StartDash()
    {
        _isDashing = true;
        _isAttacking = false;
        _isChargingRange = false;
        _dashTimer = DashDuration;
        _dashCooldownTimer = DashCooldown;

        _dashDirection = _visuals.GlobalTransform.Basis.Z;
        _dashDirection.Y = 0f;
        _dashDirection = _dashDirection.Normalized();

        PlayAnimation(DashAnimation, customSpeed: DashAnimationSpeed, forceRestart: true);
    }

    private void AimAtMouse()
    {
        if (_camera == null) _camera = GetViewport().GetCamera3D();
        if (_camera == null) return;

        Vector2 mousePos = GetViewport().GetMousePosition();
        Vector3 rayOrigin = _camera.ProjectRayOrigin(mousePos);
        Vector3 rayDir = _camera.ProjectRayNormal(mousePos);

        if (!Mathf.IsZeroApprox(rayDir.Y))
        {
            float t = (GlobalPosition.Y - rayOrigin.Y) / rayDir.Y;
            if (t > 0f)
            {
                Vector3 worldMousePos = rayOrigin + rayDir * t;
                Vector3 lookTarget = new Vector3(worldMousePos.X, GlobalPosition.Y, worldMousePos.Z);
                if (lookTarget.DistanceTo(GlobalPosition) > 0.01f)
                {
                    _visuals.LookAt(lookTarget, Vector3.Up);
                    _visuals.RotateY(Mathf.Pi);
                }
            }
        }
    }

    public void PlayAnimation(string animName, float customSpeed = 1.0f, bool forceRestart = false)
    {
        if (_animationPlayer == null || string.IsNullOrEmpty(animName)) return;
        if (!_animationPlayer.HasAnimation(animName)) return;

        if (forceRestart || _animationPlayer.CurrentAnimation != animName)
        {
            _animationPlayer.Play(animName, customSpeed: customSpeed);
        }
    }

    private void OnAnimationFinished(StringName animName)
    {
        if (animName == BowLoadAnimation && _isChargingRange)
        {
            PlayAnimation(BowHoldAnimation);
            return;
        }

        if (animName == BlockAnimation && _isBlocking)
        {
            _isBlocking = false;
            Vector2 inputDir = Input.GetVector("rightward", "leftward", "backward", "forward");
            PlayAnimation(inputDir != Vector2.Zero ? RunAnimation : IdleAnimation);
            return;
        }

        if (animName == DashAnimation)
        {
            Vector2 inputDir = Input.GetVector("rightward", "leftward", "backward", "forward");
            PlayAnimation(inputDir != Vector2.Zero ? RunAnimation : IdleAnimation);
        }
        else if (animName == AttackAnimation || animName == BowReleaseAnimation || _isAttacking)
        {
            _isAttacking = false;
            Vector2 inputDir = Input.GetVector("rightward", "leftward", "backward", "forward");
            PlayAnimation(inputDir != Vector2.Zero ? RunAnimation : IdleAnimation);
        }
    }
}