using UnityEngine;

/// <summary>
/// 受击闪白效果
/// 配合 Custom/SpriteShadow shader 的 _FlashAmount 属性使用
/// </summary>
[RequireComponent(typeof(SpriteRenderer))]
[RequireComponent(typeof(HealthComponent))]
public class HitFlashEffect : MonoBehaviour
{
    [Header("闪白设置")]
    [SerializeField] private Color flashColor = Color.white;
    [SerializeField] private float flashDelay = 0.28f;
    [SerializeField] private float flashDuration = 0.5f;

    private SpriteRenderer spriteRenderer;
    private Material material;
    private HealthComponent health;
    private float flashDelayTimer = 0f;
    private float flashTimer = 0f;
    private bool flashPending = false;
    private bool isFlashing = false;

    private static readonly int FlashAmountID = Shader.PropertyToID("_FlashAmount");
    private static readonly int FlashColorID = Shader.PropertyToID("_FlashColor");

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        health = GetComponent<HealthComponent>();
    }

    private void OnEnable()
    {
        if (health != null)
            health.OnDamaged += OnDamaged;
    }

    private void OnDisable()
    {
        if (health != null)
            health.OnDamaged -= OnDamaged;
    }

    private void LateUpdate()
    {
        // 每帧在LateUpdate中设置材质属性，确保不被Animator覆盖
        if (material == null)
        {
            material = spriteRenderer.material;
            material.SetColor(FlashColorID, flashColor);
            material.SetFloat(FlashAmountID, 0f);
        }

        if (flashPending)
        {
            flashDelayTimer -= Time.deltaTime;
            if (flashDelayTimer <= 0f)
            {
                flashPending = false;
                isFlashing = true;
                flashTimer = flashDuration;
            }
        }

        if (isFlashing)
        {
            flashTimer -= Time.deltaTime;
            if (flashTimer <= 0f)
            {
                isFlashing = false;
            }
        }

        material.SetFloat(FlashAmountID, isFlashing ? 1f : 0f);
    }

    private void OnDamaged(float damage, float currentHp)
    {
        PlayDelayedFlash();
    }

    /// <summary>延迟到受击动画中段再闪白</summary>
    public void PlayDelayedFlash()
    {
        isFlashing = false;
        flashPending = true;
        flashDelayTimer = Mathf.Max(0f, flashDelay);
        flashTimer = 0f;
    }

    /// <summary>立即闪白，可供动画事件或特殊命中使用</summary>
    public void PlayFlashNow()
    {
        flashPending = false;
        isFlashing = true;
        flashTimer = flashDuration;
    }
}
