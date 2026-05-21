using UnityEngine;

public class CupFinish : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        Debug.Log("Cup triggered by: " + other.gameObject.name);

        if (other.CompareTag("Player"))
        {
            Debug.Log("Player reached the cup! You win!");

            GameManager gm = FindObjectOfType<GameManager>();
            if (gm != null)
            {
                gm.ShowWinPanel();
            }
            else
            {
                Debug.LogError("GameManager not found in scene!");
            }
        }
    }
}