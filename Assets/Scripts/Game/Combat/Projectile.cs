using UnityEngine;

/// <summary>
/// 投射物基础组件
/// 负责飞行、命中检测、生命周期
/// </summary>
public class Projectile : MonoBehaviour
{
    private float speed;
    private float damage;
    private float maxDistance;
    private float traveledDistance;
    private Vector2 direction;
    private DamageTag damageTag;
    private GameObject owner;
    private AttackCoreRuntime sourceCore;
    private bool hasHit = false;

    // 穿透相关
    private int pierceRemaining = 0;
    private float pierceDamageRatio = 1f;

    /// <summary>命中回调，用于触发词缀效果</summary>
    public System.Action<GameObject, Projectile> OnHitTarget;

    public AttackCoreRuntime SourceCore => sourceCore;
    public float Damage => damage;
    public DamageTag Tag => damageTag;
    public GameObject Owner => owner;

    /// <summary>初始化投射物</summary>
    public void Initialize(
        GameObject owner,
        Vector2 direction,
        float speed,
        float damage,
        float maxDistance,
        DamageTag tag,
        AttackCoreRuntime core = null,
        int pierceCount = 0,
        float pierceDmgRatio = 1f)
    {
        this.owner = owner;
        this.direction = direction.normalized;
        this.speed = speed;
        this.damage = damage;
        this.maxDistance = maxDistance;
        this.damageTag = tag;
        this.sourceCore = core;
        this.pierceRemaining = pierceCount;
        this.pierceDamageRatio = pierceDmgRatio;
        this.traveledDistance = 0f;
        this.hasHit = false;
    }

    private void Update()
    {
        if (hasHit && pierceRemaining <= 0) return;

        Vector3 move = (Vector3)(direction * speed * Time.deltaTime);
        transform.position += move;
        traveledDistance += move.magnitude;

        if (traveledDistance >= maxDistance)
        {
            Destroy(gameObject);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        // 不命中自己
        if (other.gameObject == owner) return;

        // 判断是否是有效目标
        var health = other.GetComponent<HealthComponent>();
        if (health == null || health.IsDead) return;

        // 判断阵营（玩家投射物只打敌人，敌人投射物只打玩家）
        if (owner != null && owner.CompareTag("Player") && other.CompareTag("Player")) return;
        if (owner != null && owner.CompareTag("Enemy") && other.CompareTag("Enemy")) return;

        // 计算伤害
        float actualDamage = hasHit ? damage * pierceDamageRatio : damage;

        var ctx = new DamageContext(owner, other.gameObject, actualDamage, damageTag, true);
        ctx.sourceCore = sourceCore;
        DamageSystem.Instance.ApplyDamage(ctx);

        // 触发命中回调（用于词缀效果）
        OnHitTarget?.Invoke(other.gameObject, this);

        // 穿透判断
        if (pierceRemaining > 0)
        {
            pierceRemaining--;
            hasHit = true;
        }
        else
        {
            Destroy(gameObject);
        }
    }
}
