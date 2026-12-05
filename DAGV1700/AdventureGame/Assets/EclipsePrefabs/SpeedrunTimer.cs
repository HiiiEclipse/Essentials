
using UnityEngine;
using TMPro;

public class SpeedrunTimer : MonoBehaviour
{
    [SerializeField] private TMP_Text timerText;

    private float elapsedTime = 0f;

    void Start()
    {
        if (timerText == null)
        {
            Debug.LogError("Timer Text has not been assigned!");
            enabled = false;
            return;
        }

        elapsedTime = 0f;
        timerText.text = "00:00.000";
    }

    void Update()
    {
        elapsedTime += Time.unscaledDeltaTime;

        int minutes = Mathf.FloorToInt(elapsedTime / 60);
        int seconds = Mathf.FloorToInt(elapsedTime % 60);
        int milliseconds = Mathf.FloorToInt((elapsedTime * 1000) % 1000);

        timerText.text = string.Format(
            "{0:00}:{1:00}.{2:000}",
            minutes, seconds, milliseconds
        );
    }
}

//AI ASSISTED
