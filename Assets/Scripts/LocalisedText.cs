using TMPro;
using UnityEngine;

[RequireComponent(typeof(TextMeshProUGUI))]
public class LocalisedText : MonoBehaviour
{
    [SerializeField] private string m_localisationKey;
    [SerializeField] private string m_fallbackText;

    private TextMeshProUGUI m_textComponent;

    private void Awake()
    {
        m_textComponent = GetComponent<TextMeshProUGUI>();
    }

    private void Start()
    {
        UpdateText();

        // Subscribe to event to update language
        // LocalizationManager.OnLanguageChanged += UpdateText;
    }

    public void UpdateText()
    {
        if (string.IsNullOrEmpty(m_localisationKey))
        {
            m_textComponent.text = m_fallbackText;
            return;
        }

        // Fetch the translated string from backend
        // eg. string translatedText = LocalizationManager.GetTranslation(m_localisationKey);

        //Always show fallback for now
        string translatedText = m_fallbackText;

        m_textComponent.text = translatedText;
    }

    public void UpdateTextKey(string key)
    {
        m_localisationKey = key;

        //Temporarily set fallback key same as loc key for display
        m_fallbackText = key;

        UpdateText();
    }

    public void UpdateTextWithFormat(params object[] args)
    {
        // string formatString = LocalizationManager.GetTranslation(m_localisationKey);
        string formatString = "Score: {0}";

        m_textComponent.text = string.Format(formatString, args);
    }

    private void OnDestroy()
    {
        // LocalizationManager.OnLanguageChanged -= UpdateText;
    }
}
