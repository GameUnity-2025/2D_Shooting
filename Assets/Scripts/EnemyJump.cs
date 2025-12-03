using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyJumpMove : MonoBehaviour
{
    [Header("Cấu hình nhảy")]
    public float jumpForce = 7f;        // Lực nhảy lên
    public float moveForce = 3f;        // Lực nhảy theo chiều ngang
    public float jumpCooldown = 2f;     // Thời gian giữa hai lần nhảy
    public LayerMask groundLayer;       // Layer mặt đất

    [Header("Phát hiện mặt đất")]
    public Transform groundCheck;       // Vị trí kiểm tra mặt đất
    public float groundCheckRadius = 0.2f;

    [Header("Phạm vi di chuyển")]
    public Transform leftPoint;         // Giới hạn trái
    public Transform rightPoint;        // Giới hạn phải

    private Rigidbody2D rb;
    private bool isGrounded = false;
    private bool facingRight = true;     // Hướng nhảy hiện tại
    private float nextJumpTime = 0f;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        // Kiểm tra có chạm đất không
        isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);

        // Kiểm tra giới hạn di chuyển
        if (facingRight && transform.position.x >= rightPoint.position.x)
        {
            Flip();
        }
        else if (!facingRight && transform.position.x <= leftPoint.position.x)
        {
            Flip();
        }

        // Nếu chạm đất và đủ thời gian thì nhảy
        if (isGrounded && Time.time >= nextJumpTime)
        {
            Jump();
            nextJumpTime = Time.time + jumpCooldown;
        }
    }

    void Jump()
    {
        float direction = facingRight ? 1f : -1f;

        // Đặt lại vận tốc cũ
        rb.velocity = Vector2.zero;

        // Nhảy chéo lên
        rb.AddForce(new Vector2(direction * moveForce, jumpForce), ForceMode2D.Impulse);
    }

    void Flip()
    {
        facingRight = !facingRight;
        Vector3 scale = transform.localScale;
        scale.x *= -1;
        transform.localScale = scale;
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.green;
        if (groundCheck != null)
            Gizmos.DrawWireSphere(groundCheck.position, groundCheckRadius);

        Gizmos.color = Color.yellow;
        if (leftPoint != null && rightPoint != null)
        {
            Gizmos.DrawLine(leftPoint.position, rightPoint.position);
        }
    }
}
