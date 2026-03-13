using DG.Tweening;
using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class NavButtonView : MonoBehaviour, IPointerClickHandler
{
    [Header("Button Configuration")]
    [SerializeField] private NavButtonData m_buttonData;
    [SerializeField] private GlobalUIConfig m_globalConfig;
    [SerializeField] private bool m_isLocked;

    [Header("UI References")]
    [SerializeField] private RectTransform m_containerRect;
    [SerializeField] private Image m_highlightBG;
    [SerializeField] private Image m_iconImage;
    [SerializeField] private TextMeshProUGUI m_labelText;

    [Header("Animation Target Values")]
    [SerializeField] private NavAnimationProfile m_animProfile;
    [SerializeField] private LayoutElement m_layoutElement;
    [SerializeField] private float m_startFlexibleWidth = 1f;

    [Header("Animator Hooks")]
    public UnityEvent OnToggleOnStart;
    public UnityEvent OnToggleOffStart;
    public UnityEvent OnAnimationComplete;

    public string ContentID => m_buttonData.ContentID;
    public bool IsLocked => m_isLocked;
    public bool IsToggledOn { get; private set; }
    public event Action<NavButtonView> OnNavButtonClicked;

    private Coroutine m_toggleCoroutine;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        gameObject.name = $"Btn_Nav_{m_buttonData.ContentID}";

        m_iconImage.sprite = m_isLocked ? m_globalConfig.PadlockIcon : m_buttonData.ContentIcon != null ? m_buttonData.ContentIcon : m_globalConfig.DefaultIcon;

        if(m_highlightBG != null)
        {
            m_highlightBG.canvasRenderer.SetAlpha(0f);
        }

        if(m_labelText != null)
        {
            m_labelText.text = m_buttonData.LabelID;
            m_labelText.canvasRenderer.SetAlpha(0f);
        }
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        OnNavButtonClicked?.Invoke(this);
    }

    public void SetToggleState(bool isOn)
    {
        if (IsToggledOn == isOn) return;

        IsToggledOn = isOn;

        if(m_toggleCoroutine != null)
        {
            StopCoroutine(m_toggleCoroutine);
        }

        m_toggleCoroutine = StartCoroutine(AnimateButton(isOn));
    }

    public void PlayLockedAnimation()
    {
        m_containerRect.DOShakeRotation(0.3f, 15f);
    }

    private IEnumerator AnimateButton(bool turnOn)
    {
        if(turnOn)
        {
            OnToggleOnStart?.Invoke();
        }
        else
        {
            OnToggleOffStart?.Invoke();
        }

        //Start values
        float startY = m_containerRect.anchoredPosition.y;
        float startAlpha = m_highlightBG.canvasRenderer.GetAlpha();
        float startFlexWidth = m_layoutElement.flexibleWidth;
        float startBgTop = m_highlightBG.rectTransform.offsetMax.y;

        //Target values
        float targetY = turnOn ? m_animProfile.TargetPosY : 0f;
        float targetAlpha = turnOn ? 1f : 0f;
        float targetFlexWidth = turnOn ? m_animProfile.TargetFlexibleWidth : m_startFlexibleWidth;
        float targetBgTop = turnOn ? m_animProfile.TargetBGExtension : 0f;

        float elapsedTime = 0f;

        while (elapsedTime < m_animProfile.Duration)
        {
            elapsedTime += Time.deltaTime;
            float t = elapsedTime / m_animProfile.Duration;
            float ease = m_animProfile.EaseCurve.Evaluate(t);

            m_layoutElement.flexibleWidth = Mathf.LerpUnclamped(startFlexWidth, targetFlexWidth, ease);

            float newAlpha = Mathf.Lerp(startAlpha, targetAlpha, Mathf.Clamp01(ease));
            m_highlightBG.canvasRenderer.SetAlpha(newAlpha);
            m_labelText.canvasRenderer.SetAlpha(newAlpha);

            float newTopEdge = Mathf.LerpUnclamped(startBgTop, targetBgTop, ease);
            m_highlightBG.rectTransform.offsetMax = new Vector2(m_highlightBG.rectTransform.offsetMax.x, newTopEdge);

            float newY = Mathf.LerpUnclamped(startY, targetY, ease);
            m_containerRect.anchoredPosition = new Vector2(0, newY);

            yield return null;
        }

        m_layoutElement.flexibleWidth = targetFlexWidth;
        m_containerRect.anchoredPosition = new Vector2(0, targetY);
        m_highlightBG.canvasRenderer.SetAlpha(targetAlpha);
        m_labelText.canvasRenderer.SetAlpha(targetAlpha);
        m_highlightBG.rectTransform.offsetMax = new Vector2(m_highlightBG.rectTransform.offsetMax.x, targetBgTop);

        OnAnimationComplete?.Invoke();
    }
}
