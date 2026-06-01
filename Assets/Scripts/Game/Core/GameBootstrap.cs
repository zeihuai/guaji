using UnityEngine;

/// <summary>
/// 游戏启动器
/// 负责初始化所有核心系统，确保启动顺序正确
/// </summary>
public class GameBootstrap : MonoBehaviour
{
    [Header("配置引用")]
    [SerializeField] private ProgressionConfig progressionConfig;
    [SerializeField] private PlayerConfig playerConfig;
    [SerializeField] private PotionConfig potionConfig;

    // 全局配置访问
    public static ProgressionConfig Progression { get; private set; }
    public static PlayerConfig Player { get; private set; }
    public static PotionConfig Potion { get; private set; }

    private void Awake()
    {
        // 设置全局配置引用
        Progression = progressionConfig;
        Player = playerConfig;
        Potion = potionConfig;

        // 确保必要的管理器存在
        EnsureManager<DamageSystem>("DamageSystem");
        EnsureManager<EnemyManager>("EnemyManager");
        EnsureManager<LevelManager>("LevelManager");
    }

    private void Start()
    {
        Debug.Log("[GameBootstrap] 游戏初始化完成");

        // 自动开始第一轮挑战
        if (LevelManager.Instance != null)
        {
            LevelManager.Instance.StartRun();
        }
    }

    /// <summary>确保管理器存在</summary>
    private void EnsureManager<T>(string name) where T : MonoBehaviour
    {
        if (FindFirstObjectByType<T>() == null)
        {
            var go = new GameObject(name);
            go.AddComponent<T>();
        }
    }
}
