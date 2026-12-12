using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// Put this on the player. Tracks frost buildup (0 to 1).
/// Buildup slows the player, and reaching 1 freezes them.
/// </summary>
public class FrostStatus : MonoBehaviour
{
    [Header("Freeze Triggers")]
    [Tooltip("Breeze hits needed to freeze from empty.")]
    public int hitsToFreeze = 4;
    [Tooltip("Seconds standing inside a breeze needed to freeze from empty.")]
    public float secondsToFreeze = 3f;

    [Header("Recovery")]
    [Tooltip("Seconds after the last exposure before frost starts wearing off.")]
    public float decayDelay = 1.5f;
    [Tooltip("Buildup lost per second while recovering (1 = full bar).")]
    public float decayPerSecond = 0.35f;

    [Header("Slow")]
    [Tooltip("Speed multiplier at maximum buildup, just before freezing.")]
    [Range(0.1f, 1f)]
    public float minSpeedMultiplier = 0.4f;

    [Header("Freeze")]
    public float freezeDuration = 2.5f;
    [Tooltip("Seconds of immunity after thawing so you can't be chain-frozen.")]
    public float immunityAfterThaw = 1.5f;

    [Header("Visuals")]
    public Color frostColor = new Color(0.6f, 0.85f, 1f);

    [Header("Events")]
    public UnityEvent onFreeze;
    public UnityEvent onThaw;

    public float Buildup { get; private set; }          // 0 to 1
    public bool IsFrozen { get; private set; }
    public float SpeedMultiplier =>
        IsFrozen ? 0f : Mathf.Lerp(1f, minSpeedMultiplier, Buildup);

    private float frozenTimer;
    private float immunityTimer;
    private float timeSinceExposure;
    private SpriteRenderer[] sprites;
    private Color[] originalColors;

    private void Awake()
    {
        sprites = GetComponentsInChildren<SpriteRenderer>();
        originalColors = new Color[sprites.Length];
        for (int i = 0; i < sprites.Length; i++)
            originalColors[i] = sprites[i].color;
    }

    private void Update()
    {
        float dt = Time.deltaTime;

        if (IsFrozen)
        {
            frozenTimer -= dt;
            if (frozenTimer <= 0f) Thaw();
        }
        else
        {
            if (immunityTimer > 0f) immunityTimer -= dt;

            timeSinceExposure += dt;
            if (timeSinceExposure > decayDelay && Buildup > 0f)
                Buildup = Mathf.Max(0f, Buildup - decayPerSecond * dt);
        }

        UpdateTint();
    }

    /// <summary>Called once each time a breeze touches the player.</summary>
    public void AddHit()
    {
        AddBuildup(1f / Mathf.Max(1, hitsToFreeze));
    }

    /// <summary>Called every frame the player stays inside a breeze.</summary>
    public void AddExposure(float deltaTime)
    {
        AddBuildup(deltaTime / Mathf.Max(0.01f, secondsToFreeze));
    }

    private void AddBuildup(float amount)
    {
        if (IsFrozen || immunityTimer > 0f) return;

        timeSinceExposure = 0f;
        Buildup = Mathf.Min(1f, Buildup + amount);

        if (Buildup >= 1f) Freeze();
    }

    private void Freeze()
    {
        IsFrozen = true;
        frozenTimer = freezeDuration;
        onFreeze?.Invoke();
    }

    private void Thaw()
    {
        IsFrozen = false;
        Buildup = 0f;
        immunityTimer = immunityAfterThaw;
        onThaw?.Invoke();
    }

    private void UpdateTint()
    {
        float t = IsFrozen ? 1f : Buildup;
        for (int i = 0; i < sprites.Length; i++)
        {
            if (sprites[i] == null) continue;
            sprites[i].color = Color.Lerp(originalColors[i], frostColor, t);
        }
    }
}
