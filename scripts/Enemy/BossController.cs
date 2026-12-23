using Godot;
using System.Collections.Generic;

/// <summary>
/// Dedicated boss controller component attached as a child of a boss <see cref="Enemy"/>.
/// Owns boss-specific scaling, dormancy, phase tracking, attack state machine, and boss event signals.
/// </summary>
public partial class BossController : Node
{
    public const string GroundSlamId = "ground_slam";
    public const string BullChargeId = "bull_charge";
    public const string ProjectileBarrageId = "projectile_barrage";
    public const string EnragedNovaId = "enraged_nova";

    private enum BossState
    {
        Idle,
        WindUp,
        Active,
        Recovery
    }

    [Signal] public delegate void PhaseChangedEventHandler(int newPhase);
    [Signal] public delegate void AttackTelegraphStartedEventHandler(string attackId, float duration);
    [Signal] public delegate void AttackExecutedEventHandler(string attackId);
    [Signal] public delegate void IntroStartedEventHandler();
    [Signal] public delegate void IntroFinishedEventHandler();

    [Export(PropertyHint.Range, "0.05,0.95,0.05")]
    public float Phase2HealthThreshold { get; set; } = 0.5f;

    [Export] public float BossScaleMultiplier { get; set; } = 2f;
    [Export] public float BossHealthMultiplier { get; set; } = 5f;
    [Export] public float BossDamageMultiplier { get; set; } = 2f;

    [Export] public BossAttackData[] Attacks { get; set; }

    public int CurrentPhase { get; private set; } = 1;
    public Enemy OwnerEnemy => _enemy;

    private Enemy _enemy;
    private bool _bossSetupApplied = false;
    private bool _hasFacedInitialPlayer = false;

    private BossState _state = BossState.Idle;
    private BossAttackData _currentAttack;
    private float _stateTimer = 0f;
    private float _novaTickTimer = 0f;
    private Vector3 _lockedDirection = Vector3.Forward;
    private bool _chargeHitPlayer = false;
    private bool _pendingPhase2Nova = false;

    private readonly Dictionary<string, float> _cooldowns = new();
    private readonly List<BossAttackData> _readyCandidates = new();

    public override void _Ready()
    {
        ProcessPhysicsPriority = -1;
        EnsureDefaultAttacks();
        BindParentEnemy();
    }

    public override void _ExitTree()
    {
        UnbindEnemy();
    }

    public override void _PhysicsProcess(double delta)
    {
        if (_enemy == null || !GodotObject.IsInstanceValid(_enemy))
            return;

        TryFaceInitialPlayer();

        if (!_enemy.IsAwake)
            return;

        float fDelta = (float)delta;
        UpdateCooldowns(fDelta);

        switch (_state)
        {
            case BossState.Idle:
                ProcessIdleState(fDelta);
                break;
            case BossState.WindUp:
                ProcessWindUpState(fDelta);
                break;
            case BossState.Active:
                ProcessActiveState(fDelta);
                break;
            case BossState.Recovery:
                ProcessRecoveryState(fDelta);
                break;
        }
    }

    /// <summary>
    /// Applies boss stat multipliers, scale, dormancy, and hides the overhead health bar.
    /// Safe to call multiple times; setup is applied at most once.
    /// </summary>
    public void ApplyBossSetup()
    {
        if (_bossSetupApplied) return;

        BindParentEnemy();
        if (_enemy == null)
        {
            GD.PrintErr("BossController.ApplyBossSetup: Parent Enemy not found.");
            return;
        }

        _bossSetupApplied = true;
        _enemy.EnsureReferences();
        _enemy.ApplyScaleMultiplier(BossScaleMultiplier);
        _enemy.MaxHealth *= BossHealthMultiplier;
        _enemy.Health = _enemy.MaxHealth;
        _enemy.Damage *= BossDamageMultiplier;

        _enemy.StartDormant = true;
        _enemy.IsAwake = false;
        _enemy.ExternalCombatControl = true;
        _enemy.SetHealthBarVisible(false);

        TryFaceInitialPlayer();
    }

    /// <summary>
    /// Wakes the boss from its dormant state so combat can begin.
    /// </summary>
    public void WakeUp()
    {
        BindParentEnemy();
        _enemy?.WakeUp();
    }

    private void EnsureDefaultAttacks()
    {
        if (Attacks != null && Attacks.Length > 0)
        {
            foreach (var attack in Attacks)
            {
                if (attack != null && !string.IsNullOrEmpty(attack.AttackId))
                    _cooldowns.TryAdd(attack.AttackId, 0f);
            }
            return;
        }

        Attacks = new[]
        {
            new BossAttackData(GroundSlamId,        1.6f,  8.0f, 0.0f,  5.5f, 0.9f, 1),
            new BossAttackData(BullChargeId,        1.4f, 10.0f, 3.0f, 16.0f, 0.8f, 1),
            new BossAttackData(ProjectileBarrageId, 0.8f,  7.0f, 4.0f, 20.0f, 0.7f, 1),
            new BossAttackData(EnragedNovaId,       0.6f, 14.0f, 0.0f,  6.5f, 1.0f, 2)
        };

        foreach (var attack in Attacks)
        {
            _cooldowns[attack.AttackId] = 0f;
        }
    }

    private void UpdateCooldowns(float delta)
    {
        if (Attacks == null) return;

        foreach (var attack in Attacks)
        {
            if (attack == null) continue;
            if (_cooldowns.TryGetValue(attack.AttackId, out float cd) && cd > 0f)
            {
                _cooldowns[attack.AttackId] = Mathf.Max(0f, cd - delta);
            }
        }
    }

    private void ProcessIdleState(float delta)
    {
        _enemy.IsAttacking = false;

        if (_pendingPhase2Nova)
        {
            _pendingPhase2Nova = false;
            var nova = FindAttack(EnragedNovaId);
            if (nova != null)
            {
                StartWindUp(nova);
                return;
            }
        }

        var player = _enemy.Player;
        if (player == null || !IsInstanceValid(player))
        {
            _enemy.BrakeHorizontal();
            return;
        }

        float dist = _enemy.GlobalPosition.DistanceTo(player.GlobalPosition);
        if (dist > _enemy.DetectionRange)
        {
            _enemy.BrakeHorizontal();
            return;
        }

        var nextAttack = SelectAttack(dist);
        if (nextAttack != null)
        {
            StartWindUp(nextAttack);
            return;
        }

        if (dist <= _enemy.StopDistance)
        {
            _enemy.BrakeHorizontal();
            _enemy.FacePlayer();
            return;
        }

        Vector3 toPlayer = player.GlobalPosition - _enemy.GlobalPosition;
        toPlayer.Y = 0f;
        if (toPlayer.LengthSquared() > 0.0001f)
            toPlayer = toPlayer.Normalized();

        Vector3 vel = _enemy.Velocity;
        vel.X = Mathf.MoveToward(vel.X, toPlayer.X * _enemy.MoveSpeed, _enemy.MoveSpeed * 10f * delta);
        vel.Z = Mathf.MoveToward(vel.Z, toPlayer.Z * _enemy.MoveSpeed, _enemy.MoveSpeed * 10f * delta);
        _enemy.Velocity = vel;
        _enemy.FacePlayer();
    }

    private BossAttackData SelectAttack(float distanceToPlayer)
    {
        if (Attacks == null) return null;

        _readyCandidates.Clear();
        foreach (var attack in Attacks)
        {
            if (attack == null || attack.MinPhase > CurrentPhase)
                continue;

            if (_cooldowns.TryGetValue(attack.AttackId, out float cd) && cd > 0f)
                continue;

            if (distanceToPlayer >= attack.MinRange && distanceToPlayer <= attack.MaxRange)
                _readyCandidates.Add(attack);
        }

        if (_readyCandidates.Count == 0)
            return null;

        if (_readyCandidates.Count > 1 && distanceToPlayer > 6.5f)
        {
            foreach (var candidate in _readyCandidates)
            {
                if (candidate.AttackId == ProjectileBarrageId)
                    return candidate;
            }
        }

        int index = GD.RandRange(0, _readyCandidates.Count - 1);
        return _readyCandidates[index];
    }

    private void StartWindUp(BossAttackData attack)
    {
        _currentAttack = attack;
        _state = BossState.WindUp;
        _enemy.IsAttacking = true;
        _enemy.BrakeHorizontal();

        float telegraphDuration = attack.TelegraphDuration;
        if (attack.AttackId == GroundSlamId && CurrentPhase >= 2)
            telegraphDuration = Mathf.Min(telegraphDuration, 0.65f);

        _stateTimer = telegraphDuration;
        _cooldowns[attack.AttackId] = attack.Cooldown;

        if (attack.AttackId == BullChargeId)
        {
            _lockedDirection = GetHorizontalDirectionToPlayer();
            _enemy.FacePlayer();
        }

        EmitSignal(SignalName.AttackTelegraphStarted, attack.AttackId, telegraphDuration);
    }

    private void ProcessWindUpState(float delta)
    {
        _enemy.BrakeHorizontal();

        if (_currentAttack != null && _currentAttack.AttackId != BullChargeId)
            _enemy.FacePlayer();

        _stateTimer -= delta;
        if (_stateTimer <= 0f)
        {
            EnterActiveState();
        }
    }

    private void EnterActiveState()
    {
        if (_currentAttack == null)
        {
            EnterRecovery(0.3f);
            return;
        }

        _state = BossState.Active;
        EmitSignal(SignalName.AttackExecuted, _currentAttack.AttackId);

        switch (_currentAttack.AttackId)
        {
            case GroundSlamId:
                ExecuteGroundSlam();
                EnterRecovery(0.6f);
                break;

            case BullChargeId:
                _chargeHitPlayer = false;
                _stateTimer = 1.1f;
                break;

            case ProjectileBarrageId:
                ExecuteProjectileBarrage();
                EnterRecovery(0.5f);
                break;

            case EnragedNovaId:
                _stateTimer = 2.5f;
                _novaTickTimer = 0f;
                break;

            default:
                EnterRecovery(0.4f);
                break;
        }
    }

    private void ProcessActiveState(float delta)
    {
        if (_currentAttack == null)
        {
            EnterRecovery(0.3f);
            return;
        }

        switch (_currentAttack.AttackId)
        {
            case BullChargeId:
                ProcessBullChargeActive(delta);
                break;

            case EnragedNovaId:
                ProcessEnragedNovaActive(delta);
                break;

            default:
                EnterRecovery(0.4f);
                break;
        }
    }

    private void ProcessBullChargeActive(float delta)
    {
        float chargeSpeed = CurrentPhase >= 2 ? 20f : 16f;
        Vector3 vel = _enemy.Velocity;
        vel.X = _lockedDirection.X * chargeSpeed;
        vel.Z = _lockedDirection.Z * chargeSpeed;
        _enemy.Velocity = vel;

        if (_enemy.IsOnWall())
        {
            _enemy.BrakeHorizontal();
            EnterRecovery(1.2f);
            return;
        }

        var player = _enemy.Player;
        if (!_chargeHitPlayer && player != null && IsInstanceValid(player))
        {
            if (_enemy.GlobalPosition.DistanceTo(player.GlobalPosition) <= 2.2f)
            {
                _chargeHitPlayer = true;
                DamagePlayer(_currentAttack.DamageMultiplier, _lockedDirection * 10f + Vector3.Up * 3f);
                _enemy.BrakeHorizontal();
                EnterRecovery(0.5f);
                return;
            }
        }

        _stateTimer -= delta;
        if (_stateTimer <= 0f)
        {
            _enemy.BrakeHorizontal();
            EnterRecovery(0.5f);
        }
    }

    private void ProcessEnragedNovaActive(float delta)
    {
        _enemy.BrakeHorizontal();

        _novaTickTimer -= delta;
        if (_novaTickTimer <= 0f)
        {
            _novaTickTimer = 0.4f;
            var player = _enemy.Player;
            if (player != null && IsInstanceValid(player))
            {
                float radius = _currentAttack.MaxRange;
                if (_enemy.GlobalPosition.DistanceTo(player.GlobalPosition) <= radius)
                {
                    DamagePlayer(_currentAttack.DamageMultiplier, Vector3.Zero);
                }
            }
        }

        _stateTimer -= delta;
        if (_stateTimer <= 0f)
        {
            EnterRecovery(0.7f);
        }
    }

    private void EnterRecovery(float duration)
    {
        _state = BossState.Recovery;
        _stateTimer = duration;
        _enemy.BrakeHorizontal();
    }

    private void ProcessRecoveryState(float delta)
    {
        _enemy.BrakeHorizontal();
        _stateTimer -= delta;
        if (_stateTimer <= 0f)
        {
            _state = BossState.Idle;
            _currentAttack = null;
            _enemy.IsAttacking = false;
        }
    }

    private void ExecuteGroundSlam()
    {
        var player = _enemy.Player;
        if (player == null || !IsInstanceValid(player))
            return;

        float slamRadius = CurrentPhase >= 2 ? 7.0f : _currentAttack.MaxRange;
        if (_enemy.GlobalPosition.DistanceTo(player.GlobalPosition) <= slamRadius)
        {
            Vector3 knockbackDir = (player.GlobalPosition - _enemy.GlobalPosition);
            knockbackDir.Y = 0f;
            knockbackDir = knockbackDir.LengthSquared() > 0.001f ? knockbackDir.Normalized() : Vector3.Forward;
            DamagePlayer(_currentAttack.DamageMultiplier, knockbackDir * 9f + Vector3.Up * 4f);
        }
    }

    private void ExecuteProjectileBarrage()
    {
        if (ProjectileManager.Instance == null)
            return;

        int count = CurrentPhase >= 2 ? 5 : 3;
        float totalSpreadRad = Mathf.DegToRad(CurrentPhase >= 2 ? 60f : 40f);
        Vector3 baseDir = GetHorizontalDirectionToPlayer();
        Vector3 spawnPos = _enemy.GlobalPosition + Vector3.Up * 1.4f + baseDir * 1.2f;
        float damage = _enemy.Damage * _currentAttack.DamageMultiplier;

        for (int i = 0; i < count; i++)
        {
            float t = count > 1 ? (float)i / (count - 1) - 0.5f : 0f;
            float angle = t * totalSpreadRad;
            Vector3 dir = baseDir.Rotated(Vector3.Up, angle);

            var projectile = ProjectileManager.Instance.GetProjectile();
            projectile.Setup(
                spawnPos,
                dir,
                damage,
                critChance: 0f,
                critDamage: 1f,
                armorPenetration: 0f,
                maxDistance: _currentAttack.MaxRange + 5f,
                targetPlayer: true,
                speed: 12f
            );
        }
    }

    private void DamagePlayer(float damageMultiplier, Vector3 knockbackImpulse)
    {
        var player = _enemy.Player;
        if (player == null || !IsInstanceValid(player))
            return;

        if (player is IDamageable damageable)
        {
            damageable.TakeDamage(_enemy.Damage * damageMultiplier);
        }

        if (knockbackImpulse != Vector3.Zero)
        {
            player.Velocity += knockbackImpulse;
        }
    }

    private Vector3 GetHorizontalDirectionToPlayer()
    {
        var player = _enemy.Player;
        if (player != null && IsInstanceValid(player))
        {
            Vector3 dir = player.GlobalPosition - _enemy.GlobalPosition;
            dir.Y = 0f;
            if (dir.LengthSquared() > 0.0001f)
                return dir.Normalized();
        }

        if (_enemy.Visuals != null)
        {
            Vector3 forward = -_enemy.Visuals.GlobalTransform.Basis.Z;
            forward.Y = 0f;
            if (forward.LengthSquared() > 0.0001f)
                return forward.Normalized();
        }

        return Vector3.Forward;
    }

    private void TryFaceInitialPlayer()
    {
        if (_hasFacedInitialPlayer || _enemy == null || !IsInstanceValid(_enemy) || !_enemy.IsInsideTree())
            return;

        _enemy.EnsureReferences();
        if (_enemy.Visuals == null || !IsInstanceValid(_enemy.Visuals) || !_enemy.Visuals.IsInsideTree())
            return;

        Node3D player = _enemy.Player;
        if (player == null || !IsInstanceValid(player))
            player = GetTree()?.GetFirstNodeInGroup("player") as Node3D;

        if (player == null || !IsInstanceValid(player) || !player.IsInsideTree())
            return;

        FaceWorldPosition(player.GlobalPosition);
        _hasFacedInitialPlayer = true;
    }

    private void FaceWorldPosition(Vector3 worldPos)
    {
        if (_enemy == null || !IsInstanceValid(_enemy) || _enemy.Visuals == null || !IsInstanceValid(_enemy.Visuals))
            return;

        Vector3 lookTarget = new Vector3(
            worldPos.X,
            _enemy.GlobalPosition.Y,
            worldPos.Z
        );

        if (lookTarget.DistanceTo(_enemy.GlobalPosition) > 0.01f)
        {
            _enemy.Visuals.LookAt(lookTarget, Vector3.Up);
            _enemy.Visuals.RotateY(Mathf.Pi);
        }
    }

    private BossAttackData FindAttack(string attackId)
    {
        if (Attacks == null) return null;
        foreach (var attack in Attacks)
        {
            if (attack != null && attack.AttackId == attackId)
                return attack;
        }
        return null;
    }

    private void BindParentEnemy()
    {
        if (_enemy != null && GodotObject.IsInstanceValid(_enemy))
            return;

        _enemy = GetParentOrNull<Enemy>();
        if (_enemy != null)
        {
            _enemy.HealthChanged += OnEnemyHealthChanged;
            _enemy.ExternalCombatControl = true;
        }
    }

    private void UnbindEnemy()
    {
        if (_enemy != null && GodotObject.IsInstanceValid(_enemy))
        {
            _enemy.HealthChanged -= OnEnemyHealthChanged;
        }
        _enemy = null;
    }

    private void OnEnemyHealthChanged(float currentHealth, float maxHealth)
    {
        if (CurrentPhase != 1 || currentHealth <= 0f || maxHealth <= 0f)
            return;

        if ((currentHealth / maxHealth) <= Phase2HealthThreshold)
        {
            CurrentPhase = 2;
            _pendingPhase2Nova = true;
            EmitSignal(SignalName.PhaseChanged, CurrentPhase);

            if (_state == BossState.Idle && _enemy != null && _enemy.IsAwake)
            {
                _pendingPhase2Nova = false;
                var nova = FindAttack(EnragedNovaId);
                if (nova != null)
                {
                    StartWindUp(nova);
                }
            }
        }
    }
}
