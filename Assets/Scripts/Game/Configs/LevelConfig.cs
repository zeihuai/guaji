using UnityEngine;
using System;

/// <summary>
/// 关卡配置
/// </summary>
[CreateAssetMenu(fileName = "LevelConfig", menuName = "GameConfig/LevelConfig")]
public class LevelConfig : ScriptableObject
{
    [Header("基础信息")]
    public int levelIndex;
    public string displayName;
    public LevelObjectiveType objectiveType;

    [Header("时间")]
    public float targetDuration;    // 目标通关时间或生存时间
    public float timeLimit;         // Boss关限时（0表示无限时）

    [Header("难度倍率")]
    public float enemyHpMultiplier = 1f;
    public float enemyDamageMultiplier = 1f;
    public float resourceMultiplier = 1f;

    [Header("品级表")]
    public RarityChance rarityTable;

    [Header("刷怪时间轴")]
    public SpawnWave[] spawnWaves;

    [Header("精英配置")]
    public EliteSpawnEntry[] eliteSpawns;

    [Header("Boss（可为空）")]
    public EnemyConfig bossConfig;
}

/// <summary>
/// 刷怪波次
/// </summary>
[Serializable]
public struct SpawnWave
{
    public float startTime;
    public float endTime;
    public float spawnInterval;
    public int maxAlive;
    public SpawnGroup[] spawnGroups;
}

/// <summary>
/// 精英刷新配置
/// </summary>
[Serializable]
public struct EliteSpawnEntry
{
    public float spawnTime;         // 出现时间
    public EnemyConfig eliteConfig;
}
