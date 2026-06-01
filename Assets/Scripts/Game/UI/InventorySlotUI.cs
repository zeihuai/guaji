using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 单个背包格子 UI。
/// 根据 ItemSlot 中的物品品级切换边框颜色，并显示图标、等级和堆叠数量。
/// </summary>
public class InventorySlotUI : MonoBehaviour
{
    [Header("组件")]
    [SerializeField] private Image backgroundImage;
    [SerializeField] private Image rarityFrameImage;
    [SerializeField] private Image iconImage;
    [SerializeField] private TMP_Text levelText;
    [SerializeField] private TMP_Text countText;

    [Header("空格颜色")]
    [SerializeField] private Color emptyFrameColor = new Color(0.45f, 0.33f, 0.20f, 1f);
    [SerializeField] private Color emptyBackgroundColor = new Color(0.08f, 0.07f, 0.05f, 0.92f);

    [Header("品级颜色")]
    [SerializeField] private Color whiteColor = new Color(0.72f, 0.62f, 0.46f, 1f);
    [SerializeField] private Color greenColor = new Color(0.42f, 0.78f, 0.28f, 1f);
    [SerializeField] private Color blueColor = new Color(0.26f, 0.58f, 0.95f, 1f);

    public void SetItem(ItemSlot slot)
    {
        if (slot == null)
        {
            Clear();
            return;
        }

        Rarity rarity = GetRarity(slot);
        SetFrameColor(GetRarityColor(rarity));
        SetIcon(GetIcon(slot));

        if (levelText != null)
            levelText.text = $"Lv.{GetLevel(slot)}";

        if (countText != null)
            countText.text = slot.stackCount > 1 ? slot.stackCount.ToString() : string.Empty;
    }

    public void Clear()
    {
        if (backgroundImage != null)
            backgroundImage.color = emptyBackgroundColor;

        SetFrameColor(emptyFrameColor);
        SetIcon(null);

        if (levelText != null)
            levelText.text = string.Empty;

        if (countText != null)
            countText.text = string.Empty;
    }

    public void PreviewRarity(Rarity rarity)
    {
        SetFrameColor(GetRarityColor(rarity));
    }

    private void SetFrameColor(Color color)
    {
        if (rarityFrameImage != null)
            rarityFrameImage.color = color;
    }

    private void SetIcon(Sprite icon)
    {
        if (iconImage == null) return;

        iconImage.sprite = icon;
        iconImage.enabled = icon != null;
    }

    private Rarity GetRarity(ItemSlot slot)
    {
        return slot.itemType switch
        {
            ItemType.AttackCore when slot.attackCore != null => slot.attackCore.rarity,
            ItemType.Affix when slot.affix != null => slot.affix.rarity,
            _ => Rarity.White,
        };
    }

    private int GetLevel(ItemSlot slot)
    {
        return slot.itemType switch
        {
            ItemType.AttackCore when slot.attackCore != null => slot.attackCore.level,
            ItemType.Affix when slot.affix != null => slot.affix.level,
            _ => 1,
        };
    }

    private Sprite GetIcon(ItemSlot slot)
    {
        return slot.itemType switch
        {
            ItemType.AttackCore when slot.attackCore?.config != null => slot.attackCore.config.icon,
            ItemType.Affix when slot.affix?.config != null => slot.affix.config.icon,
            _ => null,
        };
    }

    private Color GetRarityColor(Rarity rarity)
    {
        return rarity switch
        {
            Rarity.Green => greenColor,
            Rarity.Blue => blueColor,
            _ => whiteColor,
        };
    }
}
