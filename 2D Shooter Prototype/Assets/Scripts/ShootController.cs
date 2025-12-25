using UnityEngine;
using UnityEngine.UI;

public class ShootController : MonoBehaviour
{
    [Header("Shooting Settings")]
    [SerializeField] private GameObject bulletPrefab;
    [SerializeField] private Transform firePoint;
    [SerializeField] private float bulletSpeed = 10f;
    [SerializeField] private float fireRate = 0.5f;

    [Header("References")]
    [SerializeField] private AimJoystickController aimController;
    [SerializeField] private Button shootButton;

    private float nextFireTime = 0f;

    void Start()
    {
        if (shootButton != null)
        {
            shootButton.onClick.AddListener(Shoot);
        }
        else
        {
            Debug.LogWarning("Shoot button not assigned!");
        }
    }

    public void Shoot()
    {
        if (Time.time < nextFireTime) return;

        nextFireTime = Time.time + fireRate;

        // Get aim direction from aim joystick
        Vector2 shootDirection = aimController.GetAimDirection();

        // Default to right if not aiming
        if (shootDirection.magnitude < 0.1f)
        {
            shootDirection = Vector2.right;
        }

        // Create bullet
        GameObject bullet = Instantiate(bulletPrefab, firePoint.position, Quaternion.identity);

        // Set bullet rotation
        float angle = Mathf.Atan2(shootDirection.y, shootDirection.x) * Mathf.Rad2Deg;
        bullet.transform.rotation = Quaternion.AngleAxis(angle, Vector3.forward);

        // Add velocity to bullet
        Rigidbody2D rb = bullet.GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            rb.linearVelocity = shootDirection * bulletSpeed;
        }

        // Auto-destroy bullet
        Destroy(bullet, 2f);

        // Optional: Add shooting effect/sound
        Debug.Log("Bang!");
    }

    // Optional: Auto-fire when targeting enemy
    void Update()
    {
        // Auto-shoot when targeting enemy (optional feature)
        if (aimController.IsTargetingEnemy() && Time.time >= nextFireTime)
        {
            Shoot();
        }
    }
}

