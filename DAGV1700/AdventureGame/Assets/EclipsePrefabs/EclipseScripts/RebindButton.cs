using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Put on a UI Button. Click it, then press a key to rebind the chosen action.
/// </summary>
[RequireComponent(typeof(Button))]
public class RebindButton : MonoBehaviour
{
    public PlayerAction action;
    [Tooltip("The text that shows the current key.")]
    public TMP_Text label;
    public string waitingText = "Press a key...";

    private bool waiting;

    // Static so your PauseMenu can ignore Esc while a rebind is in progress
    private static int listeningCount;
    private static int endedFrame = -1;

    /// <summary>True while any button is waiting for a key (and on the frame it stops).</summary>
    public static bool IsBusy => listeningCount > 0 || Time.frameCount == endedFrame;

    private void Awake()
    {
        GetComponent<Button>().onClick.AddListener(StartRebind);
    }

    private void OnEnable()
    {
        KeyBindings.OnChanged += Refresh;
        Refresh();
    }

    private void OnDisable()
    {
        KeyBindings.OnChanged -= Refresh;
        StopListening();
    }

    private void StartRebind()
    {
        if (waiting) return;

        waiting = true;
        listeningCount++;
        label.text = waitingText;
    }

    private void StopListening()
    {
        if (!waiting) return;

        waiting = false;
        listeningCount--;
        endedFrame = Time.frameCount;
    }

    private void Update()
    {
        if (!waiting) return;

        // Esc cancels
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            StopListening();
            Refresh();
            return;
        }

        foreach (KeyCode key in Enum.GetValues(typeof(KeyCode)))
        {
            // Only keyboard keys (mouse and joystick keys come after Mouse0)
            if (key == KeyCode.None || key >= KeyCode.Mouse0) continue;

            if (Input.GetKeyDown(key))
            {
                StopListening();
                KeyBindings.Set(action, key); // triggers Refresh on all buttons
                Refresh();
                return;
            }
        }
    }

    private void Refresh()
    {
        if (!waiting && label != null)
            label.text = KeyBindings.Get(action).ToString();
    }

    /// <summary>Hook a "Reset to Defaults" button's OnClick to this.</summary>
    public void ResetAllBindings()
    {
        KeyBindings.ResetAll();
    }
}
