/*
    Create enemy with complete data
    Return ng mob
*/

using Godot;
using System;
using System.Collections.Generic;
using EnemyData;
using GameGlobals;

public static class EnemySystem
{
    private static PackedScene EnemyScene = GD.Load<PackedScene>("uid://664pw2uwsg0a");

    public static Enemy Create(string id, WaveType type = WaveType.Normal)
    {
        if (!EnemyDatabase.EnemyList.TryGetValue(id, out EnemyInfo info))
        {
            GD.PrintErr($"EnemySystem: ID '{id}' does not exist in EnemyDatabase.");
            return null;
        }

        Enemy enemy = EnemyScene.Instantiate<Enemy>();
        enemy.AddModel(info.Model);
        enemy.Name = info.Name;
        enemy.MoveSpeed = info.MovementSpeed;
        enemy.StopDistance = info.StopDistance;
        enemy.DetectionRange = info.DetectionRange;
        enemy.Health = info.Health;
        enemy.Damage = info.Damage;
        enemy.AttackRange = info.AttackRange;
        enemy.AttackCooldown = info.AttackCooldown;
        enemy.WalkAnimationSpeed = info.WalkAnimationSpeed;
        enemy.AttackAnimationSpeed = info.AttackAnimationSpeed;
        enemy.AnimationBlendTime = info.AnimationBlendTime;

        if (type == WaveType.Elite)
        {
            enemy.MakeElite();
        }

        return enemy;
    }
}