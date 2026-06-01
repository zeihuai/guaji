using UnityEngine;

/// <summary>
/// 伤害上下文，所有伤害通过此结构传递
/// </summary>
public struct DamageContext
{
    public GameObject source;
    public GameObject target;
    public float amount;
    public DamageTag damageTag;
    public bool canTriggerOnHitAffixes;
    public AttackCoreRuntime sourceCore;

    public DamageContext(GameObject source, GameObject target, float amount, DamageTag tag, bool canTrigger = true)
    {
        this.source = source;
        this.target = target;
        this.amount = amount;
        this.damageTag = tag;
        this.canTriggerOnHitAffixes = canTrigger;
        this.sourceCore = null;
    }
}

/// <summary>
/// 伤害系统 - 统一处理伤害结算
/// </summary>
public class DamageSystem : Singleton<DamageSystem>
{
    /// <summary>
    /// 对目标造成伤害
    /// </summary>
    public void ApplyDamage(DamageContext ctx)
    {
        if (ctx.target == null) return;

        var health = ctx.target.GetComponent<HealthComponent>();
        if (health == null || health.IsDead) return;

        health.TakeDamage(ctx.amount);

        // 如果目标是玩家，发布玩家受伤事件
        if (ctx.target.CompareTag("Player"))
        {
            EventBus.Publish(new OnPlayerDamagedEvent(ctx.amount, health.CurrentHp, health.MaxHp));

            if (health.IsDead)
            {
                EventBus.Publish(new OnPlayerDiedEvent());
            }
        }
    }
}
