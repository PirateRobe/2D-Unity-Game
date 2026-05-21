//using UnityEngine;

//public class IceFloor : MonoBehaviour
//{
//    public AudioClip collectedClip;
//    [SerializeField] private float slipFactor = 0.2f;   // 0 = full slip, 1 = normal control

//    private void OnTriggerEnter2D(Collider2D other)
//    {
//        if (other.CompareTag("Player"))
//        {
//            PlayerController player = other.GetComponent<PlayerController>();
//            if (player != null)
//            {
//                player.ApplyIceEffect(slipFactor);
//            }
//        }
//    }

//    private void OnTriggerExit2D(Collider2D other)
//    {
//        if (other.CompareTag("Player"))
//        {
//            PlayerController player = other.GetComponent<PlayerController>();
//            if (player != null)
//            {
//                player.RemoveIceEffect();
//                PlayerController playerController = other.GetComponent<PlayerController>();
//                if (playerController != null)
//                {
//                    playerController.PlaySound(collectedClip);
//                }
//            }
//        }
//    }
//}
using UnityEngine;

public class IceFloor : MonoBehaviour
{
    public AudioClip iceStepSound;          // Drag your ice footstep clip here
    [SerializeField] private float slipFactor = 0.2f;
    private AudioSource audioSource;

    private void Start()
    {
        // Add an AudioSource dynamically (or you can add it manually in the Inspector)
        audioSource = gameObject.AddComponent<AudioSource>();
        audioSource.spatialBlend = 0;       // 2D sound (plays evenly across the whole scene)
        audioSource.playOnAwake = false;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            // Play the ice sound
            if (iceStepSound != null && audioSource != null)
            {
                audioSource.PlayOneShot(iceStepSound, 0.8f); // volume = 0.8
            }

            // Apply the ice physics effect
            PlayerController player = other.GetComponent<PlayerController>();
            if (player != null)
            {
                player.ApplyIceEffect(slipFactor);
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
                player.RemoveIceEffect();
            }
        }
    }
}