using Godot;

public partial class PlayerStatsUI : Control
{
    [Export] private ProgressBar _expBar;
    [Export] private ProgressBar _healthBar;
    [Export] private Label _levelLabel;

    private PlayerRuntime _runtime;
    private PlayerProfile _profile;

    public override void _Ready()
    {
        if (GameManager.Instance == null) return;

        _runtime = GameManager.Instance.PlayerRuntime;
        _profile = GameManager.Instance.PlayerProfile;

        if (_runtime != null)
        {
            _runtime.HealthChanged += OnHealthChanged;
            SyncHealth(_runtime.CurrentHealth, _runtime.MaxHealth);
        }

        if (_profile != null)
        {
            _profile.ExperienceChanged += OnExperienceChanged;
            SyncExperience(_profile.Experience, _profile.Level);
        }
    }

    public override void _ExitTree()
    {
        if (_runtime != null)
        {
            _runtime.HealthChanged -= OnHealthChanged;
        }

        if (_profile != null)
        {
            _profile.ExperienceChanged -= OnExperienceChanged;
        }
    }

    private void OnHealthChanged(float currentHealth)
    {
        if (_runtime == null) return;
        SyncHealth(currentHealth, _runtime.MaxHealth);
    }

    private void OnExperienceChanged(int experience)
    {
        if (_profile == null) return;
        SyncExperience(experience, _profile.Level);
    }

    private void SyncHealth(float currentHealth, float maxHealth)
    {
        if (_healthBar == null) return;

        _healthBar.MaxValue = Mathf.Max(1f, maxHealth);
        _healthBar.Value = Mathf.Clamp(currentHealth, 0f, _healthBar.MaxValue);
    }

    private void SyncExperience(int experience, int level)
    {
        if (_expBar == null) return;

        float maxExp = Mathf.Max(100, level * 100);
        _expBar.MaxValue = maxExp;
        _expBar.Value = Mathf.Clamp(experience, 0f, maxExp);

        if (_levelLabel != null)
        {
            _levelLabel.Text = level.ToString();
        }
    }
}
