using UnityEngine;

public class BulletOfEnemy : MonoBehaviour
{
    [Header("Cấu hình đạn Enemy")]
    public float lifetime = 3f;    // Thời gian tồn tại trước khi tự hủy
    public int damage = 10;        // Sát thương gây ra

    void Start()
    {
        // Tự hủy sau khi tồn tại đủ thời gian
        Destroy(gameObject, lifetime);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        // Nếu đạn trúng Player
        if (other.CompareTag("Player"))
        {
            PlayerHealth hp = other.GetComponent<PlayerHealth>();
            if (hp != null)
            {
                hp.TakeDamage(damage);
            }

            Destroy(gameObject); // Hủy viên đạn sau khi gây sát thương
        }
        // Nếu đạn trúng bất kỳ vật gì khác (tường, sàn, vật thể)
        // nhưng KHÔNG phải Enemy
        else if (!other.CompareTag("Enemy") && !other.CompareTag("EnemyBullet"))
        {
            Destroy(gameObject);
        }
    }
}
