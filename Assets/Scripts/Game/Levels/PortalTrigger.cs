using UnityEngine;

/// <summary>
/// 传送门触发器
/// 玩家接近后显示交互提示，点击确认后进入下一关
/// </summary>
public class PortalTrigger : MonoBehaviour
{
    private bool playerInRange = false;
    private bool activated = false;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = true;
            // TODO: 显示UI提示"按空格进入下一关"
            Debug.Log("[Portal] 玩家进入传送门范围，按空格键进入下一关");
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = false;
        }
    }

    private void Update()
    {
        if (!playerInRange || activated) return;

        // 按空格确认进入
        if (InputSystemController.Instance.GetPlayerConfirmPressed())
        {
            activated = true;
            Debug.Log("[Portal] 进入下一关!");

            // 通知关卡管理器
            if (LevelManager.Instance != null)
            {
                LevelManager.Instance.ProceedToNextLevel();
            }

            Destroy(gameObject);
        }
    }
}
