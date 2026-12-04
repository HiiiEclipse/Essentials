using UnityEngine;
using TMPro;

public class SpeedrunTimer : MonoBehaviour
{
    private TMP_Text timerText;
    private float elapsedTime = 0f;

    void Start()
    {
        timerText = FindFirstObjectByType<TMP_Text>();

        if (timerText == null)
        {
            Debug.LogError("Couldn't find any TextMeshPro text in the scene!");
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