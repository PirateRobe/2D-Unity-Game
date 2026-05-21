using UnityEngine;

public class EnemyDamage : MonoBehaviour
{
    [SerializeField] protected float damage;

    protected void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            Health playerHealth = collision.GetComponent<Health>();
            PlayerController player = collision.GetComponent<PlayerController>();
            if (player != null)
            {
                playerHealth.TakeDamage(damage);
                player.TakeDamage((int)damage); // Convert float to int for your damage method
            }
        }
    }
}