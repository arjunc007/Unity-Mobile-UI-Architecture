using UnityEngine;
using UnityEngine.UI;

public class SettingsSimple : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private Image m_iconImage;
    [SerializeField] private LocalisedText m_localisedText;
    [SerializeField] private Button m_button;

    SettingsRowData m_data;

   public void Initialise(SettingsRowData data)
    {
        m_data = data;

        if (m_iconImage != null)
        {
            m_iconImage.sprite = m_data.Icon;
        }

        if (m_localisedText != null)
        {
            m_localisedText.UpdateTextKey(m_data.LocalizationKey);
        }

        //Add action on button click
        //m_button.onClick.AddListener();
    }
}
