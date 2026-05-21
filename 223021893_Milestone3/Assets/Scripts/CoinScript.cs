using UnityEngine;
public class CoinScript : MonoBehaviour
{
    public AudioClip collectedClip;
    // This function runs when something enters the "Trigger" collider 
    private void OnTriggerEnter2D(Collider2D other)
    {
        // Check if the thing that touched us is the Player 

       if (other.tag == "Player")
        {
            // Find the GameManager and tell it we got a coin 
            FindObjectOfType<GameManager>().AddCoin();
            Destroy(gameObject); // The coin disappears!
            PlayerController playerController = other.GetComponent<PlayerController>();
            if (playerController != null)
            {
                playerController.PlaySound(collectedClip);
            }
        }
    }
    }
