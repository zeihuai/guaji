using UnityEngine;

/// <summary>
/// Locks a 2D character on a configurable Z depth.
/// Useful when the project uses Z position for front/back visual order.
/// </summary>
[DisallowMultipleComponent]
public class CharacterZDepth : MonoBehaviour
{
    [Header("Depth")]
    [SerializeField] private float zDepth = 0f;

    [Header("Options")]
    [SerializeField] private bool applyInEditMode = true;
    [SerializeField] private bool lockDuringPlay = true;

    public float ZDepth => zDepth;

    public void SetZDepth(float value)
    {
        zDepth = value;
        ApplyZDepth();
    }

    public bool IsSameDepthAs(Transform other, float tolerance)
    {
        if (other == null) return false;
        return Mathf.Abs(transform.position.z - other.position.z) <= tolerance;
    }

    private void Reset()
    {
        zDepth = transform.position.z;
    }

    private void Awake()
    {
        ApplyZDepth();
    }

    private void LateUpdate()
    {
        if (Application.isPlaying && lockDuringPlay)
            ApplyZDepth();
    }

    private void OnValidate()
    {
        if (!Application.isPlaying && applyInEditMode)
            ApplyZDepth();
    }

    private void ApplyZDepth()
    {
        Vector3 position = transform.position;
        if (Mathf.Approximately(position.z, zDepth)) return;

        position.z = zDepth;
        transform.position = position;
    }
}
