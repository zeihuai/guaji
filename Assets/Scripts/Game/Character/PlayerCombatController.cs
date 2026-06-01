using UnityEngine;

/// <summary>
/// 玩家战斗控制器
/// 管理普通攻击和攻击核心释放
/// </summary>
public class PlayerCombatController : MonoBehaviour
{
    [Header("配置")]
    [SerializeField] private PlayerConfig playerConfig;
    [SerializeField] private ProgressionConfig progressionConfig;

    [Header("投射物生成点")]
    [SerializeField] private Transform firePoint;

    // 当前装备的攻击核心
    private AttackCoreRuntime equippedCore;

    // 词缀槽
    private AffixRuntime[] affixSlots;
    private int maxAffixSlots = 4;

    // 冷却
    private float attackCooldownTimer = 0f;
    private GameObject pendingBasicAttackTarget;
    private float pendingBasicAttackDamage;
    private float pendingBasicAttackRange;
    private bool hasPendingBasicAttackHit;
    private GameObject pendingCoreDirectTarget;
    private float pendingCoreDirectDamage;
    private float pendingCoreGrowthDamage;
    private AttackCoreRuntime pendingCoreDirectCore;
    private bool hasPendingCoreDirectHit;

    // 属性
    public AttackCoreRuntime EquippedCore => equippedCore;
    public AffixRuntime[] AffixSlots => affixSlots;
    public bool HasEquippedCore => equippedCore != null;

    private void Awake()
    {
        affixSlots = new AffixRuntime[maxAffixSlots];
    }

    private void Start()
    {
        if (playerConfig == null && PlayerController.Instance != null)
            playerConfig = PlayerController.Instance.Config;
    }

    private void Update()
    {
        if (attackCooldownTimer > 0f)
        {
            attackCooldownTimer -= Time.deltaTime;
        }

        // 手动攻击输入（J键）
        if (InputSystemController.Instance != null && InputSystemController.Instance.GetAttackPressed())
        {
            // 自动寻找最近敌人作为目标
            GameObject target = FindNearestEnemy();
            TryAttack(target);
        }
    }

    /// <summary>攻击动画事件 — 命中帧造成伤害（由Animation Event调用）</summary>
    public void OnAttackHit()
    {
        ResolvePendingBasicAttackHit();
        ResolvePendingCoreDirectHit();
    }

    /// <summary>攻击动画事件 — 攻击结束（由Animation Event调用）</summary>
    public void OnAttackEnd()
    {
        ClearPendingBasicAttackHit();
        ClearPendingCoreDirectHit();
    }

    /// <summary>尝试执行攻击（手动或自动调用）</summary>
    public bool TryAttack(GameObject target)
    {
        if (attackCooldownTimer > 0f) return false;
        if (PlayerController.Instance.Health.IsDead) return false;

        if (equippedCore != null)
        {
            ExecuteCoreAttack(target);
        }
        else
        {
            ExecuteBasicAttack(target);
        }

        return true;
    }

    /// <summary>执行普通攻击</summary>
    private void ExecuteBasicAttack(GameObject target)
    {
        float damage = playerConfig != null ? playerConfig.basicAttackDamage : 10f;
        float interval = playerConfig != null ? playerConfig.basicAttackInterval : 1f;

        attackCooldownTimer = interval;
        PlayerController.Instance.PlayAttackAnimation();

        pendingBasicAttackTarget = target;
        pendingBasicAttackDamage = damage;
        pendingBasicAttackRange = playerConfig != null ? playerConfig.basicAttackRange : 1.5f;
        hasPendingBasicAttackHit = target != null;
    }

    private void ResolvePendingBasicAttackHit()
    {
        if (!hasPendingBasicAttackHit) return;

        GameObject target = pendingBasicAttackTarget;
        float damage = pendingBasicAttackDamage;
        float range = pendingBasicAttackRange;

        ClearPendingBasicAttackHit();

        if (target == null) return;

        var player = PlayerController.Instance;
        if (player == null || player.Health.IsDead) return;

        var health = target.GetComponent<HealthComponent>();
        if (health == null || health.IsDead) return;

        float dist = Vector2.Distance(transform.position, target.transform.position);
        if (dist > range * 1.5f) return;

        bool targetOnRight = target.transform.position.x >= transform.position.x;
        if (targetOnRight != player.FacingRight) return;

        if (DamageSystem.Instance != null)
        {
            var ctx = new DamageContext(gameObject, target, damage, DamageTag.BasicAttack, false);
            DamageSystem.Instance.ApplyDamage(ctx);
        }
        else
        {
            health.TakeDamage(damage);
        }
    }

    private void ClearPendingBasicAttackHit()
    {
        pendingBasicAttackTarget = null;
        pendingBasicAttackDamage = 0f;
        pendingBasicAttackRange = 0f;
        hasPendingBasicAttackHit = false;
    }

    /// <summary>执行攻击核心攻击</summary>
    private void ExecuteCoreAttack(GameObject target)
    {
        if (equippedCore == null) return;

        float interval = GetFinalAttackInterval();
        attackCooldownTimer = interval;
        PlayerController.Instance.PlayAttackAnimation();

        // 计算伤害
        float growthDamage = equippedCore.GetGrowthDamage(progressionConfig);
        float damageUpMultiplier = GetDamageUpMultiplier();
        float finalDamage = growthDamage * damageUpMultiplier;

        // 生成投射物
        SpawnProjectile(target, finalDamage, growthDamage);
    }

    /// <summary>生成投射物</summary>
    private void SpawnProjectile(GameObject target, float damage, float growthDamage)
    {
        if (equippedCore.config.projectilePrefab == null)
        {
            pendingCoreDirectTarget = target;
            pendingCoreDirectDamage = damage;
            pendingCoreGrowthDamage = growthDamage;
            pendingCoreDirectCore = equippedCore;
            hasPendingCoreDirectHit = target != null;
            return;
        }

        // 计算方向
        Vector2 direction = Vector2.right;
        if (target != null)
        {
            direction = (target.transform.position - transform.position).normalized;
        }
        else
        {
            direction = PlayerController.Instance.FacingRight ? Vector2.right : Vector2.left;
        }

        // 生成投射物
        Vector3 spawnPos = firePoint != null ? firePoint.position : transform.position;
        GameObject projObj = Instantiate(equippedCore.config.projectilePrefab, spawnPos, Quaternion.identity);
        var proj = projObj.GetComponent<Projectile>();

        if (proj != null)
        {
            int pierceCount = GetPierceCount();
            float pierceDmgRatio = GetPierceDamageRatio(growthDamage);

            proj.Initialize(
                gameObject,
                direction,
                equippedCore.config.projectileSpeed,
                damage,
                equippedCore.config.range,
                DamageTag.Direct,
                equippedCore,
                pierceCount,
                pierceDmgRatio
            );

            proj.OnHitTarget += (hitTarget, projectile) =>
            {
                HandleOnHitEffects(hitTarget, growthDamage);
            };
        }
    }

    private void ResolvePendingCoreDirectHit()
    {
        if (!hasPendingCoreDirectHit) return;

        GameObject target = pendingCoreDirectTarget;
        float damage = pendingCoreDirectDamage;
        float growthDamage = pendingCoreGrowthDamage;
        AttackCoreRuntime sourceCore = pendingCoreDirectCore;

        ClearPendingCoreDirectHit();

        if (target == null) return;

        var player = PlayerController.Instance;
        if (player == null || player.Health.IsDead) return;

        var health = target.GetComponent<HealthComponent>();
        if (health == null || health.IsDead) return;

        float range = sourceCore != null ? sourceCore.config.range : GetAttackRange();
        float dist = Vector2.Distance(transform.position, target.transform.position);
        if (dist > range * 1.5f) return;

        bool targetOnRight = target.transform.position.x >= transform.position.x;
        if (targetOnRight != player.FacingRight) return;

        var ctx = new DamageContext(gameObject, target, damage, DamageTag.Direct, true);
        ctx.sourceCore = sourceCore;
        DamageSystem.Instance.ApplyDamage(ctx);
        HandleOnHitEffects(target, growthDamage);
    }

    private void ClearPendingCoreDirectHit()
    {
        pendingCoreDirectTarget = null;
        pendingCoreDirectDamage = 0f;
        pendingCoreGrowthDamage = 0f;
        pendingCoreDirectCore = null;
        hasPendingCoreDirectHit = false;
    }

    /// <summary>处理命中后的词缀效果（燃烧、中毒、爆炸、弹射）</summary>
    private void HandleOnHitEffects(GameObject target, float growthDamage)
    {
        // TODO: 在词缀系统完善后实现
        // 按顺序：燃烧/中毒 -> 爆炸 -> 弹射
    }

    #region 词缀计算

    /// <summary>获取最终攻击间隔（含冷却缩短）</summary>
    private float GetFinalAttackInterval()
    {
        float baseInterval = equippedCore.GetBaseAttackInterval();
        float cdReduction = GetCooldownReduction();
        float finalInterval = baseInterval * (1f - cdReduction);
        return Mathf.Max(0.4f, finalInterval); // 最低0.4秒
    }

    /// <summary>获取伤害提高倍率</summary>
    private float GetDamageUpMultiplier()
    {
        for (int i = 0; i < affixSlots.Length; i++)
        {
            var affix = affixSlots[i];
            if (affix == null) continue;
            if (affix.config.affixType != AffixType.DamageUp) continue;
            if (!affix.IsActiveFor(equippedCore.config)) continue;

            return 1f + affix.GetScaledPrimaryValue(progressionConfig);
        }
        return 1f;
    }

    /// <summary>获取冷却缩短百分比</summary>
    private float GetCooldownReduction()
    {
        for (int i = 0; i < affixSlots.Length; i++)
        {
            var affix = affixSlots[i];
            if (affix == null) continue;
            if (affix.config.affixType != AffixType.CooldownReduction) continue;
            if (!affix.IsActiveFor(equippedCore.config)) continue;

            return affix.GetScaledPrimaryValue(progressionConfig);
        }
        return 0f;
    }

    /// <summary>获取穿透次数</summary>
    private int GetPierceCount()
    {
        for (int i = 0; i < affixSlots.Length; i++)
        {
            var affix = affixSlots[i];
            if (affix == null) continue;
            if (affix.config.affixType != AffixType.Pierce) continue;
            if (!affix.IsActiveFor(equippedCore.config)) continue;

            return affix.GetCurrentLevelValue().count;
        }
        return 0;
    }

    /// <summary>获取穿透伤害系数</summary>
    private float GetPierceDamageRatio(float growthDamage)
    {
        for (int i = 0; i < affixSlots.Length; i++)
        {
            var affix = affixSlots[i];
            if (affix == null) continue;
            if (affix.config.affixType != AffixType.Pierce) continue;
            if (!affix.IsActiveFor(equippedCore.config)) continue;

            return affix.GetScaledPrimaryValue(progressionConfig);
        }
        return 0.6f;
    }

    #endregion

    #region 装备与词缀管理

    /// <summary>装备攻击核心</summary>
    public void EquipCore(AttackCoreRuntime core)
    {
        var oldCore = equippedCore;
        equippedCore = core;
        attackCooldownTimer = 0f;

        EventBus.Publish(new OnAttackCoreEquippedEvent(core));
    }

    /// <summary>卸下当前核心（返回旧核心）</summary>
    public AttackCoreRuntime UnequipCore()
    {
        var old = equippedCore;
        equippedCore = null;
        return old;
    }

    /// <summary>打入词缀到空槽</summary>
    public bool InsertAffix(AffixRuntime affix)
    {
        // 检查是否已有同名词缀
        for (int i = 0; i < affixSlots.Length; i++)
        {
            if (affixSlots[i] != null && affixSlots[i].config.affixType == affix.config.affixType)
                return false;
        }

        // 找空槽
        for (int i = 0; i < affixSlots.Length; i++)
        {
            if (affixSlots[i] == null)
            {
                affixSlots[i] = affix;
                EventBus.Publish(new OnAffixInsertedEvent(affix, i));
                return true;
            }
        }
        return false; // 没有空槽
    }

    /// <summary>替换指定槽位的词缀</summary>
    public bool ReplaceAffix(int slotIndex, AffixRuntime newAffix)
    {
        if (slotIndex < 0 || slotIndex >= affixSlots.Length) return false;
        if (affixSlots[slotIndex] == null) return false;

        // 检查替换后是否会有同名词缀
        for (int i = 0; i < affixSlots.Length; i++)
        {
            if (i == slotIndex) continue;
            if (affixSlots[i] != null && affixSlots[i].config.affixType == newAffix.config.affixType)
                return false;
        }

        var oldAffix = affixSlots[slotIndex];
        affixSlots[slotIndex] = newAffix;
        EventBus.Publish(new OnAffixReplacedEvent(oldAffix, newAffix, slotIndex));
        return true;
    }

    /// <summary>获取当前攻击射程</summary>
    public float GetAttackRange()
    {
        if (equippedCore != null)
            return equippedCore.config.range;
        return playerConfig != null ? playerConfig.basicAttackRange : 1.5f;
    }

    #endregion

    #region 辅助方法

    /// <summary>查找攻击范围内最近的敌人</summary>
    private GameObject FindNearestEnemy()
    {
        float range = GetAttackRange();
        GameObject nearest = null;
        float nearestDist = float.MaxValue;

        // 优先从EnemyManager获取
        if (EnemyManager.Instance != null)
        {
            var enemies = EnemyManager.Instance.AliveEnemies;
            for (int i = 0; i < enemies.Count; i++)
            {
                if (enemies[i] == null) continue;
                float dist = Vector2.Distance(transform.position, enemies[i].transform.position);
                if (dist < nearestDist)
                {
                    nearestDist = dist;
                    nearest = enemies[i];
                }
            }
        }

        // 如果EnemyManager没有，用Tag查找
        if (nearest == null)
        {
            var enemies = GameObject.FindGameObjectsWithTag("Enemy");
            for (int i = 0; i < enemies.Length; i++)
            {
                if (enemies[i] == null) continue;
                var hp = enemies[i].GetComponent<HealthComponent>();
                if (hp != null && hp.IsDead) continue;
                float dist = Vector2.Distance(transform.position, enemies[i].transform.position);
                if (dist < nearestDist)
                {
                    nearestDist = dist;
                    nearest = enemies[i];
                }
            }
        }

        // 只返回在攻击范围内的目标
        if (nearest != null && nearestDist <= range * 1.5f)
            return nearest;

        return null;
    }

    #endregion
}
