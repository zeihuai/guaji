using UnityEngine;

/// <summary>
/// 敌人控制器
/// 管理敌人的生命、移动、攻击行为
/// </summary>
[RequireComponent(typeof(HealthComponent))]
public class EnemyController : MonoBehaviour
{
    [Header("配置（运行时由Spawner设置）")]
    [SerializeField] private EnemyConfig enemyConfig;

    private HealthComponent health;
    private Animator animator;
    private Rigidbody2D rb;

    // 运行时数值（受关卡倍率影响）
    private float actualHp;
    private float actualDamage;
    private float moveSpeed;
    private float attackRange;
    private float attackInterval;
    private float attackCooldown;

    // 状态
    private bool isAttacking = false;
    private float attackTimer = 0f;
    private Transform playerTarget;
    private bool hasEnemyAI = false;
    private bool deathHandled = false;

    // 关卡信息
    private int levelIndex;

    // 动画Hash
    private static readonly int AnimIsRunning = Animator.StringToHash("IsRunning");
    private static readonly int AnimAttack = Animator.StringToHash("Attack");
    private static readonly int AnimHit = Animator.StringToHash("Hit");
    private static readonly int DeathStateHash = Animator.StringToHash("Base Layer.guawu01SW");

    public EnemyConfig Config => enemyConfig;
    public HealthComponent Health => health;

    private void Awake()
    {
        health = GetComponent<HealthComponent>();
        animator = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();
        hasEnemyAI = GetComponent<EnemyAI>() != null;
    }

    private void OnEnable()
    {
        if (health == null)
            health = GetComponent<HealthComponent>();

        if (health != null)
        {
            health.OnDeath -= HandleDeath;
            health.OnDeath += HandleDeath;
        }
    }

    /// <summary>初始化敌人（由Spawner调用）</summary>
    public void Initialize(EnemyConfig config, float hpMultiplier, float dmgMultiplier, int levelIndex)
    {
        this.enemyConfig = config;
        this.levelIndex = levelIndex;

        actualHp = config.baseHp * hpMultiplier;
        actualDamage = config.baseDamage * dmgMultiplier;
        moveSpeed = config.moveSpeed;
        attackRange = config.attackRange;
        attackInterval = config.attackInterval;
        attackCooldown = 0f;

        deathHandled = false;
        health.Initialize(actualHp);
        health.OnDeath -= HandleDeath;
        health.OnDeath += HandleDeath;

        // 注册到管理器
        EnemyManager.Instance.Register(gameObject);

        // 添加推挤组件（防止角色重叠）
        if (GetComponent<CharacterPushApart>() == null)
            gameObject.AddComponent<CharacterPushApart>();

        // 查找玩家
        if (PlayerController.Instance != null)
        {
            playerTarget = PlayerController.Instance.transform;
        }
    }

    private void Update()
    {
        if (deathHandled)
        {
            KeepDeathAnimation();
            return;
        }

        if (health.IsDead) return;
        if (hasEnemyAI) return; // EnemyAI 接管控制
        if (playerTarget == null) return;

        // 攻击冷却
        if (attackCooldown > 0f)
        {
            attackCooldown -= Time.deltaTime;
        }

        // 攻击计时
        if (isAttacking)
        {
            attackTimer -= Time.deltaTime;
            if (attackTimer <= 0f)
            {
                isAttacking = false;
            }
            return;
        }

        float distToPlayer = Vector2.Distance(transform.position, playerTarget.position);

        if (distToPlayer <= attackRange)
        {
            // 在攻击范围内：攻击
            StopMoving();
            FacePlayer();
            TryAttack();
        }
        else
        {
            // 不在攻击范围：靠近玩家
            MoveTowardsPlayer();
        }
    }

    /// <summary>向玩家移动</summary>
    private void MoveTowardsPlayer()
    {
        float direction = playerTarget.position.x > transform.position.x ? 1f : -1f;

        if (rb != null)
        {
            Vector2 newPos = rb.position + Vector2.right * (direction * moveSpeed * Time.deltaTime);
            rb.MovePosition(newPos);
        }
        else
        {
            transform.Translate(Vector3.right * (direction * moveSpeed * Time.deltaTime), Space.World);
        }

        // 朝向
        Vector3 scale = transform.localScale;
        scale.x = direction > 0 ? Mathf.Abs(scale.x) : -Mathf.Abs(scale.x);
        transform.localScale = scale;

        if (animator != null)
            animator.SetBool(AnimIsRunning, true);
    }

    /// <summary>停止移动</summary>
    private void StopMoving()
    {
        if (animator != null)
            animator.SetBool(AnimIsRunning, false);
    }

    /// <summary>面向玩家</summary>
    private void FacePlayer()
    {
        float direction = playerTarget.position.x > transform.position.x ? 1f : -1f;
        Vector3 scale = transform.localScale;
        scale.x = direction > 0 ? Mathf.Abs(scale.x) : -Mathf.Abs(scale.x);
        transform.localScale = scale;
    }

    /// <summary>尝试攻击</summary>
    private void TryAttack()
    {
        if (attackCooldown > 0f) return;

        isAttacking = true;
        attackTimer = 0.3f; // 攻击动画时间
        attackCooldown = attackInterval;

        if (animator != null)
            animator.SetTrigger(AnimAttack);

        // 造成伤害
        if (playerTarget != null)
        {
            var ctx = new DamageContext(gameObject, playerTarget.gameObject, actualDamage, DamageTag.EnemySkill, false);
            DamageSystem.Instance.ApplyDamage(ctx);
        }
    }

    /// <summary>处理死亡</summary>
    private void HandleDeath(HealthComponent h)
    {
        if (deathHandled) return;
        deathHandled = true;

        var enemyAI = GetComponent<EnemyAI>();
        if (enemyAI != null)
            enemyAI.enabled = false;

        var colliders = GetComponents<Collider2D>();
        for (int i = 0; i < colliders.Length; i++)
        {
            colliders[i].enabled = false;
        }

        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
            rb.simulated = false;
        }

        if (animator != null)
        {
            animator.SetBool(AnimIsRunning, false);
            animator.ResetTrigger(AnimAttack);
            animator.ResetTrigger(AnimHit);
            animator.Play(DeathStateHash, 0, 0f);
            animator.Update(0f);
        }

        // 从管理器注销
        EnemyManager.Instance.Unregister(gameObject);

        // 发布击杀事件
        EventBus.Publish(new OnEnemyKilledEvent(gameObject, enemyConfig, levelIndex));

        // 延迟销毁（等待死亡动画）
        Destroy(gameObject, 1f);
    }

    private void KeepDeathAnimation()
    {
        if (animator == null) return;
        if (animator.IsInTransition(0)) return;

        var state = animator.GetCurrentAnimatorStateInfo(0);
        if (state.fullPathHash != DeathStateHash)
        {
            animator.Play(DeathStateHash, 0, 0f);
        }
    }

    private void OnDisable()
    {
        if (health != null)
        {
            health.OnDeath -= HandleDeath;
        }
    }

    private void OnDestroy()
    {
        // 确保从管理器移除
        if (EnemyManager.Instance != null)
        {
            EnemyManager.Instance.Unregister(gameObject);
        }
    }
}
