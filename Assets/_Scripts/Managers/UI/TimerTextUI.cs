using TMPro;
using UnityEngine;

public class TimerTextUI : MonoBehaviour
{
    [SerializeField] private TimerSystem timerSystem;

    [SerializeField] TextMeshPro timerText;


    private void OnEnable()
    {
        timerSystem.TimeChanged += UpdateTimer;
    }

    private void OnDisable()
    {
        timerSystem.TimeChanged -= UpdateTimer;
    }

    private void UpdateTimer(float time)
    {
        int totalSeconds = Mathf.CeilToInt(time);
        int minutes = totalSeconds / 60;
        int seconds = totalSeconds % 60;

        timerText.text = $"Time Left: {minutes:00}:{seconds:00}";
    }
}
