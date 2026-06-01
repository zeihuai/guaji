using UnityEngine;

/// <summary>
/// 通用成长倍率配置
/// 品级倍率、等级倍率、合成规则
/// </summary>
[CreateAssetMenu(fileName = "ProgressionConfig", menuName = "GameConfig/ProgressionConfig")]
public class ProgressionConfig : ScriptableObject
{
    [Header("品级倍率")]
    public float whiteMultiplier = 1.0f;
    public float greenMultiplier = 1.5f;
    public float blueMultiplier = 2.0f;

    [Header("等级倍率")]
    public float level1Multiplier = 1.0f;
    public float level2Multiplier = 1.25f;
    public float level3Multiplier = 1.5f;

    [Header("成长上限")]
    public int maxLevel = 3;
    public Rarity maxRarity = Rarity.Blue;

    [Header("合成规则")]
    public int mergeCount = 2; // 二合一

    /// <summary>获取品级倍率</summary>
    public float GetRarityMultiplier(Rarity rarity)
    {
        return rarity switch
        {
            Rarity.White => whiteMultiplier,
            Rarity.Green => greenMultiplier,
            Rarity.Blue => blueMultiplier,
            _ => 1f,
        };
    }

    /// <summary>获取等级倍率</summary>
    public float GetLevelMultiplier(int level)
    {
        return level switch
        {
            1 => level1Multiplier,
            2 => level2Multiplier,
            3 => level3Multiplier,
            _ => 1f,
        };
    }
}
