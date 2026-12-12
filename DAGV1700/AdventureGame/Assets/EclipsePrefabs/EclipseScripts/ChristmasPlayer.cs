using UnityEngine;

public class ChristmasPlayer : MonoBehaviour
{
    public GameObject christmasHat;
    public GameObject christmasParticles;

    void Start()
    {
        Apply(PlayerPrefs.GetInt("ChristmasMode", 0) == 1);
    }

    void OnEnable()
    {
        // Updates live when toggled from the in-game settings
        ChristmasSettings.OnChristmasModeChanged += Apply;
    }

    void OnDisable()
    {
        ChristmasSettings.OnChristmasModeChanged -= Apply;
    }

    void Apply(bool christmasMode)
    {
        if (christmasHat != null)
            christmasHat.SetActive(christmasMode);

        if (christmasParticles != null)
        {
            christmasParticles.SetActive(christmasMode);

            if (christmasMode)
            {
                ParticleSystem[] particles =
                    christmasParticles.GetComponentsInChildren<ParticleSystem>(true);

                foreach (ParticleSystem particle in particles)
                {
                    particle.Play();
                }
            }
        }
    }
}
