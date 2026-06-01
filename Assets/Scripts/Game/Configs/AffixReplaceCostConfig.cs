using UnityEngine;
using System;

/// <summary>
/// 词缀替换成本配置
/// </summary>
[CreateAssetMenu(fileName = "AffixReplaceCostConfig", menuName = "GameConfig/AffixReplaceCostConfig")]
public class AffixReplaceCostConfig : ScriptableObject
{
    [Header("固定成本表（前N次）")]
    public ReplaceCostEntry[] fixedCosts;

    [Header("递增规则（超出固定表后）")]
    public int goldIncrement = 10;
    public int dustIncrement = 10;

    /// <summary>获取第N次替换的成本</summary>
    public ReplaceCostEntry GetCost(int replaceCount)
    {
        if (replaceCount <= 0) return default;
        if (replaceCount <= fixedCosts.Length)
            return fixedCosts[replaceCount - 1];

        // 超出固定表，按递增规则计算
        var lastFixed = fixedCosts[fixedCosts.Length - 1];
        int extraTimes = replaceCount - fixedCosts.Length;
        return new ReplaceCostEntry
        {
            goldCost = lastFixed.goldCost + goldIncrement * extraTimes,
            dustCost = lastFixed.dustCost + dustIncrement * extraTimes,
        };
    }
}

[Serializable]
public struct ReplaceCostEntry
{
    public int goldCost;
    public int dustCost;
}
