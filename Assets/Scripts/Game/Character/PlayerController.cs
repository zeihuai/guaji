using UnityEngine;

/// <summary>
/// 玩家主控制器
/// 负责移动、朝向、受击、死亡状态
/// 不直接处理攻击逻辑（由 PlayerCombatController 处理）
/// </summary>
[RequireComponent(typeof(HealthComponent))]
public class PlayerController : Singleton<PlayerController>
{
    [Header("配置")]
    [SerializeField] private PlayerConfig playerConfig;

    [Header("朝向")]
    [Tooltip("待机/跑步Sprite默认面朝右则勾选；默认面朝左则取消勾选")]
    [SerializeField] private bool spriteFacingRight = true;

    [Header("组件引用")]
    private HealthComponent health;
    private Animator animator;
    private Rigidbody2D rb;

    // 状态
    private bool facingRight = true;
    private bool canMove = true;
    private bool isMovingManually = false;
    private bool blockedRight = false;
    private bool blockedLeft = false;

    // 动画Hash
    private static readonly int AnimIsRunning = Animator.StringToHash("IsRunning");
    private static readonly int AnimAttack = Animator.StringToHash("Attack");
    private static readonly int AnimHit = Animator.StringToHash("Hit");
    private static readonly int AnimDie = Animator.StringToHash("Die");
    private const string RunStateName = "paobu";
    private const string AttackStateName = "putonggongji 0";
    private const string HitStateName = "shouji";
    private const float MoveInputDeadZone = 0.15f;

    // 属性
    public PlayerConfig Config => playerConfig;
    public HealthComponent Health => health;
    public bool FacingRight => facingRight;
    public bool CanMove { get => canMove; set => canMove = value; }
    public bool IsMovingManually => isMovingManually;

    protected override void Awake()
    {
        base.Awake();
        health = GetComponent<HealthComponent>();
        animator = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();

        ResetMovementAnimation();
        ApplyFacingVisual();
    }

    private void Start()
    {
        if (playerConfig != null)
            health.Initialize(playerConfig.maxHp);
        else
            health.Initialize(100f);

        health.OnDamaged += HandleDamaged;
        health.OnDeath += HandleDeath;

        ResetMovementAnimation();
    }

    private void Update()
    {
        if (health.IsDead) return;
        HandleMovementInput();
    }

    private void LateUpdate()
    {
        ApplyFacingVisual();
    }

    /// <summary>处理移动输入</summary>
    private void HandleMovementInput()
    {
        if (!canMove)
        {
            isMovingManually = false;
            return;
        }

        Vector2 input = InputSystemController.Instance.GetMovementInput();
        float moveInput = input.x;

        if (Mathf.Abs(moveInput) > MoveInputDeadZone)
        {
            // 朝向始终跟随输入方向（即使被阻挡也能转身）
            if (moveInput > 0f && !facingRight)
                SetFacing(true);
            else if (moveInput < 0f && facingRight)
                SetFacing(false);

            // 碰撞阻挡检测（只阻止移动，不阻止转向）
            if (moveInput > 0 && blockedRight) moveInput = 0;
            if (moveInput < 0 && blockedLeft) moveInput = 0;

            if (Mathf.Abs(moveInput) > MoveInputDeadZone)
            {
                isMovingManually = true;
                float speed = playerConfig != null ? playerConfig.moveSpeed : 5f;
                Vector2 newPos = rb.position + Vector2.right * (moveInput * speed * Time.deltaTime);
                rb.MovePosition(newPos);

                PlayRunAnimation();
            }
            else
            {
                isMovingManually = false;
                if (animator != null)
                    animator.SetBool(AnimIsRunning, false);
            }
        }
        else
        {
            isMovingManually = false;
            if (animator != null)
                animator.SetBool(AnimIsRunning, false);
        }
    }

    /// <summary>程序控制移动（自动战斗用）</summary>
    public void MoveTowards(Vector3 targetPosition)
    {
        if (!canMove || health.IsDead) return;

        float speed = playerConfig != null ? playerConfig.moveSpeed : 5f;
        float direction = targetPosition.x > transform.position.x ? 1f : -1f;

        // 碰撞阻挡检查必须在动画设置之前
        if (direction > 0 && blockedRight) { StopMoving(); return; }
        if (direction < 0 && blockedLeft) { StopMoving(); return; }

        // 播放走路动画和朝向
        PlayRunAnimation();
        SetFacing(direction > 0f);

        // 移动
        if (rb != null)
        {
            Vector2 newPos = rb.position + Vector2.right * (direction * speed * Time.deltaTime);
            rb.MovePosition(newPos);
        }
        else
        {
            transform.Translate(Vector3.right * (direction * speed * Time.deltaTime), Space.World);
        }
    }

    /// <summary>停止移动动画</summary>
    public void StopMoving()
    {
        ResetMovementAnimation();
    }

    /// <summary>播放攻击动画</summary>
    public void PlayAttackAnimation()
    {
        if (animator != null)
            animator.SetTrigger(AnimAttack);
    }

    /// <summary>设置朝向</summary>
    public void SetFacing(bool right)
    {
        facingRight = right;
        ApplyFacingVisual();
    }

    /// <summary>根据Sprite默认朝向应用当前朝向</summary>
    private void ApplyFacingVisual()
    {
        Vector3 scale = transform.localScale;
        float absX = Mathf.Abs(scale.x);
        bool shouldFlip = facingRight != spriteFacingRight;
        scale.x = shouldFlip ? -absX : absX;
        transform.localScale = scale;
    }

    /// <summary>重置移动状态，确保无输入时处于待机动画</summary>
    private void ResetMovementAnimation()
    {
        isMovingManually = false;
        if (animator != null)
            animator.SetBool(AnimIsRunning, false);
    }

    /// <summary>进入跑步状态，允许移动打断攻击/受击后的定格</summary>
    private void PlayRunAnimation()
    {
        if (animator == null) return;

        animator.ResetTrigger(AnimAttack);
        animator.SetBool(AnimIsRunning, true);

        if (animator.IsInTransition(0)) return;

        var state = animator.GetCurrentAnimatorStateInfo(0);
        if (state.IsName(AttackStateName) || state.IsName(HitStateName))
        {
            animator.CrossFade(RunStateName, 0.05f, 0);
        }
    }

    private void HandleDamaged(float damage, float currentHp)
    {
        if (playerConfig != null)
            health.SetInvincible(playerConfig.hitInvincibleTime);

        if (animator != null)
            animator.SetTrigger(AnimHit);
    }

    private void HandleDeath(HealthComponent h)
    {
        canMove = false;
        if (animator != null)
            animator.SetTrigger(AnimDie);

        EventBus.Publish(new OnPlayerDiedEvent());
    }

    private void OnDestroy()
    {
        if (health != null)
        {
            health.OnDamaged -= HandleDamaged;
            health.OnDeath -= HandleDeath;
        }
    }

    #region 碰撞阻挡

    private void FixedUpdate()
    {
        // 每帧重置碰撞阻挡状态，由 OnCollisionStay2D 重新设置
        blockedRight = false;
        blockedLeft = false;
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        float otherX = collision.transform.position.x;
        if (otherX > transform.position.x)
            blockedRight = true;
        else
            blockedLeft = true;
    }

    #endregion
}
