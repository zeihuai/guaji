using UnityEngine;
using System;

/// <summary>
/// 怪物技能配置
/// </summary>
[CreateAssetMenu(fileName = "EnemySkillConfig", menuName = "GameConfig/EnemySkillConfig")]
public class EnemySkillConfig : ScriptableObject
{
    [Header("基础信息")]
    public string id;
    public string displayName;
    public EnemySkillType skillType;

    [Header("数值")]
    public float damage;
    public float cooldown;
    public float castTime;
    public float duration;
    public float range;
    public float radius;
    public float projectileSpeed;

    [Header("预警")]
    public float warningTime;
    public GameObject warningPrefab;
    public GameObject effectPrefab;

    [Header("召唤配置（Summon类型用）")]
    public SpawnGroup[] summonGroups;
    public float[] triggerHpPercents;
    public bool canRepeatAtSameThreshold = false;
    public float summonDelay = 0.5f;
    public float spawnAroundRadius = 4f;
}

/// <summary>
/// 刷怪组
/// </summary>
[Serializable]
public struct SpawnGroup
{
    public EnemyConfig enemyConfig;
    public int count;
}
