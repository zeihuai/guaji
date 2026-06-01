using UnityEngine;

/// <summary>
/// 敌人配置
/// </summary>
[CreateAssetMenu(fileName = "EnemyConfig", menuName = "GameConfig/EnemyConfig")]
public class EnemyConfig : ScriptableObject
{
    [Header("基础信息")]
    public string id;
    public string displayName;
    public EnemyType enemyType;
    public GameObject prefab;

    [Header("基础数值")]
    public float baseHp;
    public float baseDamage;
    public float moveSpeed;
    public float attackRange;
    public float attackInterval;

    [Header("战斗行为")]
    public bool contactDamageEnabled = false;

    [Header("技能列表")]
    public EnemySkillConfig[] skills;

    [Header("掉落表")]
    public DropTableConfig dropTable;
}
