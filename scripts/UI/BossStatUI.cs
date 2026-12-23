using Godot;

public partial class BossStatUI : Control
{
    [Export] private ProgressBar _healthBar;
    [Export] private Label _nameLabel;
    [Export] private Label _hpLabel;

    [Export] private Control _titleCard;
    [Export] private Label _titleNameLabel;
    [Export] private Label _titleEpithetLabel;

    private Enemy _boss;
    private Tween _titleTween;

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

    public void ShowTitleCard(
        string bossName = "BEHEMOTH",
        string epithet = "Warden of the Ruin",
        float fadeInDuration = 0.4f,
        float holdDuration = 1.5f,
        float fadeOutDuration = 0.6f)
    {
        EnsureTitleCard();
        if (_titleCard == null) return;

        if (_titleNameLabel != null) _titleNameLabel.Text = bossName;
        if (_titleEpithetLabel != null) _titleEpithetLabel.Text = epithet;

        _titleTween?.Kill();
        _titleCard.Modulate = new Color(1f, 1f, 1f, 0f);
        _titleCard.Show();

        _titleTween = CreateTween();
        _titleTween.TweenProperty(_titleCard, "modulate:a", 1f, fadeInDuration)
            .SetTrans(Tween.TransitionType.Cubic).SetEase(Tween.EaseType.Out);
        _titleTween.TweenInterval(holdDuration);
        _titleTween.TweenProperty(_titleCard, "modulate:a", 0f, fadeOutDuration)
            .SetTrans(Tween.TransitionType.Cubic).SetEase(Tween.EaseType.In);
        _titleTween.TweenCallback(Callable.From(() => _titleCard?.Hide()));
    }

    public void HideTitleCardImmediate()
    {
        _titleTween?.Kill();
        _titleTween = null;
        if (_titleCard != null)
        {
            _titleCard.Modulate = new Color(1f, 1f, 1f, 0f);
            _titleCard.Hide();
        }
    }

    private void EnsureTitleCard()
    {
        if (_titleCard != null) return;

        var container = new VBoxContainer
        {
            Name = "BossTitleCard",
            MouseFilter = MouseFilterEnum.Ignore,
            Alignment = BoxContainer.AlignmentMode.Center,
            AnchorLeft = 0.5f,
            AnchorRight = 0.5f,
            AnchorTop = 0.2f,
            AnchorBottom = 0.2f,
            OffsetLeft = -280f,
            OffsetRight = 280f,
            OffsetTop = -45f,
            OffsetBottom = 45f
        };

        var nameLabel = new Label
        {
            HorizontalAlignment = HorizontalAlignment.Center,
            MouseFilter = MouseFilterEnum.Ignore
        };
        nameLabel.AddThemeFontSizeOverride("font_size", 44);
        nameLabel.AddThemeColorOverride("font_outline_color", Colors.Black);
        nameLabel.AddThemeConstantOverride("outline_size", 6);

        var epithetLabel = new Label
        {
            HorizontalAlignment = HorizontalAlignment.Center,
            MouseFilter = MouseFilterEnum.Ignore
        };
        epithetLabel.AddThemeFontSizeOverride("font_size", 20);
        epithetLabel.AddThemeColorOverride("font_color", new Color(0.85f, 0.8f, 0.72f));
        epithetLabel.AddThemeColorOverride("font_outline_color", Colors.Black);
        epithetLabel.AddThemeConstantOverride("outline_size", 3);

        container.AddChild(nameLabel);
        container.AddChild(epithetLabel);
        container.Hide();
        AddChild(container);

        _titleCard = container;
        _titleNameLabel = nameLabel;
        _titleEpithetLabel = epithetLabel;
    }
}
