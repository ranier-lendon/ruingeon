using Godot;

/// <summary>
/// Listens to <see cref="BossController"/> and parent <see cref="Enemy"/> signals
/// to play positional and non-positional boss audio cues.
/// Unassigned AudioStream clips are safely ignored.
/// </summary>
public partial class BossAudioController : Node
{
    [ExportGroup("Ambience & Movement")]
    [Export] public AudioStream IdleBreathingLoop { get; set; }
    [Export] public AudioStream FootstepSfx { get; set; }

    [ExportGroup("Attack Wind-Ups")]
    [Export] public AudioStream GroundSlamWindUpSfx { get; set; }
    [Export] public AudioStream BullChargeWindUpSfx { get; set; }
    [Export] public AudioStream ProjectileBarrageWindUpSfx { get; set; }
    [Export] public AudioStream EnragedNovaWindUpSfx { get; set; }

    [ExportGroup("Attack Impacts")]
    [Export] public AudioStream GroundSlamImpactSfx { get; set; }
    [Export] public AudioStream BullChargeImpactSfx { get; set; }
    [Export] public AudioStream ProjectileBarrageImpactSfx { get; set; }
    [Export] public AudioStream EnragedNovaImpactSfx { get; set; }

    [ExportGroup("Reactions & Stingers")]
    [Export] public AudioStream HitSfx { get; set; }
    [Export] public AudioStream RoarSfx { get; set; }
    [Export] public AudioStream Phase2StingerSfx { get; set; }
    [Export] public AudioStream DeathStingerSfx { get; set; }

    [ExportGroup("Settings")]
    [Export] public float HitCooldownSeconds { get; set; } = 0.25f;
    [Export] public float FootstepPitchMin { get; set; } = 0.8f;
    [Export] public float FootstepPitchMax { get; set; } = 0.95f;
    [Export] public float IdleVolumeDb { get; set; } = -6f;

    private Enemy _enemy;
    private BossController _boss;

    private AudioStreamPlayer3D _idlePlayer;
    private AudioStreamPlayer3D _footstepPlayer;
    private AudioStreamPlayer3D _windUpPlayer;
    private AudioStreamPlayer3D _impactPlayer;
    private AudioStreamPlayer3D _hitPlayer;
    private AudioStreamPlayer _roarPlayer;
    private AudioStreamPlayer _stingerPlayer;

    private float _lastHealth = -1f;
    private double _hitCooldownTimer = 0.0;
    private bool _isDead = false;

    public override void _Ready()
    {
        SetupPlayers();
        BindReferences();
        UpdateIdleLoop();
    }

    public override void _ExitTree()
    {
        UnbindReferences();
    }

    public override void _Process(double delta)
    {
        if (_hitCooldownTimer > 0.0)
            _hitCooldownTimer = Mathf.Max(0.0, _hitCooldownTimer - delta);

        UpdateIdleLoop();
    }

    /// <summary>
    /// Public hook for AnimationPlayer call-method tracks.
    /// Plays a footstep with slight downward pitch randomization (0.8–0.95).
    /// </summary>
    public void PlayFootstep()
    {
        if (_isDead || FootstepSfx == null || _footstepPlayer == null)
            return;

        _footstepPlayer.Stream = FootstepSfx;
        _footstepPlayer.PitchScale = (float)GD.RandRange(FootstepPitchMin, FootstepPitchMax);
        _footstepPlayer.Play();
    }

    /// <summary>
    /// Plays the boss roar. Public so the intro cutscene (Step 5) can trigger it directly.
    /// </summary>
    public void PlayRoar()
    {
        if (RoarSfx == null || _roarPlayer == null)
            return;

        _roarPlayer.Stream = RoarSfx;
        _roarPlayer.Play();
    }

    private void SetupPlayers()
    {
        _idlePlayer = Create3DPlayer("IdleBreathingPlayer", IdleVolumeDb);
        _footstepPlayer = Create3DPlayer("FootstepPlayer");
        _windUpPlayer = Create3DPlayer("WindUpPlayer");
        _impactPlayer = Create3DPlayer("ImpactPlayer");
        _hitPlayer = Create3DPlayer("HitPlayer");

        _roarPlayer = Create2DPlayer("RoarPlayer");
        _stingerPlayer = Create2DPlayer("StingerPlayer");
    }

    private AudioStreamPlayer3D Create3DPlayer(string name, float volumeDb = 0f)
    {
        var player = new AudioStreamPlayer3D
        {
            Name = name,
            VolumeDb = volumeDb
        };
        AddChild(player);
        return player;
    }

    private AudioStreamPlayer Create2DPlayer(string name, float volumeDb = 0f)
    {
        var player = new AudioStreamPlayer
        {
            Name = name,
            VolumeDb = volumeDb
        };
        AddChild(player);
        return player;
    }

    private void BindReferences()
    {
        _enemy = GetParentOrNull<Enemy>();
        if (_enemy != null)
        {
            _lastHealth = _enemy.Health;
            _enemy.HealthChanged += OnHealthChanged;
            _enemy.Died += OnDied;

            _boss = _enemy.GetNodeOrNull<BossController>("BossController");
            if (_boss == null)
            {
                foreach (var child in _enemy.GetChildren())
                {
                    if (child is BossController bc)
                    {
                        _boss = bc;
                        break;
                    }
                }
            }
        }

        if (_boss != null)
        {
            _boss.PhaseChanged += OnPhaseChanged;
            _boss.AttackTelegraphStarted += OnAttackTelegraphStarted;
            _boss.AttackExecuted += OnAttackExecuted;
        }
    }

    private void UnbindReferences()
    {
        if (_enemy != null && GodotObject.IsInstanceValid(_enemy))
        {
            _enemy.HealthChanged -= OnHealthChanged;
            _enemy.Died -= OnDied;
        }

        if (_boss != null && GodotObject.IsInstanceValid(_boss))
        {
            _boss.PhaseChanged -= OnPhaseChanged;
            _boss.AttackTelegraphStarted -= OnAttackTelegraphStarted;
            _boss.AttackExecuted -= OnAttackExecuted;
        }

        _enemy = null;
        _boss = null;
    }

    private void UpdateIdleLoop()
    {
        if (_idlePlayer == null || IdleBreathingLoop == null)
            return;

        bool shouldPlay = !_isDead && _enemy != null && GodotObject.IsInstanceValid(_enemy)
                          && _enemy.IsAwake && !_enemy.IsAttacking;

        if (shouldPlay)
        {
            if (_idlePlayer.Stream != IdleBreathingLoop)
                _idlePlayer.Stream = IdleBreathingLoop;

            if (!_idlePlayer.Playing)
                _idlePlayer.Play();
        }
        else if (_idlePlayer.Playing)
        {
            _idlePlayer.Stop();
        }
    }

    private void OnPhaseChanged(int newPhase)
    {
        if (newPhase == 2)
        {
            PlayRoar();
            PlayStinger(Phase2StingerSfx);
        }
    }

    private void OnAttackTelegraphStarted(string attackId, float duration)
    {
        if (_isDead)
            return;

        AudioStream clip = attackId switch
        {
            BossController.GroundSlamId => GroundSlamWindUpSfx,
            BossController.BullChargeId => BullChargeWindUpSfx,
            BossController.ProjectileBarrageId => ProjectileBarrageWindUpSfx,
            BossController.EnragedNovaId => EnragedNovaWindUpSfx,
            _ => null
        };

        if (clip != null && _windUpPlayer != null)
        {
            _windUpPlayer.Stream = clip;
            _windUpPlayer.Play();
        }
    }

    private void OnAttackExecuted(string attackId)
    {
        if (_isDead)
            return;

        AudioStream clip = attackId switch
        {
            BossController.GroundSlamId => GroundSlamImpactSfx,
            BossController.BullChargeId => BullChargeImpactSfx,
            BossController.ProjectileBarrageId => ProjectileBarrageImpactSfx,
            BossController.EnragedNovaId => EnragedNovaImpactSfx,
            _ => null
        };

        if (clip != null && _impactPlayer != null)
        {
            _impactPlayer.Stream = clip;
            _impactPlayer.Play();
        }
    }

    private void OnHealthChanged(float currentHealth, float maxHealth)
    {
        if (_isDead || HitSfx == null || _hitPlayer == null)
        {
            _lastHealth = currentHealth;
            return;
        }

        if (_lastHealth >= 0f && currentHealth < _lastHealth && _hitCooldownTimer <= 0.0)
        {
            _hitPlayer.Stream = HitSfx;
            _hitPlayer.Play();
            _hitCooldownTimer = Mathf.Max(0.25f, HitCooldownSeconds);
        }

        _lastHealth = currentHealth;
    }

    private void OnDied()
    {
        _isDead = true;

        if (_idlePlayer != null && _idlePlayer.Playing)
            _idlePlayer.Stop();

        PlayStinger(DeathStingerSfx);
    }

    private void PlayStinger(AudioStream clip)
    {
        if (clip == null || _stingerPlayer == null)
            return;

        _stingerPlayer.Stream = clip;
        _stingerPlayer.Play();
    }
}
