using UnityEngine;
using UnityEngine.UI;
using MFramework.Event;

/// <summary>
/// HUD控制器
/// 显示玩家血条、关卡信息、资源等
/// </summary>
public class HUDController : MonoBehaviour,
    IEventReceiver<OnPlayerDamagedEvent>,
    IEventReceiver<OnPlayerHealedEvent>,
    IEventReceiver<OnLevelStartedEvent>,
    IEventReceiver<OnWaveClearedEvent>,
    IEventReceiver<OnAllWavesClearedEvent>
{
    [Header("血条")]
    [SerializeField] private Slider hpSlider;
    [SerializeField] private Text hpText;

    [Header("关卡信息")]
    [SerializeField] private Text levelText;
    [SerializeField] private Text waveText;
    [SerializeField] private Text timerText;

    [Header("资源")]
    [SerializeField] private Text goldText;
    [SerializeField] private Text dustText;

    [Header("提示")]
    [SerializeField] private Text messageText;
    private float messageTimer = 0f;

    private void OnEnable()
    {
        EventBus.Subscribe<OnPlayerDamagedEvent>(this);
        EventBus.Subscribe<OnPlayerHealedEvent>(this);
        EventBus.Subscribe<OnLevelStartedEvent>(this);
        EventBus.Subscribe<OnWaveClearedEvent>(this);
        EventBus.Subscribe<OnAllWavesClearedEvent>(this);
    }

    private void OnDisable()
    {
        EventBus.Unsubscribe<OnPlayerDamagedEvent>(this);
        EventBus.Unsubscribe<OnPlayerHealedEvent>(this);
        EventBus.Unsubscribe<OnLevelStartedEvent>(this);
        EventBus.Unsubscribe<OnWaveClearedEvent>(this);
        EventBus.Unsubscribe<OnAllWavesClearedEvent>(this);
    }

    private void Update()
    {
        UpdateTimer();
        UpdateResources();

        // 消息淡出
        if (messageTimer > 0f)
        {
            messageTimer -= Time.deltaTime;
            if (messageTimer <= 0f && messageText != null)
            {
                messageText.text = "";
            }
        }
    }

    private void UpdateTimer()
    {
        if (timerText == null) return;
        if (LevelManager.Instance == null) return;

        float time = LevelManager.Instance.LevelTimer;
        int minutes = Mathf.FloorToInt(time / 60f);
        int seconds = Mathf.FloorToInt(time % 60f);
        timerText.text = $"{minutes:00}:{seconds:00}";
    }

    private void UpdateResources()
    {
        if (InventorySystem.Instance == null) return;
        if (goldText != null) goldText.text = $"金币: {InventorySystem.Instance.Gold}";
        if (dustText != null) dustText.text = $"魔尘: {InventorySystem.Instance.Dust}";
    }

    private void UpdateHpBar(float current, float max)
    {
        if (hpSlider != null) hpSlider.value = max > 0 ? current / max : 0f;
        if (hpText != null) hpText.text = $"{Mathf.CeilToInt(current)}/{Mathf.CeilToInt(max)}";
    }

    private void ShowMessage(string msg, float duration = 3f)
    {
        if (messageText != null)
        {
            messageText.text = msg;
            messageTimer = duration;
        }
        Debug.Log($"[HUD] {msg}");
    }

    #region 事件处理

    public void OnEvent(OnPlayerDamagedEvent evt)
    {
        UpdateHpBar(evt.currentHp, evt.maxHp);
    }

    public void OnEvent(OnPlayerHealedEvent evt)
    {
        if (PlayerController.Instance != null)
        {
            UpdateHpBar(evt.currentHp, PlayerController.Instance.Health.MaxHp);
        }
    }

    public void OnEvent(OnLevelStartedEvent evt)
    {
        if (levelText != null)
            levelText.text = $"第 {evt.levelIndex + 1} 关";
        if (waveText != null)
            waveText.text = "波次: 1/3";
        ShowMessage($"第 {evt.levelIndex + 1} 关开始!");
    }

    public void OnEvent(OnWaveClearedEvent evt)
    {
        if (waveText != null)
            waveText.text = $"波次: {evt.waveIndex + 1}/{evt.totalWaves} 已清除";
        ShowMessage($"第 {evt.waveIndex + 1} 波清除!");
    }

    public void OnEvent(OnAllWavesClearedEvent evt)
    {
        ShowMessage("所有怪物已清除! 传送门已出现，按空格进入下一关");
    }

    #endregion
}
