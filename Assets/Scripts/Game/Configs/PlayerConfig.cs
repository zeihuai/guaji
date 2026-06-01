using UnityEngine;

/// <summary>
/// 玩家基础属性配置
/// </summary>
[CreateAssetMenu(fileName = "PlayerConfig", menuName = "GameConfig/PlayerConfig")]
public class PlayerConfig : ScriptableObject
{
    [Header("生命")]
    public float maxHp = 100f;

    [Header("移动")]
    public float moveSpeed = 5f;

    [Header("普通攻击")]
    public float basicAttackDamage = 10f;
    public float basicAttackInterval = 1.2f;
    public float basicAttackRange = 1.5f;

    [Header("受击")]
    public float hitInvincibleTime = 0.3f;

    [Header("自动战斗默认设置")]
    public bool autoAttackEnabledDefault = true;
    public bool autoPotionEnabledDefault = true;
}
