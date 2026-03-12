using System;
using System.Runtime.CompilerServices;
using UnityEngine;

public class BottomBarView: MonoBehaviour
{
    public event Action<string> ContentActivated;
    public event Action Closed;

    [SerializeField]
    private NavButton[] m_navButtons;

    void Start()
    {
        foreach (var button in m_navButtons)
        {
            button.OnNavButtonClicked += HandleButtonToggled;
        }
    }

    private void HandleButtonToggled(NavButton clickedButton)
    {
        if (clickedButton.IsLocked)
        {
            clickedButton.PlayLockedAnimation();
            return;
        }

        bool isAnyContentActive = false;

        foreach (var button in m_navButtons)
        {
            if (button == clickedButton)
            {
                bool isNowOn = !button.IsToggledOn;
                button.SetToggleState(isNowOn);

                if (isNowOn)
                {
                    isAnyContentActive = true;
                    ContentActivated?.Invoke(button.ContentID);
                }
                else
                {
                    button.SetToggleState(false);
                }
            }
        }

        if(!isAnyContentActive)
        {
            Closed?.Invoke();
        }
    }

    private void OnDestroy()
    {
        foreach(var button in m_navButtons)
        {
            button.OnNavButtonClicked -= HandleButtonToggled;
        }
    }
}
