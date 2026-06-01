using UnityEngine;

/// <summary>
/// 自动战斗控制器
/// 每帧检测近战范围内的敌人，自动面向并攻击
/// 不自动移动，玩家需要手动走到怪物身边
/// </summary>
public class AutoCombatController : MonoBehaviour
{
    [Header("近战范围")]
    [Tooltip("近战自动攻击距离")]
    [SerializeField] private float meleeRange = 3f;

    private PlayerController playerController;
    private PlayerCombatController combatController;
    private bool autoAttackEnabled = true;

    public bool AutoAttackEnabled
    {
        get => autoAttackEnabled;
        set => autoAttackEnabled = value;
    }

    private void Awake()
    {
        playerController = GetComponent<PlayerController>();
        combatController = GetComponent<PlayerCombatController>();
    }

    private void Update()
    {
        if (!autoAttackEnabled) return;
        if (playerController.Health.IsDead) return;

        // 查找近战范围内最近的存活敌人
        GameObject target = FindEnemyInMeleeRange();
        if (target == null) return;

        // 只攻击面前的敌人（不自动转向）
        bool enemyOnRight = target.transform.position.x > transform.position.x;
        if (enemyOnRight == playerController.FacingRight)
        {
            combatController.TryAttack(target);
        }
    }

    /// <summary>查找近战范围内最近的敌人</summary>
    private GameObject FindEnemyInMeleeRange()
    {
        GameObject nearest = null;
        float nearestDist = float.MaxValue;

        var enemies = GameObject.FindGameObjectsWithTag("Enemy");
        for (int i = 0; i < enemies.Length; i++)
        {
            if (enemies[i] == null) continue;
            var hp = enemies[i].GetComponent<HealthComponent>();
            if (hp != null && hp.IsDead) continue;

            float dist = Vector2.Distance(transform.position, enemies[i].transform.position);
            if (dist <= meleeRange && dist < nearestDist)
            {
                nearestDist = dist;
                nearest = enemies[i];
            }
        }

        return nearest;
    }
}
