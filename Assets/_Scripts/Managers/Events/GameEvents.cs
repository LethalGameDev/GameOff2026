using System;

public static class GameEvents
{
    public static event Action<bool> OnGameplayEnabled;

    public static void SetGameplayEnabled(bool enabled)
    {
        OnGameplayEnabled?.Invoke(enabled);
    }
}