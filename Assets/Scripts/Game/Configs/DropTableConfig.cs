using UnityEngine;
using System;

/// <summary>
/// 掉落表配置
/// </summary>
[CreateAssetMenu(fileName = "DropTableConfig", menuName = "GameConfig/DropTableConfig")]
public class DropTableConfig : ScriptableObject
{
    [Header("高价值掉落（三选一）")]
    public float affixDropChance = 0.05f;
    public float coreDropChance = 0.01f;
    // noHighValueChance = 1 - affixDropChance - coreDropChance

    [Header("资源掉落（独立判定）")]
    public float goldChance = 0.20f;
    public float dustChance = 0.08f;
    public int goldMin = 5;
    public int goldMax = 10;
    public int dustMin = 1;
    public int dustMax = 3;

    [Header("Boss固定掉落")]
    public bool isBossFixedDrop = false;
    public int bossFixedGold = 100;
    public int bossFixedDust = 30;
}

/// <summary>
/// 品级概率表
/// </summary>
[Serializable]
public struct RarityChance
{
    [Range(0f, 1f)] public float whiteChance;
    [Range(0f, 1f)] public float greenChance;
    [Range(0f, 1f)] public float blueChance;

    /// <summary>根据概率随机品级</summary>
    public Rarity Roll()
    {
        float roll = UnityEngine.Random.value;
        if (roll < blueChance) return Rarity.Blue;
        if (roll < blueChance + greenChance) return Rarity.Green;
        return Rarity.White;
    }
}
