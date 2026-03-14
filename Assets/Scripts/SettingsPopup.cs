using UnityEngine;

public class SettingsPopup : PopupBase
{
    [Header("Settings Specifics")]
    [SerializeField] private SettingsToggle m_soundToggle;
    [SerializeField] private SettingsToggle m_musicToggle;
    [SerializeField] private SettingsToggle m_vibrationToggle;
    [SerializeField] private SettingsToggle m_notificationToggle;
    //Language Setting

    protected override void Start()
    {
        base.Start();

        m_soundToggle.Init();
        m_musicToggle.Init();
        m_vibrationToggle.Init();
        m_notificationToggle.Init();
        //Language setting init
    }

    protected override void OnPopupClosed()
    {
        base.OnPopupClosed();

        PlayerPrefs.Save();
        Debug.Log("Settings popup finished animating out. Saving data now.");
    }
}