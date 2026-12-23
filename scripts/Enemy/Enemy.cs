using Godot;
using EnemyData;
using ItemData;

// Enemy AI — chases the player directly. Requires player node in group "player".
public partial class Enemy : CharacterBody3D, IGravity, IDamageable
{
    [Signal] public delegate void DiedEventHandler();
    [Signal] public delegate void HealthChangedEventHandler(float currentHealth, float maxHealth);

    [Export] public float MoveSpeed = 4.0f;
    [Export] public float StopDistance = 1.2f;
    [Export] public float DetectionRange = 20.0f;
    [Export] public bool StartDormant = false;

    [Export] public float GravityScale { get; set; } = 1.0f;

    [ExportGroup("Combat")]
    [Export] public float Damage { get; set; } = 10f;
    [Export] public float AttackRange { get; set; } = 1.2f;
    [Export] public float AttackCooldown { get; set; } = 1.0f;

    [ExportGroup("Animation")]
    private string WalkAnimation = "UAL2_Standard/Zombie_Walk_Fwd";
    private string IdleAnimation = "UAL2_Standard/Zombie_Idle";
    private string AttackAnimation = "UAL1_Standard/Sword_Attack";
    [Export] public float WalkAnimationSpeed = 1.0f;
    [Export] public float AttackAnimationSpeed = 1.0f;
    [Export] public float AnimationBlendTime = 0.2f;

    [ExportGroup("Visuals")]
    [Export] public string MeshPath = "uid://1fcdgc0qx33c";

    private float _maxHealth = 100f;
    private float _health = 100f;

    public float MaxHealth
    {
        get => _maxHealth;
        set
        {
            _maxHealth = Mathf.Max(1f, value);
            UpdateHealthBar();
        }
    }

    public float Health
    {
        get => _health;
        set
        {
            _health = value;
            if (_health > _maxHealth) _maxHealth = _health;
            UpdateHealthBar();
        }
    }

    private Node3D _visuals;
    private CharacterBody3D _player;
    private AnimationPlayer _animationPlayer;
    private CollisionShape3D _collisionShape;
    private ProgressBar _healthBar;
    private Sprite3D _healthBarSprite;
    private SubViewport _healthViewport;
    private string _currentAnimation = "";
    private bool _isAttacking = false;
    private bool _isAwake = true;
    private float _attackCooldownTimer = 0f;
    private Marker3D _lootSpawnPoint;
    private PackedScene _itemDropScene;

    public bool IsAwake
    {
        get => _isAwake;
        set => _isAwake = value;
    }

    public bool IsAttacking
    {
        get => _isAttacking;
        set => _isAttacking = value;
    }

    public bool ExternalCombatControl { get; set; } = false;

    public CharacterBody3D Player => _player;
    public Node3D Visuals => _visuals;
    public AnimationPlayer AnimPlayer => _animationPlayer;

    public void EnsureReferences()
    {
        _visuals ??= GetNodeOrNull<Node3D>("Visuals");
        _animationPlayer ??= GetNodeOrNull<AnimationPlayer>("AnimationPlayer");
        _collisionShape ??= GetNodeOrNull<CollisionShape3D>("Collision") ?? GetNodeOrNull<CollisionShape3D>("CollisionShape3D");
        _healthViewport ??= GetNodeOrNull<SubViewport>("HealthViewport");
        _healthBar ??= GetNodeOrNull<ProgressBar>("HealthViewport/HealthBar");
        _healthBarSprite ??= GetNodeOrNull<Sprite3D>("HealthBarSprite");
        if (_healthBarSprite != null && _healthViewport != null)
        {
            _healthBarSprite.Texture = _healthViewport.GetTexture();
        }
    }

    public override void _Ready()
    {
        EnsureReferences();
        _isAwake = !StartDormant;
        _player = FindPlayer();
        _lootSpawnPoint = GetNodeOrNull<Marker3D>("DropSpawn");
        _itemDropScene = GD.Load<PackedScene>("uid://bvn0xp4xap2ae");

        if (_animationPlayer != null)
        {
            _animationPlayer.AnimationFinished += OnAnimationFinished;
        }

        EnsureAnimationLoop(WalkAnimation, loop: true);
        EnsureAnimationLoop(IdleAnimation, loop: true);
        EnsureAnimationLoop(AttackAnimation, loop: false);

        PlayAnimation(IdleAnimation, loop: true);
        UpdateHealthBar();
    }

    private void UpdateHealthBar()
    {
        if (_healthBar != null)
        {
            _healthBar.MaxValue = Mathf.Max(1f, _maxHealth);
            _healthBar.Value = Mathf.Clamp(_health, 0f, _healthBar.MaxValue);
        }

        EmitSignal(SignalName.HealthChanged, Mathf.Max(0f, _health), _maxHealth);
    }

    public override void _PhysicsProcess(double delta)
    {
        float fDelta = (float)delta;
        GravityComponent.ApplyGravity(this, delta);

        // Kapag tulog pa (hindi pa nakakapasok sa room ang player), stay idle
        if (!_isAwake)
        {
            BrakeHorizontal();
            MoveAndSlide();
            PlayAnimation(IdleAnimation, 1.0f, loop: true);
            return;
        }

        if (ExternalCombatControl)
        {
            if (!IsInstanceValid(_player))
                _player = FindPlayer();

            MoveAndSlide();
            UpdateAnimation();
            return;
        }

        if (_attackCooldownTimer > 0f)
            _attackCooldownTimer -= fDelta;

        if (_isAttacking && (_animationPlayer == null || !_animationPlayer.IsPlaying()))
        {
            _isAttacking = false;
        }

        if (!IsInstanceValid(_player))
            _player = FindPlayer();

        if (_player != null)
            ChasePlayer(fDelta);
        else
            BrakeHorizontal();

        MoveAndSlide();

        UpdateAnimation();
    }

    public void SetHealthBarVisible(bool visible)
    {
        EnsureReferences();
        if (_healthBarSprite != null)
        {
            _healthBarSprite.Visible = visible;
        }
    }

    public void WakeUp()
    {
        if (_isAwake) return;
        _isAwake = true;
        GD.Print("Enemy woke up!");
    }

    public void MakeElite()
    {
        EnsureReferences();
        ApplyScaleMultiplier(1.5f);
        MaxHealth *= 2f;
        Health = MaxHealth;
        Damage *= 1.5f;
        MoveSpeed *= 1.1f;
        AttackCooldown *= 0.85f;
    }

    public void ApplyScaleMultiplier(float multiplier)
    {
        if (_visuals != null)
        {
            _visuals.Scale = Vector3.One * multiplier;
        }

        if (_collisionShape != null)
        {
            _collisionShape.Scale = Vector3.One * multiplier;
        }
    }

    public void AddModel(string uid)
    {
        EnsureReferences();
        if (_visuals == null)
        {
            GD.PrintErr("Enemy.AddModel: 'Visuals' node not found.");
            return;
        }

        // Delete everything inside _visuals
        foreach (var child in _visuals.GetChildren())
        {
            _visuals.RemoveChild(child);
            child.QueueFree();
        }

        PackedScene scene = GD.Load<PackedScene>(uid);
        if (scene == null)
        {
            GD.PrintErr($"Enemy.AddModel: Failed to load model scene from UID '{uid}'.");
            return;
        }

        Node3D mesh = scene.Instantiate<Node3D>();
        _visuals.AddChild(mesh);

        if (_animationPlayer != null)
        {
            _animationPlayer.RootNode = _animationPlayer.GetPathTo(mesh);
        }
    }

    public void TakeDamage(float amount)
    {
        Health -= amount;
        GD.Print($"Enemy health: {Health}");
        if (Health <= 0)
            Die();
    }

    public void Die()
    {
        GameManager.Instance.AddExp(5);
        DropLoot();
        EmitSignal(SignalName.Died);
        QueueFree();
    }

    public void DropLoot()
    {
        string enemyName = _visuals.GetChild(0).Name;

        if (enemyName == null || enemyName == "")
        {
            GD.Print("Failed to fetch the name of enemy");
            return;
        }

        if (_lootSpawnPoint == null)
        {
            GD.PrintErr("Loot Spawn Point is null");
            return;
        }

        // Get All Drops
        Drop[] drops = EnemyDatabase.EnemyList[enemyName].Drops;

        foreach (Drop drop in drops)
        {
            float roll = GD.Randf();
            int amount = GD.RandRange(drop.MinAmount, drop.MaxAmount);

            for (int i = 0; i < amount; i++)
            {
                if (roll <= drop.DropChance)
                {
                    string itemPath = ItemDatabase.ItemList[drop.ItemID].PathTrans;
                    ItemDrop itemDrop = _itemDropScene.Instantiate<ItemDrop>();
                    itemDrop.GetNode<Sprite3D>("Sprite3D").Texture = GD.Load<Texture2D>(itemPath);
                    itemDrop.ItemID = drop.ItemID;
                    (GetParent() ?? GetTree().CurrentScene).AddChild(itemDrop);
                    itemDrop.GlobalPosition = _lootSpawnPoint.GlobalPosition;
                }
            }
        }
    }

    public void Attack()
    {
        if (_isAttacking) return;

        _isAttacking = true;
        _attackCooldownTimer = AttackCooldown;

        PlayAnimation(AttackAnimation, AttackAnimationSpeed, loop: false);

        if (IsInstanceValid(_player))
        {
            float dist = GlobalPosition.DistanceTo(_player.GlobalPosition);
            if (dist <= AttackRange + 0.3f && _player is IDamageable damageable)
            {
                damageable.TakeDamage(Damage);
            }
        }
    }

    private void ChasePlayer(float delta)
    {
        float dist = GlobalPosition.DistanceTo(_player.GlobalPosition);

        if (_isAttacking)
        {
            BrakeHorizontal();
            FacePlayer();
            return;
        }

        if (dist > DetectionRange)
        {
            BrakeHorizontal();
            return;
        }

        float attackDist = Mathf.Max(StopDistance, AttackRange);
        if (dist <= attackDist)
        {
            BrakeHorizontal();
            FacePlayer();

            if (_attackCooldownTimer <= 0f)
            {
                Attack();
            }
            return;
        }

        Vector3 toPlayer = _player.GlobalPosition - GlobalPosition;
        toPlayer.Y = 0f;
        toPlayer = toPlayer.Normalized();

        Vector3 velocity = Velocity;
        velocity.X = Mathf.MoveToward(velocity.X, toPlayer.X * MoveSpeed, MoveSpeed * 10f * delta);
        velocity.Z = Mathf.MoveToward(velocity.Z, toPlayer.Z * MoveSpeed, MoveSpeed * 10f * delta);
        Velocity = velocity;

        FacePlayer();
    }

    public void BrakeHorizontal()
    {
        Vector3 vel = Velocity;
        vel.X = 0f;
        vel.Z = 0f;
        Velocity = vel;
    }

    public void FacePlayer()
    {
        if (!IsInstanceValid(_visuals) || !IsInstanceValid(_player))
            return;

        Vector3 lookTarget = new Vector3(
            _player.GlobalPosition.X,
            GlobalPosition.Y,
            _player.GlobalPosition.Z
        );

        if (lookTarget.DistanceTo(GlobalPosition) > 0.01f)
        {
            _visuals.LookAt(lookTarget, Vector3.Up);
            _visuals.RotateY(Mathf.Pi); // flip so the eye faces forward
        }
    }

    private void UpdateAnimation()
    {
        if (_animationPlayer == null || _isAttacking) return;

        Vector2 horizontalVel = new Vector2(Velocity.X, Velocity.Z);
        if (horizontalVel.LengthSquared() > 0.05f)
        {
            PlayAnimation(WalkAnimation, WalkAnimationSpeed, loop: true);
        }
        else
        {
            PlayAnimation(IdleAnimation, 1.0f, loop: true);
        }
    }

    public void PlayAnimation(string animName, float customSpeed = 1.0f, bool loop = true)
    {
        if (_animationPlayer == null) return;

        string resolved = ResolveAnimation(animName);
        if (string.IsNullOrEmpty(resolved)) return;

        if (_currentAnimation == resolved && _animationPlayer.IsPlaying() && loop)
            return;

        EnsureAnimationLoop(resolved, loop);
        _currentAnimation = resolved;
        _animationPlayer.Play(resolved, customBlend: AnimationBlendTime, customSpeed: customSpeed);
    }

    private void EnsureAnimationLoop(string animName, bool loop)
    {
        string resolved = ResolveAnimation(animName);
        if (_animationPlayer != null && !string.IsNullOrEmpty(resolved) && _animationPlayer.HasAnimation(resolved))
        {
            var anim = _animationPlayer.GetAnimation(resolved);
            if (anim != null)
            {
                anim.LoopMode = loop ? Animation.LoopModeEnum.Linear : Animation.LoopModeEnum.None;
            }
        }
    }

    private void OnAnimationFinished(StringName animName)
    {
        string resolvedAttack = ResolveAnimation(AttackAnimation);
        if (!string.IsNullOrEmpty(resolvedAttack) && animName == resolvedAttack)
        {
            _isAttacking = false;
        }
    }

    private string ResolveAnimation(string animName)
    {
        if (_animationPlayer == null || string.IsNullOrEmpty(animName))
            return null;

        if (_animationPlayer.HasAnimation(animName))
            return animName;

        string cleanName = animName.Replace("_Loop", "").Replace("_loop", "");

        string[] candidates = new string[]
        {
            animName,
            cleanName,
            $"{cleanName}_Loop",
            $"UAL1_Standard/{animName}",
            $"UAL1_Standard/{cleanName}",
            $"UAL1_Standard/{cleanName}_Loop",
            $"UAL2_Standard/{animName}",
            $"UAL2_Standard/{cleanName}",
            $"UAL2_Standard/{cleanName}_Loop",
        };

        foreach (var c in candidates)
        {
            if (_animationPlayer.HasAnimation(c))
                return c;
        }

        // Case-insensitive fallback search
        var allAnims = _animationPlayer.GetAnimationList();
        foreach (var a in allAnims)
        {
            string s = a.ToString();
            if (string.Equals(s, animName, System.StringComparison.OrdinalIgnoreCase) ||
                string.Equals(s, cleanName, System.StringComparison.OrdinalIgnoreCase) ||
                s.EndsWith($"/{cleanName}", System.StringComparison.OrdinalIgnoreCase) ||
                s.EndsWith($"/{animName}", System.StringComparison.OrdinalIgnoreCase))
            {
                return s;
            }
        }

        return null;
    }

    private CharacterBody3D FindPlayer()
    {
        var nodes = GetTree().GetNodesInGroup("player");
        if (nodes.Count > 0 && nodes[0] is CharacterBody3D cb)
            return cb;
        return null;
    }
}