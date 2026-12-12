using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Put on a portal or chest that has a trigger collider.
/// When the player touches it, the game loads the main menu.
/// </summary>
public class ReturnToMainMenu : MonoBehaviour
{
    [Tooltip("Exact name of your main menu scene (must be in File > Build Profiles / Build Settings).")]
    public string mainMenuSceneName = "MainMenu";

    [Tooltip("Tag on your player object.")]
    public string playerTag = "Player";

    [Tooltip("Turn off if you'd rather call GoToMainMenu() from one of your own events.")]
    public bool triggerOnTouch = true;

    private void OnTriggerEnter(Collider other)
    {
        if (!triggerOnTouch) return;

        if (other.CompareTag(playerTag))
        {
            GoToMainMenu();
        }
    }

    public void GoToMainMenu()
    {
        Time.timeScale = 1f; // in case the game was paused
        SceneManager.LoadScene(mainMenuSceneName);
    }
}
