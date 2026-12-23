using Godot;
using System.Collections.Generic;

/// <summary>
/// Listens to <see cref="BossController"/> and <see cref="Enemy"/> signals to drive
/// attack telegraphs, impact/charge/death particles, hit flashes, and the Phase 2 aura.
/// </summary>
public partial class BossVfxController : Node3D
{
    private const string RingShaderPath = "res://shaders/boss_telegraph_ring.gdshader";
    private const string LaneShaderPath = "res://shaders/boss_telegraph_lane.gdshader";

    [Export] public BossController Controller { get; set; }
    [Export] public float HitFlashDuration { get; set; } = 0.1f;
    [Export] public Color HitFlashColor { get; set; } = new(1f, 0.95f, 0.9f, 0.85f);
    [Export] public Color Phase2AuraColor { get; set; } = new(1f, 0.35f, 0.1f, 0.85f);
    [Export] public float TelegraphGroundOffset { get; set; } = 0.06f;

    private Enemy _enemy;
    private float _lastHealth = -1f;
    private bool _isCharging = false;
    private float _chargeVfxTimer = 0f;

    private Shader _ringShader;
    private Shader _laneShader;

    private MeshInstance3D _activeTelegraph;
    private Tween _telegraphTween;

    private GpuParticles3D _chargeDustParticles;
    private GpuParticles3D _phase2AuraParticles;
    private MeshInstance3D _phase2AuraRing;

    private StandardMaterial3D _hitFlashMaterial;
    private readonly List<GeometryInstance3D> _visualMeshes = new();
    private Tween _hitFlashTween;

    public override void _Ready()
    {
        _ringShader = GD.Load<Shader>(RingShaderPath);
        _laneShader = GD.Load<Shader>(LaneShaderPath);

        _hitFlashMaterial = new StandardMaterial3D
        {
            ShadingMode = BaseMaterial3D.ShadingModeEnum.Unshaded,
            Transparency = BaseMaterial3D.TransparencyEnum.Alpha,
            AlbedoColor = HitFlashColor,
            EmissionEnabled = true,
            Emission = HitFlashColor,
            EmissionEnergyMultiplier = 2.0f
        };

        BindReferences();
        CreatePersistentVfx();
    }

    public override void _ExitTree()
    {
        UnbindReferences();
        ClearTelegraph();
    }

    public override void _PhysicsProcess(double delta)
    {
        if (!_isCharging || _enemy == null || !IsInstanceValid(_enemy))
            return;

        _chargeVfxTimer -= (float)delta;
        if (_enemy.IsOnWall())
        {
            StopChargeDust();
            SpawnOneShotParticles(
                _enemy.GlobalPosition + Vector3.Up * 1.0f,
                new Color(1f, 0.7f, 0.25f),
                amount: 24,
                lifetime: 0.45f,
                speed: 7f,
                scale: 0.14f,
                spread: 60f,
                gravityY: -12f
            );
        }
        else if (_chargeVfxTimer <= 0f)
        {
            StopChargeDust();
        }
    }

    private void BindReferences()
    {
        _enemy = GetParentOrNull<Enemy>();
        if (Controller == null && _enemy != null)
        {
            Controller = _enemy.GetNodeOrNull<BossController>("BossController");
            if (Controller == null)
            {
                foreach (Node child in _enemy.GetChildren())
                {
                    if (child is BossController bc)
                    {
                        Controller = bc;
                        break;
                    }
                }
            }
        }

        if (Controller != null)
        {
            Controller.PhaseChanged += OnPhaseChanged;
            Controller.AttackTelegraphStarted += OnAttackTelegraphStarted;
            Controller.AttackExecuted += OnAttackExecuted;
        }

        if (_enemy != null)
        {
            _lastHealth = _enemy.Health;
            _enemy.HealthChanged += OnEnemyHealthChanged;
            _enemy.Died += OnEnemyDied;
            CacheVisualMeshes(_enemy.Visuals ?? _enemy);
        }
    }

    private void UnbindReferences()
    {
        if (Controller != null && IsInstanceValid(Controller))
        {
            Controller.PhaseChanged -= OnPhaseChanged;
            Controller.AttackTelegraphStarted -= OnAttackTelegraphStarted;
            Controller.AttackExecuted -= OnAttackExecuted;
        }

        if (_enemy != null && IsInstanceValid(_enemy))
        {
            _enemy.HealthChanged -= OnEnemyHealthChanged;
            _enemy.Died -= OnEnemyDied;
        }
    }

    private void CacheVisualMeshes(Node root)
    {
        _visualMeshes.Clear();
        if (root == null) return;
        CollectMeshesRecursive(root);
    }

    private void CollectMeshesRecursive(Node node)
    {
        if (node == this) return;
        if (node is GeometryInstance3D geo && node is not GpuParticles3D)
        {
            _visualMeshes.Add(geo);
        }

        foreach (Node child in node.GetChildren())
        {
            CollectMeshesRecursive(child);
        }
    }

    private void CreatePersistentVfx()
    {
        _chargeDustParticles = BuildParticles(
            new Color(0.75f, 0.65f, 0.52f, 0.8f),
            amount: 22,
            lifetime: 0.45f,
            speed: 2.5f,
            scale: 0.22f,
            spread: 45f,
            gravityY: 1.5f,
            oneShot: false
        );
        _chargeDustParticles.Emitting = false;
        _chargeDustParticles.Position = new Vector3(0f, 0.2f, 0f);
        AddChild(_chargeDustParticles);
    }

    private void OnAttackTelegraphStarted(string attackId, float duration)
    {
        ClearTelegraph();
        if (_enemy == null || !IsInstanceValid(_enemy)) return;

        int phase = Controller?.CurrentPhase ?? 1;

        switch (attackId)
        {
            case BossController.GroundSlamId:
                float slamRadius = phase >= 2 ? 7.0f : 5.5f;
                SpawnRingTelegraph(slamRadius, duration, new Color(1f, 0.22f, 0.08f, 0.85f));
                break;

            case BossController.EnragedNovaId:
                SpawnRingTelegraph(6.5f, duration, new Color(0.95f, 0.1f, 0.35f, 0.9f));
                break;

            case BossController.BullChargeId:
                SpawnLaneTelegraph(width: 2.8f, length: 14f, duration, new Color(1f, 0.45f, 0.1f, 0.85f));
                break;
        }
    }

    private void OnAttackExecuted(string attackId)
    {
        ClearTelegraph();
        if (_enemy == null || !IsInstanceValid(_enemy)) return;

        switch (attackId)
        {
            case BossController.GroundSlamId:
                float slamRadius = (Controller?.CurrentPhase ?? 1) >= 2 ? 7.0f : 5.5f;
                SpawnExpandingRing(_enemy.GlobalPosition, slamRadius, 0.45f, new Color(1f, 0.55f, 0.2f, 0.9f));
                SpawnOneShotParticles(
                    _enemy.GlobalPosition + Vector3.Up * 0.2f,
                    new Color(0.62f, 0.5f, 0.38f),
                    amount: 32,
                    lifetime: 0.65f,
                    speed: 6.5f,
                    scale: 0.22f,
                    spread: 75f,
                    gravityY: -12f
                );
                break;

            case BossController.BullChargeId:
                StartChargeDust(1.1f);
                break;

            case BossController.EnragedNovaId:
                SpawnExpandingRing(_enemy.GlobalPosition, 6.5f, 0.6f, new Color(1f, 0.15f, 0.4f, 0.9f));
                SpawnOneShotParticles(
                    _enemy.GlobalPosition + Vector3.Up * 1.0f,
                    Phase2AuraColor,
                    amount: 36,
                    lifetime: 0.8f,
                    speed: 5.5f,
                    scale: 0.18f,
                    spread: 180f,
                    gravityY: 2f
                );
                break;
        }
    }

    private void OnPhaseChanged(int newPhase)
    {
        if (newPhase < 2 || _enemy == null || !IsInstanceValid(_enemy))
            return;

        SpawnExpandingRing(_enemy.GlobalPosition, 8.0f, 0.7f, Phase2AuraColor);
        EnsurePhase2Aura();
    }

    private void OnEnemyHealthChanged(float currentHealth, float maxHealth)
    {
        if (_lastHealth >= 0f && currentHealth < _lastHealth && currentHealth > 0f)
        {
            TriggerHitFlash();
        }
        _lastHealth = currentHealth;
    }

    private void OnEnemyDied()
    {
        ClearTelegraph();
        StopChargeDust();
        if (_phase2AuraParticles != null)
            _phase2AuraParticles.Emitting = false;
        if (_phase2AuraRing != null)
            _phase2AuraRing.Visible = false;

        if (_enemy == null || !IsInstanceValid(_enemy)) return;

        // Death dark smoke + ember burst
        SpawnOneShotParticles(
            _enemy.GlobalPosition + Vector3.Up * 1.2f,
            new Color(0.18f, 0.14f, 0.16f, 0.9f),
            amount: 40,
            lifetime: 1.2f,
            speed: 3.5f,
            scale: 0.45f,
            spread: 180f,
            gravityY: 1.5f
        );
        SpawnOneShotParticles(
            _enemy.GlobalPosition + Vector3.Up * 1.2f,
            new Color(1f, 0.45f, 0.1f, 1f),
            amount: 28,
            lifetime: 0.9f,
            speed: 6f,
            scale: 0.14f,
            spread: 180f,
            gravityY: 3f
        );
    }

    private void SpawnRingTelegraph(float radius, float duration, Color color)
    {
        if (_ringShader == null) return;

        var mat = new ShaderMaterial { Shader = _ringShader };
        mat.SetShaderParameter("telegraph_color", color);
        mat.SetShaderParameter("progress", 0f);

        var quad = new QuadMesh
        {
            Size = new Vector2(radius * 2f, radius * 2f),
            Orientation = PlaneMesh.OrientationEnum.Y
        };

        var mesh = new MeshInstance3D
        {
            Mesh = quad,
            MaterialOverride = mat,
            CastShadow = GeometryInstance3D.ShadowCastingSetting.Off,
            Position = new Vector3(0f, TelegraphGroundOffset, 0f)
        };

        AddChild(mesh);
        _activeTelegraph = mesh;

        _telegraphTween = CreateTween();
        _telegraphTween.TweenMethod(
            Callable.From<float>(v => mat.SetShaderParameter("progress", v)),
            0f, 1f, Mathf.Max(0.05f, duration)
        );
    }

    private void SpawnLaneTelegraph(float width, float length, float duration, Color color)
    {
        if (_laneShader == null) return;

        var mat = new ShaderMaterial { Shader = _laneShader };
        mat.SetShaderParameter("telegraph_color", color);
        mat.SetShaderParameter("progress", 0f);

        var quad = new QuadMesh
        {
            Size = new Vector2(width, length),
            Orientation = PlaneMesh.OrientationEnum.Y
        };

        Vector3 forward = GetFacingDirection();
        var mesh = new MeshInstance3D
        {
            Mesh = quad,
            MaterialOverride = mat,
            CastShadow = GeometryInstance3D.ShadowCastingSetting.Off,
            TopLevel = true
        };

        AddChild(mesh);
        Vector3 startPos = _enemy.GlobalPosition + Vector3.Up * TelegraphGroundOffset + forward * (length * 0.5f);
        mesh.GlobalPosition = startPos;
        mesh.LookAt(startPos + forward, Vector3.Up);
        _activeTelegraph = mesh;

        _telegraphTween = CreateTween();
        _telegraphTween.TweenMethod(
            Callable.From<float>(v => mat.SetShaderParameter("progress", v)),
            0f, 1f, Mathf.Max(0.05f, duration)
        );
    }

    private void ClearTelegraph()
    {
        if (_telegraphTween != null && _telegraphTween.IsRunning())
            _telegraphTween.Kill();
        _telegraphTween = null;

        if (_activeTelegraph != null && IsInstanceValid(_activeTelegraph))
            _activeTelegraph.QueueFree();
        _activeTelegraph = null;
    }

    private void SpawnExpandingRing(Vector3 worldPos, float targetRadius, float duration, Color color)
    {
        var torus = new TorusMesh
        {
            InnerRadius = 0.85f,
            OuterRadius = 1.0f,
            Rings = 24,
            RingSegments = 8
        };

        var mat = new StandardMaterial3D
        {
            ShadingMode = BaseMaterial3D.ShadingModeEnum.Unshaded,
            Transparency = BaseMaterial3D.TransparencyEnum.Alpha,
            AlbedoColor = color,
            EmissionEnabled = true,
            Emission = color,
            EmissionEnergyMultiplier = 1.6f
        };

        var ring = new MeshInstance3D
        {
            Mesh = torus,
            MaterialOverride = mat,
            CastShadow = GeometryInstance3D.ShadowCastingSetting.Off,
            TopLevel = true,
            GlobalPosition = worldPos + Vector3.Up * 0.12f,
            Scale = new Vector3(0.4f, 0.25f, 0.4f)
        };

        GetTree().CurrentScene.AddChild(ring);

        var tween = CreateTween().SetParallel(true);
        tween.TweenProperty(ring, "scale", new Vector3(targetRadius, 0.15f, targetRadius), duration)
            .SetTrans(Tween.TransitionType.Cubic).SetEase(Tween.EaseType.Out);
        tween.TweenProperty(mat, "albedo_color:a", 0f, duration);
        tween.Chain().TweenCallback(Callable.From(() =>
        {
            if (IsInstanceValid(ring)) ring.QueueFree();
        }));
    }

    private void EnsurePhase2Aura()
    {
        if (_phase2AuraParticles == null)
        {
            _phase2AuraParticles = BuildParticles(
                Phase2AuraColor,
                amount: 20,
                lifetime: 0.9f,
                speed: 1.8f,
                scale: 0.16f,
                spread: 35f,
                gravityY: 2.2f,
                oneShot: false
            );
            _phase2AuraParticles.Position = new Vector3(0f, 0.8f, 0f);
            AddChild(_phase2AuraParticles);
        }
        _phase2AuraParticles.Emitting = true;

        if (_phase2AuraRing == null)
        {
            var mat = new StandardMaterial3D
            {
                ShadingMode = BaseMaterial3D.ShadingModeEnum.Unshaded,
                Transparency = BaseMaterial3D.TransparencyEnum.Alpha,
                AlbedoColor = new Color(Phase2AuraColor.R, Phase2AuraColor.G, Phase2AuraColor.B, 0.5f),
                EmissionEnabled = true,
                Emission = Phase2AuraColor,
                EmissionEnergyMultiplier = 1.4f
            };
            _phase2AuraRing = new MeshInstance3D
            {
                Mesh = new TorusMesh { InnerRadius = 1.5f, OuterRadius = 1.75f, Rings = 24, RingSegments = 8 },
                MaterialOverride = mat,
                CastShadow = GeometryInstance3D.ShadowCastingSetting.Off,
                Position = new Vector3(0f, 0.08f, 0f)
            };
            AddChild(_phase2AuraRing);
        }
        _phase2AuraRing.Visible = true;
    }

    private void StartChargeDust(float duration)
    {
        _isCharging = true;
        _chargeVfxTimer = duration;
        if (_chargeDustParticles != null)
            _chargeDustParticles.Emitting = true;
    }

    private void StopChargeDust()
    {
        _isCharging = false;
        _chargeVfxTimer = 0f;
        if (_chargeDustParticles != null)
            _chargeDustParticles.Emitting = false;
    }

    private void TriggerHitFlash()
    {
        if (_visualMeshes.Count == 0) return;

        if (_hitFlashTween != null && _hitFlashTween.IsRunning())
            _hitFlashTween.Kill();

        foreach (var mesh in _visualMeshes)
        {
            if (IsInstanceValid(mesh))
                mesh.MaterialOverlay = _hitFlashMaterial;
        }

        _hitFlashTween = CreateTween();
        _hitFlashTween.TweenInterval(HitFlashDuration);
        _hitFlashTween.TweenCallback(Callable.From(() =>
        {
            foreach (var mesh in _visualMeshes)
            {
                if (IsInstanceValid(mesh))
                    mesh.MaterialOverlay = null;
            }
        }));
    }

    private void SpawnOneShotParticles(
        Vector3 worldPos,
        Color color,
        int amount,
        float lifetime,
        float speed,
        float scale,
        float spread,
        float gravityY)
    {
        var particles = BuildParticles(color, amount, lifetime, speed, scale, spread, gravityY, oneShot: true);
        particles.TopLevel = true;
        GetTree().CurrentScene.AddChild(particles);
        particles.GlobalPosition = worldPos;
        particles.Emitting = true;

        var timer = GetTree().CreateTimer(lifetime + 0.4f);
        timer.Timeout += () =>
        {
            if (IsInstanceValid(particles))
                particles.QueueFree();
        };
    }

    private static GpuParticles3D BuildParticles(
        Color color,
        int amount,
        float lifetime,
        float speed,
        float scale,
        float spread,
        float gravityY,
        bool oneShot)
    {
        var processMat = new ParticleProcessMaterial
        {
            Direction = new Vector3(0f, 1f, 0f),
            Spread = spread,
            InitialVelocityMin = speed * 0.5f,
            InitialVelocityMax = speed,
            Gravity = new Vector3(0f, gravityY, 0f),
            ScaleMin = scale * 0.7f,
            ScaleMax = scale * 1.2f,
            Color = color
        };

        var meshMat = new StandardMaterial3D
        {
            ShadingMode = BaseMaterial3D.ShadingModeEnum.Unshaded,
            Transparency = BaseMaterial3D.TransparencyEnum.Alpha,
            VertexColorUseAsAlbedo = true,
            AlbedoColor = color
        };

        return new GpuParticles3D
        {
            Amount = amount,
            Lifetime = lifetime,
            OneShot = oneShot,
            Explosiveness = oneShot ? 0.9f : 0f,
            ProcessMaterial = processMat,
            DrawPass1 = new BoxMesh { Size = Vector3.One, Material = meshMat },
            CastShadow = GeometryInstance3D.ShadowCastingSetting.Off
        };
    }

    private Vector3 GetFacingDirection()
    {
        if (_enemy?.Visuals != null)
        {
            Vector3 forward = _enemy.Visuals.GlobalTransform.Basis.Z;
            forward.Y = 0f;
            if (forward.LengthSquared() > 0.0001f)
                return forward.Normalized();
        }
        return Vector3.Forward;
    }
}
