using UnityEngine;
using UnityEngine.Events;

public class Health : MonoBehaviour
{
    [SerializeField] private float startingHealth;
    public float currentHealth { get; private set; }
    private Animator anim;
    private bool dead;

    [Header("Events")]
    public UnityEvent onDeath;   // assign in Inspector to show Game Over UI

    private void Awake()
    {
        currentHealth = startingHealth;
        anim = GetComponent<Animator>();
    }

    public void TakeDamage(float _damage)
    {
        if (dead) return;

        currentHealth = Mathf.Clamp(currentHealth - _damage, 0, startingHealth);

        if (currentHealth > 0)
        {
            anim.SetTrigger("hurt");
            // iframes logic here
        }
        else
        {
            Die();
        }
    }

    private void Die()
    {
        if (!dead)
        {
            dead = true;
            anim.SetTrigger("die");
            GetComponent<PlayerController>().enabled = false;

            // Trigger the death event (e.g., show Game Over panel)
            onDeath?.Invoke();
        }
    }

    public void AddHealth(float _value)
    {
        currentHealth = Mathf.Clamp(currentHealth + _value, 0, startingHealth);
    }
}