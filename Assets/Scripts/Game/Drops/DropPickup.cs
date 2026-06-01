using UnityEngine;

/// <summary>
/// 掉落物拾取组件
/// 玩家点击或接近后拾取
/// </summary>
public class DropPickup : MonoBehaviour
{
    private ItemType itemType;
    private object itemData;
    private bool isPickedUp = false;

    public ItemType ItemType => itemType;
    public object ItemData => itemData;

    /// <summary>初始化掉落物数据</summary>
    public void Initialize(ItemType type, object data)
    {
        this.itemType = type;
        this.itemData = data;
    }

    /// <summary>玩家进入拾取范围时自动拾取（临时方案，后续改为点击拾取）</summary>
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (isPickedUp) return;
        if (!other.CompareTag("Player")) return;

        Pickup();
    }

    /// <summary>执行拾取</summary>
    public void Pickup()
    {
        if (isPickedUp) return;
        isPickedUp = true;

        // 发布拾取事件
        EventBus.Publish(new OnItemPickedEvent(itemType, itemData));

        // 处理拾取逻辑
        switch (itemType)
        {
            case ItemType.AttackCore:
                HandleCorePickup();
                break;
            case ItemType.Affix:
                HandleAffixPickup();
                break;
            case ItemType.Gold:
                HandleGoldPickup();
                break;
            case ItemType.Dust:
                HandleDustPickup();
                break;
        }

        // 销毁掉落物
        Destroy(gameObject);
    }

    private void HandleCorePickup()
    {
        var core = itemData as AttackCoreRuntime;
        if (core == null) return;

        // 如果玩家没有装备核心，自动装备
        var combat = PlayerController.Instance?.GetComponent<PlayerCombatController>();
        if (combat != null && !combat.HasEquippedCore)
        {
            combat.EquipCore(core);
            Debug.Log($"[Pickup] 自动装备攻击核心: {core.config.displayName}");
        }
        else
        {
            // 进入背包
            Debug.Log($"[Pickup] 攻击核心进入背包: {core.config.displayName}");
            // TODO: 背包系统
        }
    }

    private void HandleAffixPickup()
    {
        var affix = itemData as AffixRuntime;
        if (affix == null) return;

        Debug.Log($"[Pickup] 拾取词缀: {affix.config.displayName}");
        // TODO: 背包系统
    }

    private void HandleGoldPickup()
    {
        int amount = (itemData is int) ? (int)itemData : 0;
        Debug.Log($"[Pickup] 拾取金币: {amount}");
        // TODO: RunState.gold += amount
    }

    private void HandleDustPickup()
    {
        int amount = (itemData is int) ? (int)itemData : 0;
        Debug.Log($"[Pickup] 拾取魔尘: {amount}");
        // TODO: RunState.dust += amount
    }
}
