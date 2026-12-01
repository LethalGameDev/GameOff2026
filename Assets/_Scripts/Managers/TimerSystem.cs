using System;
using TMPro;
using UnityEngine;

public class TimerSystem : MonoBehaviour
{
    public static event Action TimerExpired;
    public event Action<float> TimeChanged;

    public float RemainingTime { get; private set; }

    [SerializeField] private float startingTime;

    private bool isRunning = true;

    private void Start()
    {
        StartTimer(startingTime);
    }

    // Update is called once per frame
    void Update()
    {
        if (!isRunning)
            return;

        RemoveTime(Time.deltaTime);
    }

    public void StartTimer(float seconds)
    {
        RemainingTime = seconds;
        isRunning = true;

        TimeChanged?.Invoke(RemainingTime);
    }

    private void PauseTimer()
    {
        isRunning = false;
    }

    public void Resume()
    {
        if (RemainingTime > 0)
            isRunning = true;
    }


    private void RemoveTime(float amount)
    {
        RemainingTime = Mathf.Max(0f, RemainingTime - amount);
        TimeChanged?.Invoke(RemainingTime);

        if (RemainingTime <= 0f)
        {
            isRunning = false;
            TimerExpired?.Invoke();
        }
    }
}
