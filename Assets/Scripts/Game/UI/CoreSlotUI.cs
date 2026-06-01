using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 核心技能格子。点击后通知外层面板切换当前核心。
/// </summary>
public class CoreSlotUI : MonoBehaviour
{
    [Header("组件")]
    [SerializeField] private Button button;
    [SerializeField] private Image frameImage;
    [SerializeField] private Image iconImage;
    [SerializeField] private TMP_Text nameText;
    [SerializeField] private TMP_Text levelText;

    [Header("颜色")]
    [SerializeField] private Color emptyColor = new Color(0.28f, 0.22f, 0.16f, 1f);
    [SerializeField] private Color normalColor = new Color(0.45f, 0.36f, 0.22f, 1f);
    [SerializeField] private Color selectedColor = new Color(0.95f, 0.72f, 0.25f, 1f);
    [SerializeField] private Color whiteColor = new Color(0.72f, 0.62f, 0.46f, 1f);
    [SerializeField] private Color greenColor = new Color(0.42f, 0.78f, 0.28f, 1f);
    [SerializeField] private Color blueColor = new Color(0.26f, 0.58f, 0.95f, 1f);

    private AttackCoreRuntime core;
    private Action<AttackCoreRuntime> onClicked;

    public AttackCoreRuntime Core => core;

    private void Reset()
    {
        button = GetComponent<Button>();
        frameImage = GetComponent<Image>();
    }

    public void SetCore(AttackCoreRuntime value, Action<AttackCoreRuntime> clickHandler)
    {
        core = value;
        onClicked = clickHandler;

        if (button == null)
            button = GetComponent<Button>();

        if (button != null)
        {
            button.onClick.RemoveListener(HandleClicked);
            button.onClick.AddListener(HandleClicked);
            button.interactable = core != null;
        }

        if (core == null)
        {
            Clear();
            return;
        }

        if (frameImage != null)
            frameImage.color = GetRarityColor(core.rarity);

        if (iconImage != null)
        {
            iconImage.sprite = core.config != null ? core.config.icon : null;
            iconImage.enabled = iconImage.sprite != null;
        }

        if (nameText != null)
            nameText.text = core.config != null ? core.config.displayName : "核心";

        if (levelText != null)
            levelText.text = $"Lv.{core.level}";
    }

    public void SetSelected(bool selected)
    {
        if (core == null || frameImage == null) return;
        frameImage.color = selected ? selectedColor : GetRarityColor(core.rarity);
    }

    public void Clear()
    {
        if (frameImage != null)
            frameImage.color = emptyColor;

        if (iconImage != null)
        {
            iconImage.sprite = null;
            iconImage.enabled = false;
        }

        if (nameText != null)
            nameText.text = string.Empty;

        if (levelText != null)
            levelText.text = string.Empty;
    }

    private void HandleClicked()
    {
        if (core != null)
            onClicked?.Invoke(core);
    }

    private Color GetRarityColor(Rarity rarity)
    {
        return rarity switch
        {
            Rarity.Green => greenColor,
            Rarity.Blue => blueColor,
            Rarity.White => whiteColor,
            _ => normalColor,
        };
    }
}
