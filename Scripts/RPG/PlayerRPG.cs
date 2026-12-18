using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class PlayeRPG : MonoBehaviour
{
    private Rigidbody2D rb;
    private Animator animator;
    public float speed = 5f;
    public GameObject text;
    Vector3 position;


    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
    } 
    // Update is called once per frame
    void Update()
    {
        position = Vector3.zero;
        position = new Vector3(Input.GetAxis("Horizontal"), Input.GetAxis("Vertical"), 0f).normalized;
        if(position.sqrMagnitude > 0)
        {
            rb.MovePosition(transform.position + position * speed * Time.deltaTime);
            animator.SetFloat("MoveX", position.x);
            animator.SetFloat("MoveY", position.y);
            animator.SetBool("Walk", true);
            
        }
        else
        {
            animator.SetBool("Walk", false);
        }
    }
    private void OnTriggerEnter2D(Collider2D other)
    {
        if(other.gameObject.name == "Text")
        {
            text.gameObject.SetActive(true);
        } 
    }
    private void OnTriggerExit2D(Collider2D other)
    {
        if(other.gameObject.name == "Text")
        {
            text.gameObject.SetActive(false);
        }
    }
    
    
}

