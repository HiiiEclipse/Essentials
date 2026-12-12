using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(Slider))]
public class ParkersSimpleSliderBehaviour : MonoBehaviour
{
    public ScriptableObject dataObj;

    [Tooltip("Only assign this on the HEALTH bar. When the value reaches 0, the Game Over menu shows.")]
    public GameOverMenu gameOverMenu;

    private Slider sliderObj;

    // Stops a leftover value of 0 from triggering game over while the scene is still loading
    private bool ready;

    private void Awake()
    {
        sliderObj = GetComponent<Slider>();
        UpdateWithFloatData();
    }

    private void Start()
    {
        ready = true;
    }

    public void UpdateWithFloatData()
    {
        float newValue;

        if (dataObj is SimpleFloatData simpleData)
        {
            newValue = simpleData.value;
        }
        else if (dataObj is FloatData floatData)
        {
            newValue = floatData.Value;
        }
        else
        {
            Debug.LogWarning(
                "Data Obj must be either SimpleFloatData or FloatData.",
                this
            );
            return;
        }

        sliderObj.value = newValue;

        if (newValue <= 0f)
        {
            Debug.LogWarning("YOU DIED");

            if (ready && gameOverMenu != null)
            {
                gameOverMenu.Show();
            }
        }
    }
}
