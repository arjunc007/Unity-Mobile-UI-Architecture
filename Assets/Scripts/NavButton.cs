using DG.Tweening;
using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class NavButton : MonoBehaviour, IPointerClickHandler
{
    [Header("Button Configuration")]
    [SerializeField] private string m_contentID;
    [SerializeField] private bool m_isLocked;
    [SerializeField] private float m_animationDuration = 0.25f;
    [SerializeField] private AnimationCurve m_easeCurve = AnimationCurve.EaseInOut(0, 0, 1, 1);

    [Header("UI References")]
    [SerializeField] private RectTransform m_containerRect;
    [SerializeField] private Image m_highlightBG;
    [SerializeField] private TextMeshProUGUI m_labelText;

    [Header("Animation Target Values")]
    [SerializeField] private LayoutElement m_layoutElement;
    [SerializeField] private float m_targetFlexibleWidth = 2.5f;
    [SerializeField] private float m_startFlexibleWidth = 1f;
    [SerializeField] private float m_targetBGExtension = 25f;
    [SerializeField] private float m_targetY = 50.0f;
    [SerializeField] private float m_targetScale = 1.2f;

    public string ContentID => m_contentID;
    public bool IsLocked => m_isLocked;
    public bool IsToggledOn { get; private set; }
    public event Action<NavButton> OnNavButtonClicked;

    private Coroutine m_toggleCoroutine;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if(m_highlightBG != null)
        {
            m_highlightBG.canvasRenderer.SetAlpha(0f);
        }

        if(m_labelText != null)
        {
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
        Debug.Log($"[{m_contentID}] is LOCKED - Playing shake animation");
    }

    private IEnumerator AnimateButton(bool turnOn)
    {
        //Start values
        float startY = m_containerRect.anchoredPosition.y;
        float startScale = m_containerRect.localScale.x;
        float startAlpha = m_highlightBG.canvasRenderer.GetAlpha();
        float startFlexWidth = m_layoutElement.flexibleWidth;
        float startBgTop = m_highlightBG.rectTransform.offsetMax.y;

        //Target values
        float targetY = turnOn ? m_targetY : 0f;
        float targetScale = turnOn ? m_targetScale : 1f;
        float targetAlpha = turnOn ? 1f : 0f;
        float targetFlexWidth = turnOn ? m_targetFlexibleWidth : m_startFlexibleWidth;
        float targetBgTop = turnOn ? m_targetBGExtension : 0f;

        float elapsedTime = 0f;

        while (elapsedTime < m_animationDuration)
        {
            elapsedTime += Time.deltaTime;
            float t = elapsedTime / m_animationDuration;
            float ease = m_easeCurve.Evaluate(t);

            m_layoutElement.flexibleWidth = Mathf.LerpUnclamped(startFlexWidth, targetFlexWidth, ease);

            float newAlpha = Mathf.Lerp(startAlpha, targetAlpha, Mathf.Clamp01(ease));
            m_highlightBG.canvasRenderer.SetAlpha(newAlpha);
            m_labelText.canvasRenderer.SetAlpha(newAlpha);

            float newTopEdge = Mathf.LerpUnclamped(startBgTop, targetBgTop, ease);
            m_highlightBG.rectTransform.offsetMax = new Vector2(m_highlightBG.rectTransform.offsetMax.x, newTopEdge);

            float newY = Mathf.LerpUnclamped(startY, targetY, ease);
            m_containerRect.anchoredPosition = new Vector2(0, newY);

            float newScale = Mathf.Lerp(startScale, targetScale, ease);
            //m_highlightBG.rectTransform.localScale = new Vector3(newScale, newScale, 1f);

            yield return null;
        }

        m_layoutElement.flexibleWidth = targetFlexWidth;
        m_containerRect.anchoredPosition = new Vector2(0, targetY);
        m_highlightBG.rectTransform.localScale = new Vector3(targetScale, targetScale, 1f);
        m_highlightBG.canvasRenderer.SetAlpha(targetAlpha);
        m_labelText.canvasRenderer.SetAlpha(targetAlpha);
        m_highlightBG.rectTransform.offsetMax = new Vector2(m_highlightBG.rectTransform.offsetMax.x, targetBgTop);
    }
}
