using System;
using System.Collections.Generic;

/// <summary>
/// 本轮挑战状态
/// 保存当前挑战中的所有运行时数据
/// </summary>
[Serializable]
public class RunState
{
    // 关卡进度
    public int currentLevelIndex;

    // 装备
    public AttackCoreRuntime equippedCore;
    public AffixRuntime[] affixSlots;

    // 背包
    public List<ItemSlot> inventorySlots;
    public int maxInventorySlots = 16;

    // 资源
    public int gold;
    public int dust;

    // 本轮状态
    public int affixReplaceCount;
    public int killCount;
    public bool defeatedFinalBoss;

    public RunState()
    {
        currentLevelIndex = 0;
        affixSlots = new AffixRuntime[4];
        inventorySlots = new List<ItemSlot>();
        maxInventorySlots = 16;
        gold = 0;
        dust = 0;
        affixReplaceCount = 0;
        killCount = 0;
        defeatedFinalBoss = false;
    }

    /// <summary>重置为新一轮</summary>
    public void Reset()
    {
        currentLevelIndex = 0;
        equippedCore = null;
        affixSlots = new AffixRuntime[4];
        inventorySlots.Clear();
        gold = 0;
        dust = 0;
        affixReplaceCount = 0;
        killCount = 0;
        defeatedFinalBoss = false;
    }
}

/// <summary>
/// 背包格子
/// </summary>
[Serializable]
public class ItemSlot
{
    public ItemType itemType;
    public AttackCoreRuntime attackCore;
    public AffixRuntime affix;
    public int stackCount;

    public ItemSlot(AttackCoreRuntime core)
    {
        itemType = ItemType.AttackCore;
        attackCore = core;
        stackCount = 1;
    }

    public ItemSlot(AffixRuntime affix)
    {
        itemType = ItemType.Affix;
        this.affix = affix;
        stackCount = affix.stackCount;
    }
}
