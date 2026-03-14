using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class SettingsToggle : MonoBehaviour, IPointerClickHandler
{
    [Header("UI References")]
    [SerializeField] private Image m_iconImage;
    [SerializeField] private LocalisedText m_localisedText;
    [SerializeField] private RectTransform m_handleRect;
    [SerializeField] private Image m_backgroundImage;

    [Header("Animation")]
    [SerializeField] private float m_offPosX = -25f;
    [SerializeField] private float m_onPosX = 25f;
    [SerializeField] private Color m_onColor = Color.green;
    [SerializeField] private Color m_offColor = Color.gray;

    private SettingsRowData m_data;
    private bool m_isOn;

    public void Initialise(SettingsRowData data)
    {
        m_data = data;

        if(m_iconImage != null)
        {
            m_iconImage.sprite = m_data.Icon;
        }

        if (m_localisedText != null)
        {
            m_localisedText.UpdateTextKey(m_data.LocalizationKey);
        }

        m_isOn = PlayerPrefs.GetInt(data.PlayerPrefsKey, data.DefaultToggleState ? 1 : 0) == 1;
        SetVisuals(m_isOn);
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        m_isOn = !m_isOn;
        PlayerPrefs.SetInt(m_data.PlayerPrefsKey, m_isOn ? 1 : 0);
        PlayerPrefs.Save();

        // Broadcast event so the Audio Manager knows to mute/unmute
        // eg. GameEvents.OnSettingChanged?.Invoke(m_prefsKey, m_isOn);

        StopAllCoroutines();
        StartCoroutine(AnimateToggle(m_isOn));
    }

    private IEnumerator AnimateToggle(bool turningOn)
    {
        float duration = 0.15f;
        float elapsed = 0f;

        Vector2 startPos = m_handleRect.anchoredPosition;
        Vector2 targetPos = new Vector2(turningOn ? m_onPosX : m_offPosX, 0);

        Color startColor = m_backgroundImage.color;
        Color targetColor = turningOn ? m_onColor : m_offColor;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / duration;

            m_handleRect.anchoredPosition = Vector2.Lerp(startPos, targetPos, t);
            m_backgroundImage.color = Color.Lerp(startColor, targetColor, t);

            yield return null;
        }
    }

    private void SetVisuals(bool isOn)
    {
        m_handleRect.anchoredPosition = new Vector2(isOn ? m_onPosX : m_offPosX, 0);
        m_backgroundImage.color = isOn ? m_onColor : m_offColor;
    }
}
