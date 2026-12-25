using UnityEngine;

public class HitboxDamage : MonoBehaviour
{
    public int damage = 10;
    public float knockbackForce = 5f;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Enemy"))
        {
            Enemy enemy = collision.GetComponent<Enemy>();

            if (enemy != null)
            {
                enemy.TakeDamage(damage);

                Vector2 direction = (collision.transform.position - transform.position).normalized;

                enemy.Knockback(direction, knockbackForce);
            }
        }
    }
}