using UnityEngine;
using System.Collections.Generic;
using System.Collections;

public class playerhealt : MonoBehaviour
{
    public int maxHealt = 3;
    private int curentHealth;

    public HeartUI heartUI;

    private SpriteRenderer spriteRenderer;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        curentHealth = maxHealt;
        heartUI.SetMaxHearts(maxHealt);
        
        spriteRenderer = GetComponent<SpriteRenderer>();
        
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        Enemy enemy = collision.GetComponent<Enemy>();
        if (enemy)
        {
            TakeDamage(enemy.dmg);
        }
    }

    private void TakeDamage(int damage)
    {
        curentHealth -= damage;
        heartUI.UpdateHearts(curentHealth);

        StartCoroutine(FlasRead());
        if (curentHealth <= 0) { 
        
        
        
        }

    }

    private IEnumerator FlasRead()
    {
        spriteRenderer.color = Color.red;
        yield return new WaitForSeconds(0.2f);
        spriteRenderer.color = Color.white;

    }
}
