using UnityEngine;

public class PrefabWeapon : MonoBehaviour
{
    public Transform firePoint;
    public GameObject bulletPrefab;

    void Update()
    {
        bool shootPressed = false;

#if UNITY_ANDROID || UNITY_IOS || UNITY_EDITOR
        if (MobileControlsUI.Instance != null && MobileControlsUI.Instance.shootPressed)
        {
            shootPressed = true;
            MobileControlsUI.Instance.shootPressed = false; // Reset sau khi bắn 1 lần
        }
#endif

        if (!shootPressed && Input.GetButtonDown("Fire1"))
        {
            shootPressed = true;
        }

        if (shootPressed)
            Shoot();
    }

    public void Shoot()
    {
        Instantiate(bulletPrefab, firePoint.position, firePoint.rotation);
    }
}