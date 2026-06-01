using UnityEngine;
using System;

/// <summary>
/// 词缀配置
/// </summary>
[CreateAssetMenu(fileName = "AffixConfig", menuName = "GameConfig/AffixConfig")]
public class AffixConfig : ScriptableObject
{
    [Header("基础信息")]
    public string id;
    public string displayName;
    public AffixType affixType;
    public Sprite icon;

    [Header("适配核心")]
    public AttackCoreType[] compatibleCoreTypes;

    [Header("各等级数值")]
    public AffixLevelValue[] levelValues;

    [Header("描述模板")]
    public string descriptionTemplate;

    /// <summary>判断是否适配某个核心</summary>
    public bool IsCompatibleWith(AttackCoreType coreType)
    {
        if (compatibleCoreTypes == null) return false;
        for (int i = 0; i < compatibleCoreTypes.Length; i++)
        {
            if (compatibleCoreTypes[i] == coreType) return true;
        }
        return false;
    }

    /// <summary>获取指定等级的数值</summary>
    public AffixLevelValue GetLevelValue(int level)
    {
        if (levelValues == null || level < 1 || level > levelValues.Length)
            return default;
        return levelValues[level - 1];
    }
}

/// <summary>
/// 词缀各等级数值
/// </summary>
[Serializable]
public struct AffixLevelValue
{
    [Header("通用")]
    public float primaryValue;      // 主数值（伤害百分比/冷却百分比/范围百分比/每秒伤害/伤害系数）
    public float duration;          // 持续时间（燃烧/中毒用）
    public int count;               // 次数/数量（弹射目标数/穿透数量）
}
