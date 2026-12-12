using System;
using UnityEngine;

public enum PlayerAction
{
    MoveLeft,
    MoveRight,
    Jump,
    Dash
}

/// <summary>
/// Stores which key is bound to each action and saves it with PlayerPrefs.
/// Use KeyBindings.GetDown(PlayerAction.Dash) instead of Input.GetKeyDown(...).
/// </summary>
public static class KeyBindings
{
    private const string Prefix = "keybind_";

    // Same order as the PlayerAction enum
    private static readonly KeyCode[] defaults =
    {
        KeyCode.A,          // MoveLeft
        KeyCode.D,          // MoveRight
        KeyCode.Space,      // Jump
        KeyCode.LeftShift   // Dash
    };

    private static KeyCode[] current;

    /// <summary>Fires whenever any binding changes (UI listens to refresh its text).</summary>
    public static event Action OnChanged;

    private static void EnsureLoaded()
    {
        if (current != null) return;

        current = new KeyCode[defaults.Length];
        for (int i = 0; i < defaults.Length; i++)
        {
            current[i] = (KeyCode)PlayerPrefs.GetInt(
                Prefix + (PlayerAction)i, (int)defaults[i]);
        }
    }

    public static KeyCode Get(PlayerAction action)
    {
        EnsureLoaded();
        return current[(int)action];
    }

    /// <summary>
    /// Binds a key. If another action already uses that key, the two swap
    /// so no key is ever bound twice.
    /// </summary>
    public static void Set(PlayerAction action, KeyCode key)
    {
        EnsureLoaded();

        KeyCode oldKey = current[(int)action];

        for (int i = 0; i < current.Length; i++)
        {
            if (i != (int)action && current[i] == key)
            {
                current[i] = oldKey;
                PlayerPrefs.SetInt(Prefix + (PlayerAction)i, (int)oldKey);
            }
        }

        current[(int)action] = key;
        PlayerPrefs.SetInt(Prefix + action, (int)key);
        PlayerPrefs.Save();

        OnChanged?.Invoke();
    }

    public static void ResetAll()
    {
        EnsureLoaded();

        for (int i = 0; i < defaults.Length; i++)
        {
            current[i] = defaults[i];
            PlayerPrefs.SetInt(Prefix + (PlayerAction)i, (int)defaults[i]);
        }

        PlayerPrefs.Save();
        OnChanged?.Invoke();
    }

    public static bool GetDown(PlayerAction action) => Input.GetKeyDown(Get(action));
    public static bool GetUp(PlayerAction action) => Input.GetKeyUp(Get(action));
    public static bool Held(PlayerAction action) => Input.GetKey(Get(action));

    /// <summary>Replacement for Input.GetAxisRaw("Horizontal"): -1, 0 or 1.</summary>
    public static float Horizontal()
    {
        float x = 0f;
        if (Held(PlayerAction.MoveLeft)) x -= 1f;
        if (Held(PlayerAction.MoveRight)) x += 1f;
        return x;
    }
}
