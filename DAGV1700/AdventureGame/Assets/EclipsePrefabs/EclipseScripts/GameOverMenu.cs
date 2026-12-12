using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOverMenu : MonoBehaviour
{
    [Tooltip("The Game Over panel with only Retry and Quit buttons.")]
    public GameObject gameOverPanel;

    /// <summary>True once the player has died. PauseMenu checks this so Esc does nothing.</summary>
    public static bool IsGameOver { get; private set; }

    private void Start()
    {
        IsGameOver = false;

        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(false);
        }
    }

    /// <summary>Call this when the player dies.</summary>
    public void Show()
    {
        if (IsGameOver) return;

        IsGameOver = true;
        gameOverPanel.SetActive(true);
        Time.timeScale = 0f; // freeze the game behind the menu
    }

    /// <summary>Handy for health events: shows the menu if health is 0 or below.</summary>
    public void ShowIfDead(float currentHealth)
    {
        if (currentHealth <= 0f)
        {
            Show();
        }
    }

    // Hook to the Retry button
    public void Retry()
    {
        Time.timeScale = 1f; // must unpause before reloading
        IsGameOver = false;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    // Hook to the Quit button
    public void Quit()
    {
        Time.timeScale = 1f;

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
