using UnityEngine;

/// <summary>
/// 蘑菇药剂控制器
/// 管理药剂使用、冷却、自动补血
/// </summary>
public class PotionController : MonoBehaviour
{
    [Header("配置")]
    [SerializeField] private PotionConfig potionConfig;

    private PlayerController playerController;
    private HealthComponent health;

    private int remainingUses;
    private float cooldownTimer;
    private bool autoPotionEnabled = true;

    public int RemainingUses => remainingUses;
    public float CooldownTimer => cooldownTimer;
    public float CooldownPercent => potionConfig != null && potionConfig.cooldown > 0
        ? cooldownTimer / potionConfig.cooldown : 0f;
    public bool AutoPotionEnabled
    {
        get => autoPotionEnabled;
        set => autoPotionEnabled = value;
    }

    private void Awake()
    {
        playerController = GetComponent<PlayerController>();
        health = GetComponent<HealthComponent>();
    }

    private void Start()
    {
        ResetForNewLevel();
    }

    private void Update()
    {
        if (cooldownTimer > 0f)
        {
            cooldownTimer -= Time.deltaTime;
        }

        // 自动补血检测
        if (autoPotionEnabled && CanUsePotion())
        {
            float threshold = potionConfig != null ? potionConfig.autoUseHpPercent : 0.5f;
            if (health.HpPercent <= threshold)
            {
                UsePotion();
            }
        }
    }

    /// <summary>手动使用药剂</summary>
    public bool UsePotion()
    {
        if (!CanUsePotion()) return false;
        if (potionConfig == null) return false;

        float healAmount = health.MaxHp * potionConfig.healPercent;
        health.Heal(healAmount);

        remainingUses--;
        cooldownTimer = potionConfig.cooldown;

        EventBus.Publish(new OnPotionUsedEvent(remainingUses));
        EventBus.Publish(new OnPlayerHealedEvent(healAmount, health.CurrentHp));

        return true;
    }

    /// <summary>是否可以使用药剂</summary>
    public bool CanUsePotion()
    {
        if (health.IsDead) return false;
        if (remainingUses <= 0) return false;
        if (cooldownTimer > 0f) return false;
        if (health.HpPercent >= 1f) return false; // 满血不用
        return true;
    }

    /// <summary>新关卡开始时重置次数</summary>
    public void ResetForNewLevel()
    {
        remainingUses = potionConfig != null ? potionConfig.usesPerLevel : 3;
        cooldownTimer = 0f;
    }
}
