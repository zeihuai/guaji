using System.Collections.Generic;
using MFramework.Event;
using UnityEngine;

/// <summary>
/// 核心与词缀栏联动控制器。
/// 点击核心后，刷新侧边词缀栏显示该核心可用/已装的词缀。
/// </summary>
public class CoreAffixPanelUI : MonoBehaviour,
    IEventReceiver<OnItemPickedEvent>,
    IEventReceiver<OnAttackCoreEquippedEvent>,
    IEventReceiver<OnAffixInsertedEvent>,
    IEventReceiver<OnAffixReplacedEvent>
{
    [Header("核心格")]
    [SerializeField] private CoreSlotUI[] coreSlots;

    [Header("词缀格")]
    [SerializeField] private AffixSlotUI[] affixSlots;

    [Header("引用")]
    [SerializeField] private PlayerCombatController playerCombat;

    private readonly List<AttackCoreRuntime> visibleCores = new List<AttackCoreRuntime>();
    private AttackCoreRuntime selectedCore;

    private void OnEnable()
    {
        EventBus.Subscribe<OnItemPickedEvent>(this);
        EventBus.Subscribe<OnAttackCoreEquippedEvent>(this);
        EventBus.Subscribe<OnAffixInsertedEvent>(this);
        EventBus.Subscribe<OnAffixReplacedEvent>(this);
        Refresh();
    }

    private void OnDisable()
    {
        EventBus.Unsubscribe<OnItemPickedEvent>(this);
        EventBus.Unsubscribe<OnAttackCoreEquippedEvent>(this);
        EventBus.Unsubscribe<OnAffixInsertedEvent>(this);
        EventBus.Unsubscribe<OnAffixReplacedEvent>(this);
    }

    private void Start()
    {
        Refresh();
    }

    public void Refresh()
    {
        ResolveReferences();
        BuildCoreList();
        RefreshCoreSlots();

        if (selectedCore == null && visibleCores.Count > 0)
            SelectCore(visibleCores[0]);
        else
            RefreshAffixSlots();
    }

    public void SelectCore(AttackCoreRuntime core)
    {
        selectedCore = core;

        for (int i = 0; i < coreSlots.Length; i++)
        {
            if (coreSlots[i] != null)
                coreSlots[i].SetSelected(coreSlots[i].Core == selectedCore);
        }

        RefreshAffixSlots();
    }

    public void OnEvent(OnItemPickedEvent evt)
    {
        if (evt.itemType == ItemType.AttackCore || evt.itemType == ItemType.Affix)
            Refresh();
    }

    public void OnEvent(OnAttackCoreEquippedEvent evt)
    {
        selectedCore = evt.core;
        Refresh();
    }

    public void OnEvent(OnAffixInsertedEvent evt)
    {
        RefreshAffixSlots();
    }

    public void OnEvent(OnAffixReplacedEvent evt)
    {
        RefreshAffixSlots();
    }

    private void ResolveReferences()
    {
        if (playerCombat == null && PlayerController.Instance != null)
            playerCombat = PlayerController.Instance.GetComponent<PlayerCombatController>();
    }

    private void BuildCoreList()
    {
        visibleCores.Clear();

        if (playerCombat != null && playerCombat.EquippedCore != null)
            AddCoreIfMissing(playerCombat.EquippedCore);

        if (InventorySystem.Instance != null)
        {
            var slots = InventorySystem.Instance.Slots;
            for (int i = 0; i < slots.Count; i++)
            {
                var slot = slots[i];
                if (slot == null || slot.itemType != ItemType.AttackCore || slot.attackCore == null)
                    continue;

                AddCoreIfMissing(slot.attackCore);
            }
        }

        if (selectedCore != null && !visibleCores.Contains(selectedCore))
            selectedCore = null;
    }

    private void AddCoreIfMissing(AttackCoreRuntime core)
    {
        if (core == null) return;

        for (int i = 0; i < visibleCores.Count; i++)
        {
            if (visibleCores[i] == core)
                return;

            if (!string.IsNullOrEmpty(core.runtimeId) && visibleCores[i].runtimeId == core.runtimeId)
                return;
        }

        visibleCores.Add(core);
    }

    private void RefreshCoreSlots()
    {
        if (coreSlots == null) return;

        for (int i = 0; i < coreSlots.Length; i++)
        {
            if (coreSlots[i] == null) continue;

            AttackCoreRuntime core = i < visibleCores.Count ? visibleCores[i] : null;
            coreSlots[i].SetCore(core, SelectCore);
            coreSlots[i].SetSelected(core != null && core == selectedCore);
        }
    }

    private void RefreshAffixSlots()
    {
        if (affixSlots == null) return;

        if (selectedCore == null || selectedCore.config == null)
        {
            ClearAffixSlots();
            return;
        }

        AffixRuntime[] equippedAffixes = playerCombat != null ? playerCombat.AffixSlots : null;
        AffixType[] compatibleTypes = selectedCore.config.compatibleAffixes;

        for (int i = 0; i < affixSlots.Length; i++)
        {
            if (affixSlots[i] == null) continue;

            AffixRuntime equipped = GetActiveEquippedAffix(equippedAffixes, selectedCore.config, i);
            if (equipped != null)
            {
                affixSlots[i].SetEquippedAffix(equipped);
            }
            else if (compatibleTypes != null && i < compatibleTypes.Length)
            {
                affixSlots[i].SetCompatibleType(compatibleTypes[i]);
            }
            else
            {
                affixSlots[i].SetLocked();
            }
        }
    }

    private AffixRuntime GetActiveEquippedAffix(AffixRuntime[] equippedAffixes, AttackCoreConfig coreConfig, int displayIndex)
    {
        if (equippedAffixes == null || coreConfig == null) return null;

        int activeIndex = 0;
        for (int i = 0; i < equippedAffixes.Length; i++)
        {
            var affix = equippedAffixes[i];
            if (affix == null || !affix.IsActiveFor(coreConfig))
                continue;

            if (activeIndex == displayIndex)
                return affix;

            activeIndex++;
        }

        return null;
    }

    private void ClearAffixSlots()
    {
        for (int i = 0; i < affixSlots.Length; i++)
        {
            if (affixSlots[i] != null)
                affixSlots[i].SetLocked();
        }
    }
}
