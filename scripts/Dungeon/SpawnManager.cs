using Godot;
using Godot.Collections;
using System.Collections.Generic;
using GameGlobals;

public partial class SpawnManager : Node3D
{
    [Export] public string CurrentDungeon;
    [Export] public int Floor;
    [Export] public WaveType WaveType;
    [Export] private Marker3D? _bossSpawnPoint;

    private List<Marker3D> _spawnPoints = new();
    private DungeonSpawnData _spawnData;
    private Array<string> _mobList;
    private Enemy? _spawnedBoss;
    private BossController? _spawnedBossController;

    public override void _Ready()
    {
        // Load Dungeon Data
        CurrentDungeon = GameManager.Instance.DungeonRun.CurrentDungeon;
        Floor = GameManager.Instance.DungeonRun.CurrentFloor;

        // Load mobs for this dungeon
        string resourcePath = $"res://resources/{CurrentDungeon}MobList.tres";
        _spawnData = GD.Load<DungeonSpawnData>(resourcePath);

        if (_spawnData == null)
        {
            GD.PrintErr($"SpawnManager: Could not load resource at '{resourcePath}'. Check the path and CurrentDungeon value.");
            return;
        }

        // Kukuhain yung listahan ng mobs
        _mobList = _spawnData.GetEnemies(Floor);

        if (_mobList == null || _mobList.Count == 0)
        {
            GD.PrintErr($"SpawnManager: Mob list for Floor '{Floor}' is empty or null!");
            return;
        }

        GD.Print($"SpawnManager _Ready: Floor={Floor}, WaveType={WaveType}");

        // Spawn boss agad if wave type is boss (naka-dormant muna siya hanggang pumasok sa RoomTrigger)
        if (WaveType == WaveType.Boss)
        {
            SpawnBoss();
            return;
        }

        foreach (var child in GetChildren())
        {
            // Get all spawn points
            if (child is Marker3D marker)
            {
                _spawnPoints.Add(marker);
            }
        }

        GD.Print($"SpawnManager ready: {_spawnPoints.Count} spawn points, {_mobList.Count} mob types loaded.");
    }

    public List<Enemy> SpawnMobs(int mobCount)
    {
        var spawned = new List<Enemy>();

        if (_spawnPoints.Count == 0)
        {
            GD.PushWarning("No spawn points found for this dungeon!");
            return spawned;
        }

        // Shuffle spawn points so enemies don't stack on the same position
        var shuffledPoints = new List<Marker3D>(_spawnPoints);
        Shuffle(shuffledPoints);
        int spawnIndex = 0;

        for (int i = 0; i < mobCount; i++)
        {
            // If we've used all spawn points, re-shuffle and cycle again
            if (spawnIndex >= shuffledPoints.Count)
            {
                Shuffle(shuffledPoints);
                spawnIndex = 0;
            }

            // Choose a random mob
            int randomMobIndex = GD.RandRange(0, _mobList.Count - 1);
            // Choose spawn point
            Marker3D spawnPoint = shuffledPoints[spawnIndex];
            Enemy mob = EnemySystem.Create(_mobList[randomMobIndex]);
            if (mob == null)
                continue;

            spawnIndex++;

            GetParent().AddChild(mob);
            mob.GlobalPosition = spawnPoint.GlobalPosition;
            spawned.Add(mob);
        }

        return spawned;
    }

    // Fisher-Yates Shuffle
    private static void Shuffle<T>(List<T> list)
    {
        for (int i = list.Count - 1; i > 0; i--)
        {
            int j = GD.RandRange(0, i);
            (list[i], list[j]) = (list[j], list[i]);
        }
    }

    private void SpawnBoss()
    {
        if (_mobList == null || _mobList.Count == 0)
        {
            GD.PrintErr("SpawnManager: Walang boss sa _mobList!");
            return;
        }

        if (_bossSpawnPoint == null)
        {
            GD.PrintErr("SpawnManager: Hindi naka-assign ang _bossSpawnPoint sa Inspector!");
            return;
        }

        Enemy boss = EnemySystem.Create(_mobList[0]);
        if (boss == null)
        {
            GD.PrintErr($"SpawnManager: EnemySystem.Create failed for '{_mobList[0]}'");
            return;
        }

        var bossController = new BossController { Name = "BossController" };
        boss.AddChild(bossController);

        _spawnedBoss = boss;
        _spawnedBossController = bossController;

        // Gamitin ang CallDeferred para safe mag-AddChild habang naglo-load pa ang parent scene
        GetParent().CallDeferred(Node.MethodName.AddChild, boss);

        // I-set ang position at boss stats pagkatapos ma-add sa SceneTree
        Callable.From(() =>
        {
            if (IsInstanceValid(boss))
            {
                boss.GlobalPosition = _bossSpawnPoint.GlobalPosition;
                bossController.ApplyBossSetup();
                GD.Print($"Boss spawned (dormant) at {boss.GlobalPosition}");
            }
        }).CallDeferred();
    }

    // Tinatawag ng RoomTrigger pagkapasok ng player sa room
    public Enemy? ActivateBoss()
    {
        if (IsInstanceValid(_spawnedBoss))
        {
            if (IsInstanceValid(_spawnedBossController))
            {
                _spawnedBossController.WakeUp();
            }
            else
            {
                _spawnedBoss.WakeUp();
            }
            return _spawnedBoss;
        }
        return null;
    }
}