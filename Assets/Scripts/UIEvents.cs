using System;

public static class UIEvents
{
    public static event Action OnSettingsRequested;

    public static void TriggerSettingsRequested()
    {
        OnSettingsRequested?.Invoke(); 
    }
}
