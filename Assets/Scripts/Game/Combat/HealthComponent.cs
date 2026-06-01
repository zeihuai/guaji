using UnityEngine;
using System;

/// <summary>
/// 通用生命组件，用于玩家、怪物、Boss
/// </summary>
public class HealthComponent : MonoBehaviour
{
    [SerializeField] private float maxHp = 100f;
    private float currentHp;
    private bool isDead = false;
    private bool isInvincible = false;
    private float invincibleTimer = 0f;

    public float MaxHp => maxHp;
    public float CurrentHp => currentHp;
    public bool IsDead => isDead;
    public bool IsInvincible => isInvincible;
    public float HpPercent => maxHp > 0 ? currentHp / maxHp : 0f;

    /// <summary>死亡回调</summary>
    public event Action<HealthComponent> OnDeath;
    /// <summary>受伤回调</summary>
    public event Action<float, float> OnDamaged; // (damage, currentHp)
    /// <summary>治疗回调</summary>
    public event Action<float, float> OnHealed;  // (amount, currentHp)

    private void Awake()
    {
        // 始终用序列化的maxHp初始化currentHp
        currentHp = maxHp;
    }

    public void Initialize(float maxHp)
    {
        this.maxHp = maxHp;
        this.currentHp = maxHp;
        this.isDead = false;
        this.isInvincible = false;
    }

    private void Update()
    {
        if (isInvincible)
        {
            invincibleTimer -= Time.deltaTime;
            if (invincibleTimer <= 0f)
            {
                isInvincible = false;
            }
        }
    }

    /// <summary>受伤</summary>
    public void TakeDamage(float damage)
    {
        if (isDead || isInvincible) return;
        if (damage <= 0f) return;

        currentHp -= damage;
        currentHp = Mathf.Max(0f, currentHp);

        OnDamaged?.Invoke(damage, currentHp);

        if (currentHp <= 0f)
        {
            isDead = true;
            OnDeath?.Invoke(this);
        }
    }

    /// <summary>治疗</summary>
    public void Heal(float amount)
    {
        if (isDead) return;
        if (amount <= 0f) return;

        currentHp += amount;
        currentHp = Mathf.Min(currentHp, maxHp);

        OnHealed?.Invoke(amount, currentHp);
    }

    /// <summary>设置无敌时间</summary>
    public void SetInvincible(float duration)
    {
        isInvincible = true;
        invincibleTimer = duration;
    }

    /// <summary>重置生命</summary>
    public void ResetHp()
    {
        currentHp = maxHp;
        isDead = false;
        isInvincible = false;
    }
}
