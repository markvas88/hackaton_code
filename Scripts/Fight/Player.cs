
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player : MonoBehaviour
{
    public Collider2D playerCollider;

    private Animator animator;
    private Rigidbody2D rb;

    public bool jump = false;

    float speed = 4f;

    public AudioClip clipJump;
    public string platformLayerName = "Platform";

    private int platformLayer;
    private bool ignoringPlatforms = false;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();

        platformLayer = LayerMask.NameToLayer(platformLayerName);
    }

    void Update()
    {
        {
        Move();
        }
        if (platformLayer == -1)
            return;

        if (jump && rb.velocity.y > 0.1f)
        {
            if (!ignoringPlatforms)
            {
                Physics2D.IgnoreLayerCollision(
                    gameObject.layer,
                    platformLayer,
                    true
                );

                ignoringPlatforms = true;
            }
        }


        if (ignoringPlatforms && rb.velocity.y <= 0.1f)
        {
            Physics2D.IgnoreLayerCollision(
                gameObject.layer,
                platformLayer,
                false
            );

            ignoringPlatforms = false;
        }
    }

    void Move()
    {
        float x = Input.GetAxis("Horizontal");

        rb.velocity = new Vector2(
            x * speed,
            rb.velocity.y
        );

        if (Input.GetKeyDown(KeyCode.Space) && !jump)
        {
            AudioSource.PlayClipAtPoint(
                clipJump,
                transform.position
            );

            rb.AddForce(Vector2.up * 450);

            animator.SetBool("Jump", true);

            jump = true;
        }

        if (rb.velocity.x == 0)
        {
            animator.SetBool("Walk", false);
        }
        else
        {
            animator.SetBool("Walk", true);
        }

        if (rb.velocity.x < 0)
        {
            transform.rotation = new Quaternion(0, 0, 0, 0);
        }

        if (rb.velocity.x > 0)
        {
            transform.rotation = new Quaternion(0, 180, 0, 0);
        }
    }

    private void OnCollisionEnter2D(Collision2D other)
    {
        foreach (ContactPoint2D contact in other.contacts)
        {
            if (contact.normal.y > 0.5f)
            {
                jump = false;

                animator.SetBool("Jump", false);

                break;
            }
        }
    }

    private void OnCollisionExit2D(Collision2D other)
    {
    }
    private void OnTriggerExit2D(Collider2D other)
    {
    }
}
