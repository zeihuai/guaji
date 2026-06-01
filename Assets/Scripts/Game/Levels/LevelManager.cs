using UnityEngine;
using System.Collections.Generic;
using MFramework.Event;

/// <summary>
/// 关卡管理器
/// 管理当前关卡的刷怪波次、目标判定、关卡流转
/// 第1关逻辑：角色自动向右走，遇到怪物攻击，三波怪物，第三波精英，全清后出传送门
/// </summary>
public class LevelManager : Singleton<LevelManager>, IEventReceiver<OnEnemyKilledEvent>
{
    [Header("关卡配置列表")]
    [SerializeField] private LevelConfig[] levelConfigs;

    [Header("敌人Prefab（临时，后续替换）")]
    [SerializeField] private GameObject defaultEnemyPrefab;

    [Header("传送门Prefab")]
    [SerializeField] private GameObject portalPrefab;

    [Header("刷怪设置")]
    [SerializeField] private float spawnDistanceAhead = 8f;  // 在玩家前方多远刷怪
    [SerializeField] private float waveSpacing = 12f;        // 波次间距

    // 当前关卡状态
    private int currentLevelIndex = 0;
    private LevelConfig currentLevelConfig;
    private bool isLevelActive = false;
    private float levelTimer = 0f;

    // 波次管理
    private int currentWaveIndex = 0;
    private int totalWaves = 3;
    private int enemiesInCurrentWave = 0;
    private int enemiesKilledInCurrentWave = 0;
    private bool waveSpawned = false;
    private bool allWavesCleared = false;

    // 统计
    private int totalKillCount = 0;

    // 属性
    public bool IsLevelActive => isLevelActive;
    public int CurrentLevelIndex => currentLevelIndex;
    public int TotalKillCount => totalKillCount;
    public float LevelTimer => levelTimer;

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
        if (!isLevelActive) return;

        levelTimer += Time.deltaTime;

        // 检查是否需要刷新下一波
        CheckWaveSpawn();
    }

    /// <summary>开始新的一轮挑战</summary>
    public void StartRun()
    {
        currentLevelIndex = 0;
        totalKillCount = 0;
        StartLevel(currentLevelIndex);
    }

    /// <summary>开始指定关卡</summary>
    public void StartLevel(int levelIndex)
    {
        currentLevelIndex = levelIndex;
        currentLevelConfig = (levelConfigs != null && levelIndex < levelConfigs.Length)
            ? levelConfigs[levelIndex] : null;

        isLevelActive = true;
        levelTimer = 0f;
        currentWaveIndex = 0;
        enemiesInCurrentWave = 0;
        enemiesKilledInCurrentWave = 0;
        waveSpawned = false;
        allWavesCleared = false;

        EventBus.Publish(new OnLevelStartedEvent(levelIndex, currentLevelConfig));

        // 刷第一波
        SpawnWave(0);
    }

    /// <summary>检查波次刷新</summary>
    private void CheckWaveSpawn()
    {
        if (allWavesCleared) return;

        // 当前波次全部击杀后，刷下一波
        if (waveSpawned && enemiesKilledInCurrentWave >= enemiesInCurrentWave)
        {
            EventBus.Publish(new OnWaveClearedEvent(currentWaveIndex, totalWaves));

            currentWaveIndex++;
            if (currentWaveIndex >= totalWaves)
            {
                // 所有波次清除
                allWavesCleared = true;
                OnAllWavesCleared();
            }
            else
            {
                // 刷下一波
                SpawnWave(currentWaveIndex);
            }
        }
    }

    /// <summary>刷新一波怪物</summary>
    private void SpawnWave(int waveIndex)
    {
        waveSpawned = true;
        enemiesKilledInCurrentWave = 0;

        // 根据波次决定怪物数量和类型
        int enemyCount;
        bool isEliteWave = (waveIndex == totalWaves - 1); // 最后一波是精英波

        if (isEliteWave)
        {
            enemyCount = 1; // 精英波只有1个精英
        }
        else
        {
            enemyCount = 3 + waveIndex * 2; // 第1波3个，第2波5个
        }

        enemiesInCurrentWave = enemyCount;

        // 计算刷怪位置
        float playerX = PlayerController.Instance != null
            ? PlayerController.Instance.transform.position.x : 0f;
        float spawnX = playerX + spawnDistanceAhead + waveIndex * waveSpacing;

        // 获取关卡倍率
        float hpMul = currentLevelConfig != null ? currentLevelConfig.enemyHpMultiplier : 1f;
        float dmgMul = currentLevelConfig != null ? currentLevelConfig.enemyDamageMultiplier : 1f;

        for (int i = 0; i < enemyCount; i++)
        {
            SpawnEnemy(spawnX + i * 1.5f, hpMul, dmgMul, isEliteWave);
        }
    }

    /// <summary>生成单个敌人</summary>
    private void SpawnEnemy(float xPos, float hpMul, float dmgMul, bool isElite)
    {
        if (defaultEnemyPrefab == null)
        {
            Debug.LogWarning("[LevelManager] 没有设置敌人Prefab!");
            return;
        }

        Vector3 spawnPos = new Vector3(xPos, 0f, 0f);
        GameObject enemyObj = Instantiate(defaultEnemyPrefab, spawnPos, Quaternion.identity);
        enemyObj.tag = "Enemy";

        var controller = enemyObj.GetComponent<EnemyController>();
        if (controller == null)
        {
            controller = enemyObj.AddComponent<EnemyController>();
        }

        // 使用配置初始化（如果有关卡配置中的敌人配置）
        EnemyConfig config = GetEnemyConfigForWave(isElite);
        if (config != null)
        {
            controller.Initialize(config, hpMul, dmgMul, currentLevelIndex);
        }
        else
        {
            // 临时：使用默认值初始化
            var tempConfig = ScriptableObject.CreateInstance<EnemyConfig>();
            tempConfig.id = isElite ? "elite_temp" : "normal_temp";
            tempConfig.displayName = isElite ? "精英怪" : "小怪";
            tempConfig.enemyType = isElite ? EnemyType.Elite : EnemyType.Normal;
            tempConfig.baseHp = isElite ? 160f : 30f;
            tempConfig.baseDamage = isElite ? 14f : 8f;
            tempConfig.moveSpeed = isElite ? 2f : 3f;
            tempConfig.attackRange = isElite ? 1.5f : 1f;
            tempConfig.attackInterval = 1f;
            controller.Initialize(tempConfig, hpMul, dmgMul, currentLevelIndex);
        }
    }

    /// <summary>获取波次对应的敌人配置</summary>
    private EnemyConfig GetEnemyConfigForWave(bool isElite)
    {
        if (currentLevelConfig == null) return null;

        if (isElite && currentLevelConfig.eliteSpawns != null && currentLevelConfig.eliteSpawns.Length > 0)
        {
            return currentLevelConfig.eliteSpawns[0].eliteConfig;
        }

        if (!isElite && currentLevelConfig.spawnWaves != null && currentLevelConfig.spawnWaves.Length > 0)
        {
            var wave = currentLevelConfig.spawnWaves[0];
            if (wave.spawnGroups != null && wave.spawnGroups.Length > 0)
            {
                return wave.spawnGroups[0].enemyConfig;
            }
        }

        return null;
    }

    /// <summary>所有波次清除后</summary>
    private void OnAllWavesCleared()
    {
        isLevelActive = false;
        EventBus.Publish(new OnAllWavesClearedEvent(currentLevelIndex));

        // 生成传送门
        SpawnPortal();
    }

    /// <summary>生成传送门</summary>
    private void SpawnPortal()
    {
        float playerX = PlayerController.Instance != null
            ? PlayerController.Instance.transform.position.x : 0f;
        Vector3 portalPos = new Vector3(playerX + 5f, 0f, 0f);

        if (portalPrefab != null)
        {
            Instantiate(portalPrefab, portalPos, Quaternion.identity);
        }
        else
        {
            // 临时：创建一个简单的传送门对象
            var portal = GameObject.CreatePrimitive(PrimitiveType.Cube);
            portal.name = "Portal";
            portal.transform.position = portalPos;
            portal.transform.localScale = new Vector3(1f, 2f, 1f);
            portal.GetComponent<Renderer>().material.color = Color.cyan;

            // 添加触发器
            var collider = portal.GetComponent<Collider>();
            if (collider != null) Destroy(collider);
            var col2d = portal.AddComponent<BoxCollider2D>();
            col2d.isTrigger = true;

            portal.AddComponent<PortalTrigger>();
        }
    }

    /// <summary>进入下一关</summary>
    public void ProceedToNextLevel()
    {
        currentLevelIndex++;
        if (levelConfigs != null && currentLevelIndex < levelConfigs.Length)
        {
            StartLevel(currentLevelIndex);
        }
        else
        {
            // 所有关卡完成
            EventBus.Publish(new OnLevelCompletedEvent(currentLevelIndex - 1));
        }
    }

    #region 事件处理

    public void OnEvent(OnEnemyKilledEvent evt)
    {
        totalKillCount++;
        enemiesKilledInCurrentWave++;
    }

    #endregion
}
