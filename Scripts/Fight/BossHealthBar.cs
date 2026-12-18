
using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    public float health = 100f;
    public float damage = 10f;

    public GameObject panel;

    private void Start()
    {
        if (panel != null)
            panel.SetActive(false);

    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Bullet"))
        {
            health -= damage;
            Destroy(other.gameObject);

            if (health <= 0)
            {

                if (panel != null)
                    panel.SetActive(true);

                Destroy(gameObject);
            }
        }
    }
}