using UnityEngine;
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

        // Nếu GameManager có giá trị máu giữ lại thì dùng, không thì set max
        if (GameManager.Instance != null && GameManager.Instance.playerCurrentHealth > 0)
            currentHealth = GameManager.Instance.playerCurrentHealth;
        else
            currentHealth = maxHealth;

        if (healthBar == null)
        {
            HealthBar found = FindObjectOfType<HealthBar>();
            if (found != null)
                healthBar = found;
        }

        healthBar?.SetMaxHealth(maxHealth);
        healthBar?.SetHealth(currentHealth);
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

        // Cập nhật máu vào GameManager để qua màn giữ nguyên
        if (GameManager.Instance != null)
            GameManager.Instance.playerCurrentHealth = currentHealth;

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

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.collider.CompareTag("Enemy"))
        {
            TakeDamage(maxHealth * 0.5f);
            if (rb != null)
                rb.velocity = Vector2.zero;
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Enemy"))
        {
            TakeDamage(20);
        }
        else if (collision.CompareTag("EnemyBullet"))
        {
            TakeDamage(10);
            Destroy(collision.gameObject);
        }
    }
}
