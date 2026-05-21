using UnityEngine;

public class EnemyPatrol : MonoBehaviour
{
    public float speed = 2f;
    public float patrolRange = 5f;       // How far left/right from start position
    public int damageAmount = 1;

    private bool movingRight = true;
    private Vector2 startPosition;
    private SpriteRenderer spriteRenderer;

    void Start()
    {
        startPosition = transform.position;
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        Vector2 moveDir = movingRight ? Vector2.right : Vector2.left;
        transform.Translate(moveDir * speed * Time.deltaTime);

        // Turn around when exceeding patrol range from start position
        if (transform.position.x > startPosition.x + patrolRange)
        {
            movingRight = false;
            FlipSprite();
        }
        else if (transform.position.x < startPosition.x - patrolRange)
        {
            movingRight = true;
            FlipSprite();
        }
    }

    private void FlipSprite()
    {
        if (spriteRenderer != null)
        {
            // Flip horizontally: true when moving left
            spriteRenderer.flipX = !movingRight;
        }
    }

    private void OnCollisionEnter2D(Collision2D other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            Health playerHealth = other.gameObject.GetComponent<Health>();
            PlayerController player = other.gameObject.GetComponent<PlayerController>();
            if (playerHealth != null){
                player.TakeDamage(damageAmount);
                playerHealth.TakeDamage(damageAmount);}
        }
    }
}