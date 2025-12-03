using UnityEngine;

public class EnemyDetect : MonoBehaviour
{
    [Header("Phát hiện Player")]
    public Vector2 detectBoxSize = new Vector2(6f, 2f);
    public float offsetX = 3f;
    public LayerMask playerLayer;

    [Header("Tấn công Player")]
    public float damage = 25f;
    public float attackCooldown = 1.5f;

    private Transform player;
    private SpriteRenderer spriteRenderer;
    private Animator animator;
    private bool playerDetected = false;
    private bool canAttack = true;

    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        animator = GetComponent<Animator>();
    }

    void Update()
    {
        // Phát hiện player trong vùng
        Collider2D hit = Physics2D.OverlapBox(
            new Vector2(transform.position.x + offsetX * transform.localScale.x, transform.position.y),
            detectBoxSize,
            0,
            playerLayer
        );

        playerDetected = (hit != null);

        if (animator != null)
        {
            animator.SetBool("isAttacking", playerDetected);
        }

        if (playerDetected)
        {
            player = hit.transform;
            if (spriteRenderer != null)
                spriteRenderer.flipX = (player.position.x > transform.position.x);

            // Chỉ bắt đầu tấn công nếu cooldown đã xong
            if (canAttack)
            {
                animator.SetTrigger("Attack"); // Kích hoạt animation tấn công
                canAttack = false;
                Invoke(nameof(ResetAttack), attackCooldown);
            }
        }
    }

    // Gọi lại sau mỗi attackCooldown để enemy có thể đánh lần nữa
    void ResetAttack()
    {
        canAttack = true;
    }

    // 🔥 Hàm này sẽ được gọi đúng lúc animation vung tay
    // => Thêm "Animation Event" trong Unity để gọi hàm này tại khung đánh trúng
    public void DealDamage()
    {
        if (player == null) return;

        // Kiểm tra player vẫn trong vùng phát hiện
        Collider2D hit = Physics2D.OverlapBox(
            new Vector2(transform.position.x + offsetX * transform.localScale.x, transform.position.y),
            detectBoxSize,
            0,
            playerLayer
        );

        if (hit != null)
        {
            PlayerHealth playerHealth = hit.GetComponent<PlayerHealth>();
            if (playerHealth != null)
            {
                playerHealth.TakeDamage(damage);
                Debug.Log("Enemy hit player!");
            }
        }
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Vector3 boxCenter = new Vector3(
            transform.position.x + offsetX * transform.localScale.x,
            transform.position.y,
            0
        );
        Gizmos.DrawWireCube(boxCenter, detectBoxSize);
    }
}
