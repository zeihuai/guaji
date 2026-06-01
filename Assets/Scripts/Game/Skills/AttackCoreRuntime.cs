using System;

/// <summary>
/// 攻击核心运行时实例
/// 保存本局中某个攻击核心的等级、品级、冷却等状态
/// </summary>
[Serializable]
public class AttackCoreRuntime
{
    public AttackCoreConfig config;
    public Rarity rarity;
    public int level;
    public float cooldownTimer;
    public string runtimeId;

    public AttackCoreRuntime(AttackCoreConfig config, Rarity rarity, int level)
    {
        this.config = config;
        this.rarity = rarity;
        this.level = level;
        this.cooldownTimer = 0f;
        this.runtimeId = Guid.NewGuid().ToString();
    }

    /// <summary>核心成长伤害 = 基础伤害 × 品级倍率 × 等级倍率</summary>
    public float GetGrowthDamage(ProgressionConfig progression)
    {
        float rarityMul = progression.GetRarityMultiplier(rarity);
        float levelMul = progression.GetLevelMultiplier(level);
        return config.baseDamage * rarityMul * levelMul;
    }

    /// <summary>获取当前攻击间隔（未计算冷却缩短词缀）</summary>
    public float GetBaseAttackInterval()
    {
        return config.attackInterval;
    }

    /// <summary>是否可以升级</summary>
    public bool CanLevelUp(int maxLevel)
    {
        return level < maxLevel;
    }

    /// <summary>是否可以升阶</summary>
    public bool CanRarityUp(Rarity maxRarity)
    {
        return (int)rarity < (int)maxRarity;
    }

    /// <summary>判断是否可以与另一个核心合成</summary>
    public bool CanMergeWith(AttackCoreRuntime other, ProgressionConfig progression)
    {
        if (other == null) return false;
        if (config.coreType != other.config.coreType) return false;
        if (rarity != other.rarity) return false;
        if (level != other.level) return false;

        // 同品级同等级：如果未满级可升级，满级可升阶
        if (level < progression.maxLevel) return true;
        if (level == progression.maxLevel && (int)rarity < (int)progression.maxRarity) return true;

        return false;
    }

    /// <summary>执行合成，返回合成结果</summary>
    public AttackCoreRuntime Merge(ProgressionConfig progression)
    {
        if (level < progression.maxLevel)
        {
            return new AttackCoreRuntime(config, rarity, level + 1);
        }
        else if ((int)rarity < (int)progression.maxRarity)
        {
            return new AttackCoreRuntime(config, (Rarity)((int)rarity + 1), 1);
        }
        return null;
    }
}
