using UnityEngine;
using MFramework.Event;

/// <summary>
/// 掉落系统
/// 监听敌人死亡，根据掉落表生成掉落物
/// </summary>
public class DropSystem : Singleton<DropSystem>, IEventReceiver<OnEnemyKilledEvent>
{
    [Header("掉落物Prefab")]
    [SerializeField] private GameObject dropItemPrefab;

    [Header("攻击核心配置池")]
    [SerializeField] private AttackCoreConfig[] attackCorePool;

    [Header("词缀配置池")]
    [SerializeField] private AffixConfig[] affixPool;

    [Header("保底设置")]
    private bool firstKillCoreDropped = false;
    private float noKillTimer = 0f;
    private bool safetyDropSpawned = false;

    private int currentLevelIndex = 0;

    private void OnEnable()
    {
        EventBus.Subscribe<OnEnemyKilledEvent>(this);
    }

    private void OnDisable()
    {
        EventBus.Unsubscribe<OnEnemyKilledEvent>(this);
    }

    private void Update()
    {
        // 第1关20秒无击杀保底
        if (currentLevelIndex == 0 && !firstKillCoreDropped && !safetyDropSpawned)
        {
            noKillTimer += Time.deltaTime;
            if (noKillTimer >= 20f)
            {
                SpawnSafetyCoreDrop();
            }
        }
    }

    /// <summary>重置关卡掉落状态</summary>
    public void ResetForLevel(int levelIndex)
    {
        currentLevelIndex = levelIndex;
        if (levelIndex == 0)
        {
            firstKillCoreDropped = false;
            noKillTimer = 0f;
            safetyDropSpawned = false;
        }
    }

    public void OnEvent(OnEnemyKilledEvent evt)
    {
        if (evt.config == null) return;

        Vector3 dropPos = evt.enemy != null ? evt.enemy.transform.position : Vector3.zero;

        // 第1关首杀保底
        if (currentLevelIndex == 0 && !firstKillCoreDropped)
        {
            firstKillCoreDropped = true;
            bool naturalCoreDrop = TryHighValueDrop(evt.config, dropPos);
            if (!naturalCoreDrop)
            {
                // 保底掉落一个攻击核心
                SpawnAttackCoreDrop(dropPos, Rarity.White, 1);
            }
            TryResourceDrop(evt.config, dropPos);
            return;
        }

        // 正常掉落逻辑
        TryHighValueDrop(evt.config, dropPos);
        TryResourceDrop(evt.config, dropPos);
    }

    /// <summary>尝试高价值掉落（三选一）</summary>
    private bool TryHighValueDrop(EnemyConfig config, Vector3 pos)
    {
        DropTableConfig dropTable = config.dropTable;
        if (dropTable == null) return false;

        float roll = Random.value;
        float affixThreshold = dropTable.affixDropChance;
        float coreThreshold = affixThreshold + dropTable.coreDropChance;

        if (roll < affixThreshold)
        {
            // 掉落词缀
            SpawnAffixDrop(pos, GetCurrentRarity(), 1);
            return false;
        }
        else if (roll < coreThreshold)
        {
            // 掉落攻击核心
            SpawnAttackCoreDrop(pos, GetCurrentRarity(), 1);
            return true;
        }

        return false;
    }

    /// <summary>尝试资源掉落（独立判定）</summary>
    private void TryResourceDrop(EnemyConfig config, Vector3 pos)
    {
        DropTableConfig dropTable = config.dropTable;
        if (dropTable == null) return;

        float resourceMul = 1f;
        if (LevelManager.Instance != null && LevelManager.Instance.CurrentLevelIndex < 3)
        {
            // 简单资源倍率：1.0, 1.2, 1.4
            resourceMul = 1f + LevelManager.Instance.CurrentLevelIndex * 0.2f;
        }

        // 金币
        if (Random.value < dropTable.goldChance)
        {
            int amount = Mathf.RoundToInt(Random.Range(dropTable.goldMin, dropTable.goldMax + 1) * resourceMul);
            SpawnResourceDrop(pos, ItemType.Gold, amount);
        }

        // 魔尘
        if (Random.value < dropTable.dustChance)
        {
            int amount = Mathf.RoundToInt(Random.Range(dropTable.dustMin, dropTable.dustMax + 1) * resourceMul);
            SpawnResourceDrop(pos, ItemType.Dust, amount);
        }
    }

    /// <summary>生成攻击核心掉落物</summary>
    private void SpawnAttackCoreDrop(Vector3 pos, Rarity rarity, int level)
    {
        if (attackCorePool == null || attackCorePool.Length == 0) return;

        var config = attackCorePool[Random.Range(0, attackCorePool.Length)];
        var runtime = new AttackCoreRuntime(config, rarity, level);

        SpawnDropObject(pos, ItemType.AttackCore, runtime);
    }

    /// <summary>生成词缀掉落物</summary>
    private void SpawnAffixDrop(Vector3 pos, Rarity rarity, int level)
    {
        if (affixPool == null || affixPool.Length == 0) return;

        var config = affixPool[Random.Range(0, affixPool.Length)];
        var runtime = new AffixRuntime(config, rarity, level);

        SpawnDropObject(pos, ItemType.Affix, runtime);
    }

    /// <summary>生成资源掉落物</summary>
    private void SpawnResourceDrop(Vector3 pos, ItemType type, int amount)
    {
        SpawnDropObject(pos, type, amount);
    }

    /// <summary>生成掉落物GameObject</summary>
    private void SpawnDropObject(Vector3 pos, ItemType type, object data)
    {
        // 随机偏移
        Vector3 offset = new Vector3(Random.Range(-0.5f, 0.5f), Random.Range(0f, 0.3f), 0f);
        Vector3 spawnPos = pos + offset;

        GameObject dropObj;
        if (dropItemPrefab != null)
        {
            dropObj = Instantiate(dropItemPrefab, spawnPos, Quaternion.identity);
        }
        else
        {
            // 临时：创建简单掉落物
            dropObj = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            dropObj.transform.position = spawnPos;
            dropObj.transform.localScale = Vector3.one * 0.3f;

            // 设置颜色
            var renderer = dropObj.GetComponent<Renderer>();
            if (renderer != null)
            {
                renderer.material.color = type switch
                {
                    ItemType.AttackCore => Color.blue,
                    ItemType.Affix => Color.green,
                    ItemType.Gold => Color.yellow,
                    ItemType.Dust => Color.magenta,
                    _ => Color.white,
                };
            }

            // 移除3D碰撞器，添加2D
            var col3d = dropObj.GetComponent<Collider>();
            if (col3d != null) Object.Destroy(col3d);
            var col2d = dropObj.AddComponent<CircleCollider2D>();
            col2d.isTrigger = true;
            col2d.radius = 0.5f;
        }

        // 添加拾取组件
        var pickup = dropObj.GetComponent<DropPickup>();
        if (pickup == null) pickup = dropObj.AddComponent<DropPickup>();
        pickup.Initialize(type, data);

        EventBus.Publish(new OnItemDroppedEvent(dropObj, type));
    }

    /// <summary>20秒无击杀保底</summary>
    private void SpawnSafetyCoreDrop()
    {
        safetyDropSpawned = true;
        Vector3 playerPos = PlayerController.Instance != null
            ? PlayerController.Instance.transform.position : Vector3.zero;
        Vector3 dropPos = playerPos + new Vector3(Random.Range(-1f, 1f), 0f, 0f);

        SpawnAttackCoreDrop(dropPos, Rarity.White, 1);
        Debug.Log("[DropSystem] 20秒无击杀保底：生成攻击核心");
    }

    /// <summary>获取当前关卡品级</summary>
    private Rarity GetCurrentRarity()
    {
        // 简化品级表
        return currentLevelIndex switch
        {
            0 => Rarity.White, // 第1关100%白
            1 => Random.value < 0.15f ? Rarity.Green : Rarity.White,
            2 => Random.value < 0.05f ? Rarity.Blue : (Random.value < 0.25f ? Rarity.Green : Rarity.White),
            _ => Rarity.White,
        };
    }
}
