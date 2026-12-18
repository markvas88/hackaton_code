using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BossAttack : MonoBehaviour
{
    public int rand;
    Vector3 StartPosition;
    public GameObject enemy;
    public float speed;

    void Start()
    {
        InvokeRepeating("SpawnEnemy", 3f, 2f);
    }

    void SpawnEnemy()
    {
        rand = Random.Range(1, 4); // 1 2 3
        if(rand == 1)
        {
            StartPosition = new Vector3(10, 8f, 0);
        }
        
        else if(rand == 2)
        {
            StartPosition = new Vector3(10, 4.5f, 0);
        }
        else
        {
            StartPosition = new Vector3(10, 0.75f, 0);
        }
        
        GameObject myEnemy = Instantiate(enemy, StartPosition, Quaternion.identity);
        myEnemy.GetComponent<Rigidbody2D>().AddForce(Vector2.left * speed, ForceMode2D.Impulse);
        speed += 1f;
    }
}
