using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 词缀槽 UI。显示已装词缀、可装词缀类型或锁定状态。
/// </summary>
public class AffixSlotUI : MonoBehaviour
{
    [Header("组件")]
    [SerializeField] private Image frameImage;
    [SerializeField] private Image iconImage;
    [SerializeField] private TMP_Text nameText;
    [SerializeField] private TMP_Text detailText;

    [Header("颜色")]
    [SerializeField] private Color equippedColor = new Color(0.38f, 0.66f, 0.20f, 1f);
    [SerializeField] private Color compatibleColor = new Color(0.24f, 0.34f, 0.20f, 1f);
    [SerializeField] private Color lockedColor = new Color(0.15f, 0.13f, 0.11f, 1f);
    [SerializeField] private Color whiteColor = new Color(0.72f, 0.62f, 0.46f, 1f);
    [SerializeField] private Color greenColor = new Color(0.42f, 0.78f, 0.28f, 1f);
    [SerializeField] private Color blueColor = new Color(0.26f, 0.58f, 0.95f, 1f);

    private void Reset()
    {
        frameImage = GetComponent<Image>();
    }

    public void SetEquippedAffix(AffixRuntime affix)
    {
        if (affix == null)
        {
            SetLocked();
            return;
        }

        if (frameImage != null)
            frameImage.color = GetRarityColor(affix.rarity);

        if (iconImage != null)
        {
            iconImage.sprite = affix.config != null ? affix.config.icon : null;
            iconImage.enabled = iconImage.sprite != null;
        }

        if (nameText != null)
            nameText.text = affix.config != null ? affix.config.displayName : GetAffixName(affix.config?.affixType ?? AffixType.DamageUp);

        if (detailText != null)
            detailText.text = $"Lv.{affix.level} {GetRarityName(affix.rarity)}";
    }

    public void SetCompatibleType(AffixType type)
    {
        if (frameImage != null)
            frameImage.color = compatibleColor;

        if (iconImage != null)
        {
            iconImage.sprite = null;
            iconImage.enabled = false;
        }

        if (nameText != null)
            nameText.text = $"可装：{GetAffixName(type)}";

        if (detailText != null)
            detailText.text = "未装配";
    }

    public void SetLocked()
    {
        if (frameImage != null)
            frameImage.color = lockedColor;

        if (iconImage != null)
        {
            iconImage.sprite = null;
            iconImage.enabled = false;
        }

        if (nameText != null)
            nameText.text = "锁定";

        if (detailText != null)
            detailText.text = string.Empty;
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

    private string GetRarityName(Rarity rarity)
    {
        return rarity switch
        {
            Rarity.Green => "绿",
            Rarity.Blue => "蓝",
            _ => "白",
        };
    }

    private string GetAffixName(AffixType type)
    {
        return type switch
        {
            AffixType.DamageUp => "增伤",
            AffixType.CooldownReduction => "冷却",
            AffixType.RangeUp => "范围",
            AffixType.Burn => "燃烧",
            AffixType.Poison => "中毒",
            AffixType.Explosion => "爆炸",
            AffixType.Chain => "弹射",
            AffixType.Pierce => "穿透",
            _ => type.ToString(),
        };
    }
}
