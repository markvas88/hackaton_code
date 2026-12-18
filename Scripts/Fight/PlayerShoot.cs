using UnityEngine;

public class PlayerShoot : MonoBehaviour
{
    public GameObject bulletPrefab;
    public Transform firePoint;
    public float bulletSpeed = 15f;
    public float fireRate = 0.15f;
    public bool facingRight = true;

    private float nextFireTime;

    void Update()
    {
        
        if (Input.GetKeyDown(KeyCode.A))
            facingRight = false;

        if (Input.GetKeyDown(KeyCode.D))
            facingRight = true;

        if (Input.GetKey(KeyCode.J) && Time.time >= nextFireTime)
        {
            Shoot();
            nextFireTime = Time.time + fireRate;
        }
    }

    void Shoot()
    {
        if (bulletPrefab == null || firePoint == null)
            return;

        float x = 0f;
        float y = 0f;

        if (Input.GetKey(KeyCode.W))
        {
            y = 1f;

            if (Input.GetKey(KeyCode.A))
                x = -1f;
            else if (Input.GetKey(KeyCode.D))
                x = 1f;
        }
        else
        {
            x = facingRight ? 1f : -1f;

            if (Input.GetKey(KeyCode.S))
                y = -1f;
        }

        Vector2 direction = new Vector2(x, y).normalized;

        GameObject bullet = Instantiate(
            bulletPrefab,
            firePoint.position,
            Quaternion.identity
        );

        Rigidbody2D rb = bullet.GetComponent<Rigidbody2D>();

        if (rb != null)
        {
            rb.velocity = direction * bulletSpeed;
        }

        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        bullet.transform.rotation = Quaternion.Euler(0, 0, angle);
    }
}