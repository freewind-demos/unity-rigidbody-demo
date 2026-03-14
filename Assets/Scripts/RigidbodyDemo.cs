using UnityEngine;

/// <summary>
/// 演示Rigidbody刚体组件的使用
/// Rigidbody让物体受物理引擎控制
/// </summary>
public class RigidbodyDemo : MonoBehaviour
{
    private Rigidbody rb;
    public float jumpForce = 5f;
    public float moveSpeed = 5f;

    void Start()
    {
        // 获取或添加Rigidbody
        rb = GetComponent<Rigidbody>();
        if (rb == null)
        {
            rb = gameObject.AddComponent<Rigidbody>();
        }

        // 设置属性
        rb.mass = 1f;           // 质量
        rb.drag = 0f;           // 空气阻力
        rb.angularDrag = 0.05f; // 角阻力
        rb.useGravity = true;    // 使用重力
        rb.isKinematic = false;  // 是否受物理控制
    }

    void FixedUpdate()
    {
        // 在FixedUpdate中处理物理
        float h = Input.GetAxis("Horizontal");
        float v = Input.GetAxis("Vertical");

        Vector3 force = new Vector3(h, 0, v) * moveSpeed;
        rb.AddForce(force);
    }

    void Update()
    {
        // 跳跃
        if (Input.GetKeyDown(KeyCode.Space) && IsGrounded())
        {
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
        }
    }

    // 检测是否在地面
    bool IsGrounded()
    {
        return Physics.CheckSphere(transform.position + Vector3.down * 0.5f, 0.2f);
    }
}
