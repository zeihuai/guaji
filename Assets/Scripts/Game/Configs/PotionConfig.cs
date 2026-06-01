using UnityEngine;

/// <summary>
/// 蘑菇药剂配置
/// </summary>
[CreateAssetMenu(fileName = "PotionConfig", menuName = "GameConfig/PotionConfig")]
public class PotionConfig : ScriptableObject
{
    [Header("恢复")]
    public float healPercent = 0.35f;

    [Header("冷却")]
    public float cooldown = 20f;

    [Header("使用次数")]
    public int usesPerLevel = 3;

    [Header("自动补血血线")]
    public float autoUseHpPercent = 0.5f;
}
