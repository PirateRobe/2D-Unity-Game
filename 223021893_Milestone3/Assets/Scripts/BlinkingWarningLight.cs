using UnityEngine;

public class BlinkingWarningLight : MonoBehaviour
{
    public float onDuration = 0.5f;    // How long the light stays on
    public float offDuration = 0.5f;   // How long it stays off
    public AudioClip beepSound;        // Assign your beep clip here (optional)

    private Light warningLight;
    private AudioSource audioSource;

    void Start()
    {
        // Get the Light component (attached to the same GameObject)
        warningLight = GetComponent<Light>();
        // Get or add an AudioSource
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
            audioSource = gameObject.AddComponent<AudioSource>();

        // Start the blinking loop
        StartCoroutine(BlinkLoop());
    }

    System.Collections.IEnumerator BlinkLoop()
    {
        while (true)
        {
            // Turn light ON
            warningLight.enabled = true;
            // Play beep if we have a sound
            if (beepSound != null)
                audioSource.PlayOneShot(beepSound);

            yield return new WaitForSeconds(onDuration);

            // Turn light OFF
            warningLight.enabled = false;

            yield return new WaitForSeconds(offDuration);
        }
    }
}