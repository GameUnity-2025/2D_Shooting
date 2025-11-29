using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class PlayerHealth : MonoBehaviour
{
    [Header("Cài đặt máu")]
    public float maxHealth = 100f;
    public float currentHealth;

    [Header("Cài đặt rơi vực & chết")]
    public float fallDeathY = -100f;
    public GameObject deathEffect;
    public AudioClip deathSound;

    [Header("UI Thanh máu")]
    public HealthBar healthBar;

    [Header("Cài đặt tạm bất tử")]
    public float invulnerableTime = 1f;
    private bool isInvulnerable = false;

    private AudioSource audioSource;
    private bool isDead = false;
    private SpriteRenderer spriteRenderer;
    private Rigidbody2D rb;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        rb = GetComponent<Rigidbody2D>();

        currentHealth = maxHealth;

        // Tự tìm thanh máu nếu chưa gán
        if (healthBar == null)
        {
            HealthBar found = FindObjectOfType<HealthBar>();
            if (found != null)
                healthBar = found;
            else
                Debug.LogWarning("Không tìm thấy HealthBar trong Scene!");
        }

        healthBar?.SetHealth(currentHealth);



        UpdateHealthBar();
    }

    private IEnumerator FindHealthBarCoroutine()
    {
        yield return new WaitForSeconds(0.5f);
        GameObject ui = GameObject.Find("HealthBar_Fill");
        if (healthBar != null)
            healthBar.SetHealth(currentHealth);
        else
            Debug.LogWarning("Không tìm thấy HealthBar_Fill trong Canvas!");
    }

    void Update()
    {
        if (transform.position.y < fallDeathY && !isDead)
        {
            Die();
        }
    }

    public void TakeDamage(float amount)
    {
        if (isDead || isInvulnerable) return;

        currentHealth -= amount;
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);
        UpdateHealthBar();

        if (currentHealth <= 0)
        {
            Die();
        }
        else
        {
            StartCoroutine(InvulnerabilityCoroutine());
        }
    }

    private IEnumerator InvulnerabilityCoroutine()
    {
        isInvulnerable = true;

        // Hiệu ứng nhấp nháy khi bất tử
        float elapsed = 0f;
        while (elapsed < invulnerableTime)
        {
            spriteRenderer.enabled = !spriteRenderer.enabled;
            yield return new WaitForSeconds(0.1f);
            elapsed += 0.1f;
        }

        spriteRenderer.enabled = true;
        isInvulnerable = false;
    }

    private void UpdateHealthBar()
    {
        if (healthBar != null)
            healthBar.SetHealth(currentHealth);
    }

    void Die()
    {
        if (isDead) return;
        isDead = true;

        if (deathEffect != null)
            Instantiate(deathEffect, transform.position, Quaternion.identity);
        if (deathSound != null)
            AudioSource.PlayClipAtPoint(deathSound, transform.position);

        if (GameManager.Instance != null)
            GameManager.Instance.PlayerDied();

        Destroy(gameObject);
    }

    // Khi chạm vật thể (Enemy)
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.collider.CompareTag("Enemy"))
        {
            TakeDamage(maxHealth * 0.5f);

            // Ngăn lực bật ngược hoặc ngồi xuống
            if (rb != null)
                rb.velocity = Vector2.zero;
        }
    }

    // Khi bị trigger (EnemyBullet hoặc vùng tấn công)
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Enemy"))
        {
            TakeDamage(20); // trừ máu ít thôi, ví dụ 20
        }
        else if (collision.CompareTag("EnemyBullet"))
        {
            TakeDamage(10);
            Destroy(collision.gameObject);
        }
    }

}
