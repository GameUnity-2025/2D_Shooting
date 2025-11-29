using UnityEngine;
using UnityEngine.UI;

public class HealthBar : MonoBehaviour
{
    public Image fill; // Kéo HealthBar_Fill vào ô này

    public void SetMaxHealth(float health)
    {
        if (fill != null)
            fill.fillAmount = 1f;
    }

    public void SetHealth(float health)
    {
        if (fill != null)
            fill.fillAmount = health / 100f; // hoặc /maxHealth nếu bạn truyền giá trị thật
    }
}
