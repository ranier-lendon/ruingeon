using Godot;

public partial class BossStatUI : Control
{
    [Export] private ProgressBar _healthBar;
    [Export] private Label _nameLabel;
    [Export] private Label _hpLabel;

    private Enemy _boss;

    public void BindBoss(Enemy boss, string bossName = "BEHEMOTH")
    {
        UnbindBoss();

        _boss = boss;
        if (_boss == null)
        {
            Hide();
            return;
        }

        if (_nameLabel != null)
        {
            _nameLabel.Text = bossName;
        }

        _boss.HealthChanged += OnBossHealthChanged;
        _boss.Died += OnBossDied;

        OnBossHealthChanged(_boss.Health, _boss.MaxHealth);
        Show();
    }

    public override void _ExitTree()
    {
        UnbindBoss();
    }

    private void UnbindBoss()
    {
        if (_boss != null && GodotObject.IsInstanceValid(_boss))
        {
            _boss.HealthChanged -= OnBossHealthChanged;
            _boss.Died -= OnBossDied;
        }
        _boss = null;
    }

    private void OnBossHealthChanged(float currentHealth, float maxHealth)
    {
        float safeMax = Mathf.Max(1f, maxHealth);
        float clamped = Mathf.Clamp(currentHealth, 0f, safeMax);

        if (_healthBar != null)
        {
            _healthBar.MaxValue = safeMax;
            _healthBar.Value = clamped;
        }

        if (_hpLabel != null)
        {
            _hpLabel.Text = $"{Mathf.CeilToInt(clamped)} / {Mathf.CeilToInt(safeMax)}";
        }
    }

    private void OnBossDied()
    {
        UnbindBoss();
        Hide();
    }
}
