using MFramework.Event;

// ============================================================
// 游戏事件定义
// 所有系统间通信通过 EventBus 发布/订阅这些事件
// ============================================================

#region 战斗事件

/// <summary>敌人被击杀</summary>
public readonly struct OnEnemyKilledEvent : IEvent
{
    public readonly GameObject enemy;
    public readonly EnemyConfig config;
    public readonly int levelIndex;

    public OnEnemyKilledEvent(GameObject enemy, EnemyConfig config, int levelIndex)
    {
        this.enemy = enemy;
        this.config = config;
        this.levelIndex = levelIndex;
    }
}

/// <summary>玩家受伤</summary>
public readonly struct OnPlayerDamagedEvent : IEvent
{
    public readonly float damage;
    public readonly float currentHp;
    public readonly float maxHp;

    public OnPlayerDamagedEvent(float damage, float currentHp, float maxHp)
    {
        this.damage = damage;
        this.currentHp = currentHp;
        this.maxHp = maxHp;
    }
}

/// <summary>玩家死亡</summary>
public readonly struct OnPlayerDiedEvent : IEvent { }

/// <summary>玩家治疗</summary>
public readonly struct OnPlayerHealedEvent : IEvent
{
    public readonly float amount;
    public readonly float currentHp;

    public OnPlayerHealedEvent(float amount, float currentHp)
    {
        this.amount = amount;
        this.currentHp = currentHp;
    }
}

#endregion

#region 掉落与拾取事件

/// <summary>物品掉落到场景</summary>
public readonly struct OnItemDroppedEvent : IEvent
{
    public readonly GameObject dropObject;
    public readonly ItemType itemType;

    public OnItemDroppedEvent(GameObject dropObject, ItemType itemType)
    {
        this.dropObject = dropObject;
        this.itemType = itemType;
    }
}

/// <summary>物品被拾取</summary>
public readonly struct OnItemPickedEvent : IEvent
{
    public readonly ItemType itemType;
    public readonly object itemData; // AttackCoreRuntime / AffixRuntime / int(金币魔尘数量)

    public OnItemPickedEvent(ItemType itemType, object itemData)
    {
        this.itemType = itemType;
        this.itemData = itemData;
    }
}

#endregion

#region 技能构筑事件

/// <summary>攻击核心装备</summary>
public readonly struct OnAttackCoreEquippedEvent : IEvent
{
    public readonly AttackCoreRuntime core;

    public OnAttackCoreEquippedEvent(AttackCoreRuntime core)
    {
        this.core = core;
    }
}

/// <summary>词缀打入</summary>
public readonly struct OnAffixInsertedEvent : IEvent
{
    public readonly AffixRuntime affix;
    public readonly int slotIndex;

    public OnAffixInsertedEvent(AffixRuntime affix, int slotIndex)
    {
        this.affix = affix;
        this.slotIndex = slotIndex;
    }
}

/// <summary>词缀替换</summary>
public readonly struct OnAffixReplacedEvent : IEvent
{
    public readonly AffixRuntime oldAffix;
    public readonly AffixRuntime newAffix;
    public readonly int slotIndex;

    public OnAffixReplacedEvent(AffixRuntime oldAffix, AffixRuntime newAffix, int slotIndex)
    {
        this.oldAffix = oldAffix;
        this.newAffix = newAffix;
        this.slotIndex = slotIndex;
    }
}

/// <summary>物品合成</summary>
public readonly struct OnItemMergedEvent : IEvent
{
    public readonly ItemType itemType;
    public readonly object resultItem;

    public OnItemMergedEvent(ItemType itemType, object resultItem)
    {
        this.itemType = itemType;
        this.resultItem = resultItem;
    }
}

#endregion

#region 关卡事件

/// <summary>关卡开始</summary>
public readonly struct OnLevelStartedEvent : IEvent
{
    public readonly int levelIndex;
    public readonly LevelConfig config;

    public OnLevelStartedEvent(int levelIndex, LevelConfig config)
    {
        this.levelIndex = levelIndex;
        this.config = config;
    }
}

/// <summary>关卡完成</summary>
public readonly struct OnLevelCompletedEvent : IEvent
{
    public readonly int levelIndex;

    public OnLevelCompletedEvent(int levelIndex)
    {
        this.levelIndex = levelIndex;
    }
}

/// <summary>本轮挑战失败</summary>
public readonly struct OnRunFailedEvent : IEvent
{
    public readonly int failedLevelIndex;

    public OnRunFailedEvent(int failedLevelIndex)
    {
        this.failedLevelIndex = failedLevelIndex;
    }
}

/// <summary>撤离成功</summary>
public readonly struct OnRunExtractedEvent : IEvent
{
    public readonly int extractedLevelIndex;

    public OnRunExtractedEvent(int extractedLevelIndex)
    {
        this.extractedLevelIndex = extractedLevelIndex;
    }
}

/// <summary>药剂使用</summary>
public readonly struct OnPotionUsedEvent : IEvent
{
    public readonly int remainingUses;

    public OnPotionUsedEvent(int remainingUses)
    {
        this.remainingUses = remainingUses;
    }
}

/// <summary>一波怪物全部清除</summary>
public readonly struct OnWaveClearedEvent : IEvent
{
    public readonly int waveIndex;
    public readonly int totalWaves;

    public OnWaveClearedEvent(int waveIndex, int totalWaves)
    {
        this.waveIndex = waveIndex;
        this.totalWaves = totalWaves;
    }
}

/// <summary>所有波次清除，出现传送门</summary>
public readonly struct OnAllWavesClearedEvent : IEvent
{
    public readonly int levelIndex;

    public OnAllWavesClearedEvent(int levelIndex)
    {
        this.levelIndex = levelIndex;
    }
}

#endregion
