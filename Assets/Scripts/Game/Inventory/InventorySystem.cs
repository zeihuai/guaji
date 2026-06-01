using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// 背包系统
/// 管理16格战斗背包
/// </summary>
public class InventorySystem : Singleton<InventorySystem>
{
    [Header("配置")]
    [SerializeField] private int maxSlots = 16;
    [SerializeField] private int maxAffixStack = 5;

    private List<ItemSlot> slots = new List<ItemSlot>();

    // 资源（不占格）
    public int Gold { get; private set; }
    public int Dust { get; private set; }

    public int MaxSlots => maxSlots;
    public int UsedSlots => slots.Count;
    public int FreeSlots => maxSlots - slots.Count;
    public bool IsFull => slots.Count >= maxSlots;
    public List<ItemSlot> Slots => slots;

    /// <summary>重置背包</summary>
    public void Reset()
    {
        slots.Clear();
        Gold = 0;
        Dust = 0;
    }

    /// <summary>添加金币</summary>
    public void AddGold(int amount)
    {
        Gold += amount;
    }

    /// <summary>添加魔尘</summary>
    public void AddDust(int amount)
    {
        Dust += amount;
    }

    /// <summary>消耗金币</summary>
    public bool SpendGold(int amount)
    {
        if (Gold < amount) return false;
        Gold -= amount;
        return true;
    }

    /// <summary>消耗魔尘</summary>
    public bool SpendDust(int amount)
    {
        if (Dust < amount) return false;
        Dust -= amount;
        return true;
    }

    /// <summary>尝试添加攻击核心到背包</summary>
    public bool TryAddCore(AttackCoreRuntime core)
    {
        if (IsFull) return false;
        slots.Add(new ItemSlot(core));
        return true;
    }

    /// <summary>尝试添加词缀到背包（支持堆叠）</summary>
    public bool TryAddAffix(AffixRuntime affix)
    {
        // 尝试堆叠
        for (int i = 0; i < slots.Count; i++)
        {
            if (slots[i].itemType != ItemType.Affix) continue;
            if (slots[i].affix == null) continue;
            if (!slots[i].affix.CanStackWith(affix)) continue;
            if (slots[i].stackCount >= maxAffixStack) continue;

            slots[i].stackCount++;
            return true;
        }

        // 无法堆叠，占新格
        if (IsFull) return false;
        slots.Add(new ItemSlot(affix));
        return true;
    }

    /// <summary>移除指定格子</summary>
    public void RemoveSlot(int index)
    {
        if (index >= 0 && index < slots.Count)
        {
            slots.RemoveAt(index);
        }
    }

    /// <summary>获取指定格子</summary>
    public ItemSlot GetSlot(int index)
    {
        if (index >= 0 && index < slots.Count)
            return slots[index];
        return null;
    }

    /// <summary>失败损失50%</summary>
    public void ApplyFailureLoss()
    {
        // 背包道具随机损失50%格子
        int slotsToLose = Mathf.FloorToInt(slots.Count * 0.5f);
        for (int i = 0; i < slotsToLose; i++)
        {
            if (slots.Count == 0) break;
            int randomIndex = Random.Range(0, slots.Count);
            slots.RemoveAt(randomIndex);
        }

        // 金币魔尘损失50%
        int goldLoss = Mathf.FloorToInt(Gold * 0.5f);
        int dustLoss = Mathf.FloorToInt(Dust * 0.5f);
        Gold -= goldLoss;
        Dust -= dustLoss;
    }
}
