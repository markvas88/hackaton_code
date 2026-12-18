using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PlayerHealthBar : MonoBehaviour
{
    public int health; 
    public int numHP; 

    public GameObject restart; 

    public Image[] hearts; 
    public Sprite fullHeart; 
    public Sprite loseHeart; 

    private Animator animator;

    void Start()
    {
        animator = GetComponent<Animator>();
    }

    void Update() 
    {
        if(health > numHP)
        {
            health = numHP;
        }
        for(int i = 0; i < hearts.Length; i++) 
        {
            if(i < health)
            {
                hearts[i].sprite = fullHeart; 
            }
            else 
            {
                hearts[i].sprite = loseHeart; 
            }
            if( i < numHP)
            {
                hearts[i].enabled = true;
            }
            else 
            {
                hearts[i].enabled = false;
            }
        }        
    }
     
    void Death()
    {
        restart.gameObject.SetActive(true);
        Time.timeScale = 0;
    }
   
    void OnTriggerEnter2D(Collider2D other) 
    {
        if(other.gameObject.tag == "Heart")
        {
            health += 1;
            Destroy(other.gameObject);
            for(int i = 0; i < hearts.Length; i++)
            {
                if(i < health)
                {
                    hearts[i].sprite = fullHeart;
                } 
            }
        }
        if(other.gameObject.tag == "Enemy") 
        {
            health -= 1;
            for(int i = 0; i < hearts.Length; i++)
            {
                if(i < health)
                {
                    hearts[i].sprite = loseHeart;
                } 
                if( health == 0)
                {
                    animator.SetTrigger("Dying");
                    Time.timeScale = 0;
                    restart.gameObject.SetActive(true);

                }
            }
        }
    }
}