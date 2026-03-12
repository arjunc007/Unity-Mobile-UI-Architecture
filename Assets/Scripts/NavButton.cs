using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class NavButton : MonoBehaviour, IPointerClickHandler
{
    [Header("Button Configuration")]
    [SerializeField] private string m_contentID;
    [SerializeField] private bool m_isLocked;

    [Header("UI References")]
    [SerializeField] RectTransform m_iconRect;
    [SerializeField] Image m_activeImage;

    public string ContentID => m_contentID;
    public bool IsLocked => m_isLocked;
    public bool IsToggledOn { get; private set; }

    public event Action<NavButton> OnNavButtonClicked;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //TODO: Initialise button images
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        OnNavButtonClicked?.Invoke(this);
    }

    public void SetToggleState(bool isOn)
    {
        if (IsToggledOn == isOn) return;

        IsToggledOn = isOn;

        if(isOn)
        {
            Debug.Log($"[{m_contentID}] toggled ON - Popping up icon and fading in glow");
        }
        else
        {
            Debug.Log($"[{m_contentID}] toggled OFF - Settling icon and fading out glow"); 
        }
    }

    public void PlayLockedAnimation()
    {
        Debug.Log($"[{m_contentID}] is LOCKED - Playing shake animation");
    }
}
