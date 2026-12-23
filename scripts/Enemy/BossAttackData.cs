using Godot;

/// <summary>
/// Configuration resource describing a single boss attack's timing, range, and scaling.
/// </summary>
[GlobalClass]
public partial class BossAttackData : Resource
{
    [Export] public string AttackId { get; set; } = "";
    [Export] public float DamageMultiplier { get; set; } = 1.0f;
    [Export] public float Cooldown { get; set; } = 5.0f;
    [Export] public float MinRange { get; set; } = 0.0f;
    [Export] public float MaxRange { get; set; } = 10.0f;
    [Export] public float TelegraphDuration { get; set; } = 0.8f;
    [Export] public int MinPhase { get; set; } = 1;

    public BossAttackData() { }

    public BossAttackData(
        string attackId,
        float damageMultiplier,
        float cooldown,
        float minRange,
        float maxRange,
        float telegraphDuration,
        int minPhase = 1)
    {
        AttackId = attackId;
        DamageMultiplier = damageMultiplier;
        Cooldown = cooldown;
        MinRange = minRange;
        MaxRange = maxRange;
        TelegraphDuration = telegraphDuration;
        MinPhase = minPhase;
    }
}

