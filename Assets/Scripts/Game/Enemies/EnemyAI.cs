using UnityEngine;

/// <summary>
/// 怪物AI控制器
/// 检测玩家进入攻击范围后追击并攻击
/// </summary>
public class EnemyAI : MonoBehaviour
{
    [Header("移动设置")]
    [SerializeField] private float moveSpeed = 3f;
    [Tooltip("怪物Sprite默认面朝右则勾选")]
    [SerializeField] private bool spriteFacingRight = false;

    [Header("攻击设置")]
    [SerializeField] private float attackRange = 1.5f;
    [SerializeField] private float attackInterval = 2f;
    [SerializeField] private float attackDamage = 8f;

    // 组件
    private Rigidbody2D rb;
    private Animator animator;
    private HealthComponent health;

    // 状态
    private Transform target;
    private bool playerInRange = false;
    private bool isAttacking = false;
    private float attackCooldown = 0f;
    private bool isBlocked = false;
    private float attackStuckTimer = 0f;
    private float hitCooldown = 0f; // 受击动画冷却，防止连续触发 // 被碰撞阻挡
    private float hitLockTimer = 0f;

    // 动画Hash
    private static readonly int AnimIsRunning = Animator.StringToHash("IsRunning");
    private static readonly int AnimAttack = Animator.StringToHash("Attack");
    private static readonly int AnimHit = Animator.StringToHash("Hit");
    private const string RunStateName = "guawu01PB";
    private const string HitStateName = "shouji";
    private const string AttackStateName = "guawu01GJ";

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        health = GetComponent<HealthComponent>();
    }

    private void Start()
    {
        if (health != null)
        {
            health.OnDamaged += HandleDamaged;
        }
    }

    private void Update()
    {
        if (health != null && health.IsDead) return;

        if (attackCooldown > 0f)
            attackCooldown -= Time.deltaTime;

        if (hitCooldown > 0f)
            hitCooldown -= Time.deltaTime;

        if (hitLockTimer > 0f)
        {
            hitLockTimer -= Time.deltaTime;
            return;
        }

        // 安全机制：如果isAttacking卡住超过2秒，强制重置
        if (isAttacking)
        {
            attackStuckTimer += Time.deltaTime;
            if (attackStuckTimer > 2f)
            {
                isAttacking = false;
                attackStuckTimer = 0f;
            }
            return; // 攻击中不做其他事
        }

        if (!playerInRange || target == null)
        {
            StopMoving();
            return;
        }

        // 目标已死亡，停止攻击回到待机
        var targetHealth = target.GetComponent<HealthComponent>();
        if (targetHealth != null && targetHealth.IsDead)
        {
            StopMoving();
            target = null;
            playerInRange = false;
            return;
        }

        float distToTarget = Mathf.Abs(target.position.x - transform.position.x);

        // 在攻击距离内 或 被碰撞挡住（说明已经贴脸了）→ 攻击
        if (distToTarget <= attackRange || isBlocked)
        {
            StopMoving();
            FaceTarget();
            TryAttack();
        }
        else
        {
            // 追击
            FaceTarget();
            MoveTowardsTarget();
        }
    }

    private void MoveTowardsTarget()
    {
        if (isAttacking) return;
        if (isBlocked) return;

        float direction = target.position.x > transform.position.x ? 1f : -1f;

        if (rb != null)
        {
            Vector2 newPos = rb.position + Vector2.right * (direction * moveSpeed * Time.deltaTime);
            rb.MovePosition(newPos);
        }

        PlayRunAnimation();
    }

    private void StopMoving()
    {
        if (animator != null)
            animator.SetBool(AnimIsRunning, false);
    }

    /// <summary>面向目标（根据Sprite默认朝向调整）</summary>
    private void FaceTarget()
    {
        if (target == null) return;

        bool targetOnRight = target.position.x > transform.position.x;
        Vector3 scale = transform.localScale;

        if (spriteFacingRight)
        {
            // Sprite默认朝右：目标在右边不翻转，目标在左边翻转
            scale.x = targetOnRight ? Mathf.Abs(scale.x) : -Mathf.Abs(scale.x);
        }
        else
        {
            // Sprite默认朝左：目标在左边不翻转，目标在右边翻转
            scale.x = targetOnRight ? -Mathf.Abs(scale.x) : Mathf.Abs(scale.x);
        }

        transform.localScale = scale;
    }

    private void TryAttack()
    {
        if (attackCooldown > 0f) return;
        if (isAttacking) return;

        isAttacking = true;
        attackStuckTimer = 0f;
        attackCooldown = attackInterval;

        if (animator != null)
            animator.SetTrigger(AnimAttack);
    }

    /// <summary>受伤处理 — 播放受击动画</summary>
    private void HandleDamaged(float damage, float currentHp)
    {
        if (currentHp <= 0f) return;

        // 受击动画冷却，防止连续触发导致卡在受击状态
        if (hitCooldown > 0f) return;
        hitCooldown = 0.5f;
        hitLockTimer = 0.22f;

        if (animator != null)
        {
            animator.SetBool(AnimIsRunning, false);
            animator.SetTrigger(AnimHit);
        }

        // 被打断攻击
        isAttacking = false;
        attackStuckTimer = 0f;

        // 确保目标不丢失（被推挤可能导致OnTriggerExit）
        if (target == null && PlayerController.Instance != null)
        {
            target = PlayerController.Instance.transform;
            playerInRange = true;
        }
    }

    /// <summary>攻击动画事件 — 造成伤害</summary>
    public void OnAttackHit()
    {
        if (target == null) return;

        float dist = Mathf.Abs(target.position.x - transform.position.x);
        if (dist <= attackRange * 1.5f)
        {
            var targetHealth = target.GetComponent<HealthComponent>();
            if (targetHealth != null && !targetHealth.IsDead)
            {
                if (DamageSystem.Instance != null)
                {
                    var ctx = new DamageContext(gameObject, target.gameObject, attackDamage, DamageTag.EnemySkill, false);
                    DamageSystem.Instance.ApplyDamage(ctx);
                }
                else
                {
                    // DamageSystem不存在时直接扣血
                    targetHealth.TakeDamage(attackDamage);
                }
            }
        }
    }

    /// <summary>攻击动画事件 — 攻击结束</summary>
    public void OnAttackEnd()
    {
        isAttacking = false;
    }

    private void PlayRunAnimation()
    {
        if (animator == null) return;

        animator.ResetTrigger(AnimHit);
        animator.SetBool(AnimIsRunning, true);

        if (animator.IsInTransition(0)) return;

        var state = animator.GetCurrentAnimatorStateInfo(0);
        if (state.IsName(HitStateName) || state.IsName(AttackStateName))
        {
            animator.CrossFade(RunStateName, 0.05f, 0);
        }
    }

    #region 检测范围（CircleCollider2D Trigger）

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            target = other.transform;
            playerInRange = true;
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            // 只有玩家真的远离了才清除目标
            if (target != null)
            {
                float dist = Vector2.Distance(transform.position, target.position);
                if (dist > 6f) // 超出检测范围才真正丢失
                {
                    playerInRange = false;
                }
            }
            else
            {
                playerInRange = false;
            }
        }
    }

    #endregion

    #region 身体碰撞（被挡住时也能攻击）

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            isBlocked = true;
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            isBlocked = false;
        }
    }

    #endregion
}
