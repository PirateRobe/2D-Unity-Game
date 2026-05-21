using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private TextMeshProUGUI coinText;
    [SerializeField] private GameObject gameOverPanel;   // Panel containing Reset button

    [Header("Player Stats")]
    public int coins = 0;

    [Header("Audio")]
    public AudioClip gameOverSound;
    public AudioSource backgroundMusic;   // Drag your background music AudioSource here

    [Header("Win Settings")]
    [SerializeField] private GameObject winPanel;          // UI panel to show when player wins
    [SerializeField] private AudioClip winSound;

    private void Start()
    {
        // Hide Game Over panel at start
        if (gameOverPanel != null)
            gameOverPanel.SetActive(false);
        if (winPanel != null)
            winPanel.SetActive(false);

        // Update coin display
        UpdateCoinUI();
    }

    // Called when a coin is picked up
    public void AddCoin()
    {
        coins++;
        UpdateCoinUI();
    }

    private void UpdateCoinUI()
    {
        if (coinText != null)
            coinText.text = "Coins: " + coins;
    }

    // Called when player dies (via Health.onDeath UnityEvent)
    //public void ShowGameOver()
    //{
    //    if (gameOverPanel != null)
    //        gameOverPanel.SetActive(true);

    //    // Freeze the game
    //    Time.timeScale = 0f;
    //}
    public void ShowGameOver()
    {
        // Play Game Over sound (ignores Time.timeScale = 0)
        if (gameOverSound != null)
        {
            GameObject tempGO = new GameObject("GameOverAudio");
            AudioSource tempSource = tempGO.AddComponent<AudioSource>();
            tempSource.clip = gameOverSound;
            tempSource.Play();
            Destroy(tempGO, gameOverSound.length);
        }

        // Pause background music
        if (backgroundMusic != null)
            backgroundMusic.Pause();

        // Show UI panel
        if (gameOverPanel != null)
            gameOverPanel.SetActive(true);

        // Freeze game time
        Time.timeScale = 0f;
    }

    // Called by the Reset button's OnClick event
    public void ResetLevel()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void ShowWinPanel()
    {
        // Play win sound (using temporary AudioSource so it plays even with timeScale = 0)
        if (winSound != null)
        {
            GameObject tempGO = new GameObject("WinAudio");
            AudioSource tempSource = tempGO.AddComponent<AudioSource>();
            tempSource.clip = winSound;
            tempSource.Play();
            Destroy(tempGO, winSound.length);
        }

        // Pause background music
        if (backgroundMusic != null)
            backgroundMusic.Pause();

        // Show win UI
        if (winPanel != null)
            winPanel.SetActive(true);

        // Freeze game time
        Time.timeScale = 0f;
    }

    // Optional: Load next level or restart
    public void NextLevel()
    {
        Time.timeScale = 1f;
        int nextSceneIndex = SceneManager.GetActiveScene().buildIndex + 1;
        if (nextSceneIndex < SceneManager.sceneCountInBuildSettings)
            SceneManager.LoadScene(nextSceneIndex);
        else
            Debug.Log("No more levels! Game completed.");
    }
    // Optional: Quit to main menu (if you have one)
    //public void LoadMainMenu()
    //{
    //    Time.timeScale = 1f;
    //    SceneManager.LoadScene("MainMenu");   // Change to your menu scene name
    //}
}