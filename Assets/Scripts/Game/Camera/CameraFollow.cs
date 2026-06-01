using UnityEngine;

/// <summary>
/// 相机跟随脚本
/// 跟随玩家X轴移动，Y轴固定
/// </summary>
public class CameraFollow : MonoBehaviour
{
    [Header("跟随设置")]
    [SerializeField] private Transform target;
    [SerializeField] private Vector3 offset = new Vector3(0f, 2f, -10f);
    [SerializeField] private float smoothSpeed = 5f;
    [SerializeField] private bool smoothFollow = true;

    private void LateUpdate()
    {
        // 自动查找玩家
        if (target == null && PlayerController.Instance != null)
        {
            target = PlayerController.Instance.transform;
        }

        if (target == null) return;

        Vector3 desiredPosition = new Vector3(target.position.x + offset.x, offset.y, offset.z);

        if (smoothFollow)
        {
            transform.position = Vector3.Lerp(transform.position, desiredPosition, smoothSpeed * Time.deltaTime);
        }
        else
        {
            transform.position = desiredPosition;
        }
    }
}
