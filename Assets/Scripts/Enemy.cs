using UnityEngine;

public class Enemy : MonoBehaviour
{
    public int hp = 3;
    public int scoreValue = 10; // số điểm cộng khi enemy chết

    public void TakeDamage(int damage)
    {
        hp -= damage;
        if (hp <= 0)
        {
            Die();
        }
    }

    private void Die()
    {
        // Cộng điểm
        GameManager.Instance.AddScore(scoreValue);

        // Báo cho GameManager biết enemy đã chết
        GameManager.Instance.EnemyDied();

        // Xóa enemy khỏi scene
        Destroy(gameObject);
    }
}
