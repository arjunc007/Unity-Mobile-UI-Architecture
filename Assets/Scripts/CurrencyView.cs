using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CurrencyView : MonoBehaviour
{
    [SerializeField]
    private CurrencyDisplayData m_data;

    [Header("View References")]
    [SerializeField] private Image m_iconImage;
    [SerializeField] private TextMeshProUGUI m_pillLabel;
    [SerializeField] private TextMeshProUGUI m_overlayValue;
    [SerializeField] private GameObject m_badgeObject;

    [SerializeField] private RectTransform m_textRect;

    const string LABEL_FULL = "Full";

    void Start()
    {
        InitialiseView();
    }

    private void InitialiseView()
    {
        if (m_data == null) return;

        m_iconImage.sprite = m_data.MainIcon;
        m_badgeObject.SetActive(m_data.ShowAdd);

        if (m_data.Type != CurrencyType.Hearts)
        {
            m_overlayValue.canvasRenderer.SetAlpha(0f);
        }

        int initialValue = m_data.Value;
        UpdateText(initialValue);
    }

    private void UpdateText(int amount)
    {
        if (m_data.Type == CurrencyType.Hearts)
        {
            if (amount >= 5)
            {
                m_pillLabel.text = LABEL_FULL;
            }
            m_overlayValue.text = amount.ToString();
        }
        else
        {
            m_pillLabel.text = amount.ToString("N0");
        }
    }
}
