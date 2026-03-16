using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class AdButtonView : MonoBehaviour, IPointerClickHandler
{
    [Header("UI References")]
    [SerializeField] private Image m_rewardIcon;
    [SerializeField] private TextMeshProUGUI m_rewardValueText;

    [SerializeField]
    private CurrencyDisplayData m_data;

    public void SetAdRewardData()
    {
        if(m_rewardIcon != null)
        {
            m_rewardIcon.sprite = m_data.MainIcon;
        }

        if(m_rewardValueText != null)
        {
            //Get Reward value from service, using dummy data for now
            int rewardValue = m_data.Value;
            m_rewardValueText.text = $"+{rewardValue}";
        }
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        //Invoke Ad
    }
}
