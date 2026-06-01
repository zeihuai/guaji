using System;

/// <summary>
/// 词缀运行时实例
/// </summary>
[Serializable]
public class AffixRuntime
{
    public AffixConfig config;
    public Rarity rarity;
    public int level;
    public int stackCount;
    public string runtimeId;

    public AffixRuntime(AffixConfig config, Rarity rarity, int level, int stackCount = 1)
    {
        this.config = config;
        this.rarity = rarity;
        this.level = level;
        this.stackCount = stackCount;
        this.runtimeId = Guid.NewGuid().ToString();
    }

    /// <summary>判断是否对当前核心生效</summary>
    public bool IsActiveFor(AttackCoreConfig currentCore)
    {
        if (currentCore == null) return false;
        return config.IsCompatibleWith(currentCore.coreType);
    }

    /// <summary>获取当前等级的数值</summary>
    public AffixLevelValue GetCurrentLevelValue()
    {
        return config.GetLevelValue(level);
    }

    /// <summary>获取品级放大后的主数值</summary>
    public float GetScaledPrimaryValue(ProgressionConfig progression)
    {
        var levelValue = GetCurrentLevelValue();
        float rarityMul = progression.GetRarityMultiplier(rarity);
        return levelValue.primaryValue * rarityMul;
    }

    /// <summary>判断是否可以与另一个词缀合成</summary>
    public bool CanMergeWith(AffixRuntime other, ProgressionConfig progression)
    {
        if (other == null) return false;
        if (config.affixType != other.config.affixType) return false;
        if (rarity != other.rarity) return false;
        if (level != other.level) return false;

        if (level < progression.maxLevel) return true;
        if (level == progression.maxLevel && (int)rarity < (int)progression.maxRarity) return true;

        return false;
    }

    /// <summary>执行合成，返回合成结果</summary>
    public AffixRuntime Merge(ProgressionConfig progression)
    {
        if (level < progression.maxLevel)
        {
            return new AffixRuntime(config, rarity, level + 1);
        }
        else if ((int)rarity < (int)progression.maxRarity)
        {
            return new AffixRuntime(config, (Rarity)((int)rarity + 1), 1);
        }
        return null;
    }

    /// <summary>判断是否可以堆叠（同名同品级同等级）</summary>
    public bool CanStackWith(AffixRuntime other)
    {
        if (other == null) return false;
        return config.affixType == other.config.affixType
            && rarity == other.rarity
            && level == other.level;
    }
}
