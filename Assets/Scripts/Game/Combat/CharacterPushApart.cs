using UnityEngine;

/// <summary>
/// 角色碰撞组件
/// 配合 Kinematic Rigidbody2D + useFullKinematicContacts 使用
/// 碰撞时不推开，而是阻止移动（像撞墙一样）
/// 
/// 需要：
/// - Rigidbody2D (Kinematic, useFullKinematicContacts = true)
/// - Collider2D (isTrigger = false)
/// </summary>
[RequireComponent(typeof(Rigidbody2D))]
public class CharacterPushApart : MonoBehaviour
{
    private Rigidbody2D rb;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Kinematic;
        rb.useFullKinematicContacts = true;
    }
}
