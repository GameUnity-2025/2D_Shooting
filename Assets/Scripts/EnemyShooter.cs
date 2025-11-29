using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyShooter : MonoBehaviour
{
    [Header("Cấu hình bắn")]
    public Transform firePoint;              // Vị trí bắn ra đạn
    public GameObject bulletPrefab;          // Prefab viên đạn
    public float fireRate = 1f;              // Tốc độ bắn (viên/giây)
    public float bulletSpeed = 10f;          // Tốc độ bay của đạn

    [Header("Phát hiện Player")]
    public Vector2 detectBoxSize = new Vector2(6f, 2f); // Kích thước vùng phát hiện
    public float offsetX = 3f;               // Khoảng cách phát hiện lệch về phía trước
    public LayerMask playerLayer;            // Layer của player (để kiểm tra va chạm)

    private float nextFireTime = 0f;
    private Transform player;
    private SpriteRenderer spriteRenderer;   // Để lật sprite trái/phải
    private Animator animator;               // Để điều khiển animation

    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        animator = GetComponent<Animator>();
    }

    void Update()
    {
        // Kiểm tra xem player có trong vùng phát hiện hay không
        Collider2D hit = Physics2D.OverlapBox(
            new Vector2(transform.position.x + offsetX * transform.localScale.x, transform.position.y),
            detectBoxSize,
            0,
            playerLayer
        );

        bool playerDetected = (hit != null);

        // Gọi animation dựa trên việc phát hiện player
        if (animator != null)
        {
            animator.SetBool("isAttacking", playerDetected);
        }

        // Nếu phát hiện player
        if (playerDetected)
        {
            player = hit.transform;

            // Quay mặt về phía player (dùng flipX để không bóp ảnh)
            if (spriteRenderer != null)
            {
                spriteRenderer.flipX = (player.position.x > transform.position.x);
            }

            // Bắn nếu đủ thời gian
            if (Time.time >= nextFireTime)
            {
                Vector3 direction = (player.position - transform.position).normalized;
                Shoot(direction);
                nextFireTime = Time.time + 1f / fireRate;
            }
        }
    }

    void Shoot(Vector3 direction)
    {
        // Tạo viên đạn tại firePoint
        GameObject bullet = Instantiate(bulletPrefab, firePoint.position, Quaternion.identity);
        Rigidbody2D rb = bullet.GetComponent<Rigidbody2D>();

        if (rb != null)
        {
            rb.velocity = direction * bulletSpeed;
        }
    }

    void OnDrawGizmosSelected()
    {
        // Vẽ vùng phát hiện player trong Scene để debug
        Gizmos.color = Color.red;
        Vector3 boxCenter = new Vector3(
            transform.position.x + offsetX * transform.localScale.x,
            transform.position.y,
            0
        );
        Gizmos.DrawWireCube(boxCenter, detectBoxSize);
    }
}
