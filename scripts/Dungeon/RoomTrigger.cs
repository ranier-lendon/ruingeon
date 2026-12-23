using Godot;
using System;
using GameGlobals;

public partial class RoomTrigger : Area3D
{
    [Export] public Node3D Door;
    [Export] public int MaxWave;
    [Export] public SpawnManager SpawnManager;
    [Export] public int MobsPerWave;
    [Export] public BossStatUI BossStatUI;
    [Export] public BossIntroDirector BossIntroDirector;

    private int _wave = 1;
    private int _aliveEnemies = 0;
    private bool _isActive = false;    // room has been entered
    private bool _isWaveActive = false; // a wave is currently running

    public override void _Ready()
    {
        BodyEntered += OnBodyEntered;
    }

    private void OnBodyEntered(Node3D body)
    {
        if (_isActive) return; // already triggered, ignore re-entries
        if (!body.IsInGroup("player")) return; // siguruhing player ang pumasok bago i-lock ang trigger

        _isActive = true;
        DoorControl(DoorState.Close);

        // Kung Boss room ito, gisingin lang ang naka-spawn nang boss
        if (SpawnManager.WaveType == WaveType.Boss)
        {
            StartBossFight();
        }
        else
        {
            StartWave();
        }
    }

    private void StartBossFight()
    {
        Enemy boss = SpawnManager.ActivateBoss();
        if (boss == null)
        {
            GD.PrintErr("RoomTrigger: Walang nahanap na active boss sa SpawnManager!");
            DoorControl(DoorState.Open);
            return;
        }

        _aliveEnemies = 1;
        boss.Died += OnBossDied;

        if (BossIntroDirector != null)
        {
            BossIntroDirector.PlayIntro(boss, BossStatUI, () =>
            {
                BossStatUI?.BindBoss(boss);
                boss.WakeUp();
            });
        }
        else
        {
            BossStatUI?.BindBoss(boss);
            boss.WakeUp();
        }
    }

    private void OnBossDied()
    {
        _aliveEnemies = 0;
        GD.Print("Boss defeated! Opening door.");
        DoorControl(DoorState.Open);
        GameManager.Instance.EmitSignal(GameManager.SignalName.DungeonComplete);
    }

    private void DoorControl(DoorState state)
    {
        Vector3 targetScale = state == DoorState.Close ? 
            new Vector3(1f, 10f, 0.2f) : 
            new Vector3(1f, 1f, 0.2f);
        
        var tween = CreateTween();
        tween.TweenProperty(Door, "scale", targetScale, 1f).SetTrans(Tween.TransitionType.Cubic).SetEase(Tween.EaseType.Out);
    }

    private void StartWave()
    {
        if (_isWaveActive) return; // prevent spawning while a wave is running
        _isWaveActive = true;

        GD.Print($"Starting wave {_wave}/{MaxWave}...");
        var enemies = SpawnManager.SpawnMobs(MobsPerWave);
        _aliveEnemies = enemies.Count;

        foreach (var enemy in enemies)
        {
            enemy.Died += OnEnemyDied;
        }

        _wave++;
    }

    private void OnEnemyDied()
    {
        _aliveEnemies--;

        if (_aliveEnemies > 0) return;

        // Wave is now cleared
        _isWaveActive = false;

        if (_wave <= MaxWave)
        {
            StartWave();
        }
        else
        {
            GD.Print("All waves cleared! Opening door.");
            DoorControl(DoorState.Open);
        }
    }
}