using UnityEngine;

/// <summary>
/// 攻击核心配置（火球术、毒孢子、闪电球等）
/// </summary>
[CreateAssetMenu(fileName = "AttackCoreConfig", menuName = "GameConfig/AttackCoreConfig")]
public class AttackCoreConfig : ScriptableObject
{
    [Header("基础信息")]
    public string id;
    public string displayName;
    public AttackCoreType coreType;
    public Sprite icon;

    [Header("战斗数值")]
    public float baseDamage;
    public float attackInterval;
    public float range;
    public int initialHitCount = 1;
    public float projectileSpeed = 8f;

    [Header("Prefab")]
    public GameObject projectilePrefab;
    public GameObject vfxPrefab;

    [Header("适配词缀")]
    public AffixType[] compatibleAffixes;

    /// <summary>判断某个词缀是否适配此核心</summary>
    public bool IsAffixCompatible(AffixType affixType)
    {
        if (compatibleAffixes == null) return false;
        for (int i = 0; i < compatibleAffixes.Length; i++)
        {
            if (compatibleAffixes[i] == affixType) return true;
        }
        return false;
    }
}
