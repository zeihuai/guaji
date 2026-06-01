using UnityEngine;

/// <summary>
/// 游戏模式管理器
/// 管理当前游戏状态（战斗、清理、结算等）
/// </summary>
public class GameModeManager : Singleton<GameModeManager>
{
    public GameMode CurrentGameMode { get; private set; }

    [SerializeField]
    private GameMode defaultMode = GameMode.Battle;

    protected override void Awake()
    {
        base.Awake();
        CurrentGameMode = defaultMode;
    }

    private void Start()
    {
        EventBus.Publish(new GameModeChangedEvent(CurrentGameMode));
    }

    /// <summary>切换游戏模式</summary>
    public void ChangeMode(GameMode newMode)
    {
        if (CurrentGameMode == newMode) return;

        CurrentGameMode = newMode;
        EventBus.Publish(new GameModeChangedEvent(newMode));
        Debug.Log($"[GameMode] 切换到: {newMode}");
    }
}
