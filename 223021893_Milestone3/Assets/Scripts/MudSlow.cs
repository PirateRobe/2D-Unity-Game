using UnityEngine;

public class MudSlow : MonoBehaviour
{
    [SerializeField] private float slowMultiplier = 0.5f;   // 0.5 = half speed

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            PlayerController player = other.GetComponent<PlayerController>();
            if (player != null)
            {
                player.ApplySpeedModifier(slowMultiplier);
            }
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            PlayerController player = other.GetComponent<PlayerController>();
            if (player != null)
            {
                player.RemoveSpeedModifier();
            }
        }
    }
}