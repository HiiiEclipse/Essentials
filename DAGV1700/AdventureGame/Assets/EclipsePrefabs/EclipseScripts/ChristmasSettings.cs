using System;
using UnityEngine;
using TMPro;

public class ChristmasSettings : MonoBehaviour
{
    public GameObject settingsPanel;
    public TMP_Text buttonText;

    [Tooltip("ON in the main menu (Christmas Mode starts OFF every launch). " +
             "OFF for the in-game settings so it keeps the saved choice.")]
    public bool resetOnStart = true;

    /// <summary>Fires whenever Christmas Mode is toggled (ChristmasPlayer listens to this).</summary>
    public static event Action<bool> OnChristmasModeChanged;

    private bool christmasMode;

    void Start()
    {
        if (resetOnStart)
        {
            PlayerPrefs.SetInt("ChristmasMode", 0);
        }

        LoadFromPrefs();
    }

    void OnEnable()
    {
        // Keeps the button text correct whenever the settings panel is reopened
        LoadFromPrefs();
    }

    void LoadFromPrefs()
    {
        christmasMode = PlayerPrefs.GetInt("ChristmasMode", 0) == 1;
        UpdateButtonText();
    }

    public void OpenSettings()
    {
        if (settingsPanel != null) settingsPanel.SetActive(true);
    }

    public void CloseSettings()
    {
        if (settingsPanel != null) settingsPanel.SetActive(false);
    }

    public void ToggleChristmasMode()
    {
        christmasMode = !christmasMode;

        PlayerPrefs.SetInt("ChristmasMode", christmasMode ? 1 : 0);
        PlayerPrefs.Save();

        UpdateButtonText();
        OnChristmasModeChanged?.Invoke(christmasMode);
    }

    void UpdateButtonText()
    {
        if (buttonText != null)
        {
            buttonText.text = christmasMode
                ? "Christmas Mode: ON"
                : "Christmas Mode: OFF";
        }
    }
}
