using Godot;

/// <summary>
/// Dedicated boss controller component attached as a child of a boss <see cref="Enemy"/>.
/// Owns boss-specific scaling, dormancy, phase tracking, and boss event signals.
/// </summary>
public partial class BossController : Node
{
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

    public int CurrentPhase { get; private set; } = 1;
    public Enemy OwnerEnemy => _enemy;

    private Enemy _enemy;
    private bool _bossSetupApplied = false;

    public override void _Ready()
    {
        BindParentEnemy();
    }

    public override void _ExitTree()
    {
        UnbindEnemy();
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
        _enemy.SetHealthBarVisible(false);
    }

    /// <summary>
    /// Wakes the boss from its dormant state so combat can begin.
    /// </summary>
    public void WakeUp()
    {
        BindParentEnemy();
        _enemy?.WakeUp();
    }

    private void BindParentEnemy()
    {
        if (_enemy != null && GodotObject.IsInstanceValid(_enemy))
            return;

        _enemy = GetParentOrNull<Enemy>();
        if (_enemy != null)
        {
            _enemy.HealthChanged += OnEnemyHealthChanged;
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
            EmitSignal(SignalName.PhaseChanged, CurrentPhase);
        }
    }
}
