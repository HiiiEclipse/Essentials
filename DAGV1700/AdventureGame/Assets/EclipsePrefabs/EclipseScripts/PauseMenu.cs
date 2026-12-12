using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseMenu : MonoBehaviour
{
    [Tooltip("The panel that holds the Resume / Retry / Settings / Quit buttons.")]
    public GameObject pausePanel;

    [Tooltip("The settings panel with the keybind buttons.")]
    public GameObject settingsPanel;

    private bool isPaused;

    private void Start()
    {
        // Make sure the game always starts unpaused (e.g. after Retry)
        Time.timeScale = 1f;
        isPaused = false;

        if (pausePanel != null)
        {
            pausePanel.SetActive(false);
        }

        if (settingsPanel != null)
        {
            settingsPanel.SetActive(false);
        }
    }

    private void Update()
    {
        // No pause panel assigned (e.g. in the main menu): nothing to pause
        if (pausePanel == null) return;

        if (Input.GetKeyDown(KeyCode.Escape))
        {
            // Esc is used to cancel a key rebind, so don't pause/resume then
            if (RebindButton.IsBusy) return;

            if (settingsPanel != null && settingsPanel.activeSelf)
            {
                // Esc inside settings goes back to the pause menu
                CloseSettings();
            }
            else if (isPaused)
            {
                Resume();
            }
            else
            {
                Pause();
            }
        }
    }

    public void Pause()
    {
        isPaused = true;
        pausePanel.SetActive(true);
        Time.timeScale = 0f; // freezes everything that uses Time.deltaTime
    }

    // Hook this to the Resume button
    public void Resume()
    {
        isPaused = false;

        if (settingsPanel != null)
        {
            settingsPanel.SetActive(false);
        }

        pausePanel.SetActive(false);
        Time.timeScale = 1f;
    }

    // Hook this to the Retry button
    public void Retry()
    {
        Time.timeScale = 1f; // must unpause before reloading
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    // Hook this to the Settings button
    public void OpenSettings()
    {
        if (settingsPanel != null)
        {
            settingsPanel.SetActive(true);
        }
    }

    // Hook this to the Back button inside the settings panel
    public void CloseSettings()
    {
        if (settingsPanel != null)
        {
            settingsPanel.SetActive(false);
        }
    }

    // Hook this to the Quit button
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
