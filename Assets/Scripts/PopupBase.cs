using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(CanvasGroup))]
public class PopupBase : MonoBehaviour
{
    public event Action<PopupBase> OnClosed;

    [Header("Modular Background Overlays")]
    [SerializeField] protected Button m_modalBlocker;
    [SerializeField] protected RawImage m_blurRawImage;
    [SerializeField] protected Image m_darkTintImage;

    [Header("Popup Container")]
    [SerializeField] protected RectTransform m_container;
    [SerializeField] protected Button m_closeButton;

    [Header("Animation Settings")]
    [SerializeField] private float m_animDuration = 0.25f;
    [SerializeField] private AnimationCurve m_openCurve = AnimationCurve.EaseInOut(0, 0, 1, 1);

    [SerializeField][Range(0f, 1f)] private float m_maxTintAlpha = 0.6f; // Allows designers to tweak darkness

    protected CanvasGroup m_canvasGroup;
    private Coroutine m_currentAnimCoroutine;

    protected virtual void Awake()
    {
        m_canvasGroup = GetComponent<CanvasGroup>();

        if (m_modalBlocker != null) m_modalBlocker.onClick.AddListener(Close);
        if (m_closeButton != null) m_closeButton.onClick.AddListener(Close);
    }

    // New Initialization method called by the Manager BEFORE Start()
    public virtual void Initialize(RenderTexture blurTexture)
    {
        if (m_blurRawImage != null && blurTexture != null)
        {
            m_blurRawImage.texture = blurTexture;
        }
    }

    protected virtual void Start()
    {
        Open();
    }

    public void Open()
    {
        if (m_currentAnimCoroutine != null) StopCoroutine(m_currentAnimCoroutine);
        m_currentAnimCoroutine = StartCoroutine(AnimateIn());

        OnPopupOpened();
    }

    public void Close()
    {
        if (m_modalBlocker != null) m_modalBlocker.interactable = false;
        if (m_closeButton != null) m_closeButton.interactable = false;

        if (m_currentAnimCoroutine != null) StopCoroutine(m_currentAnimCoroutine);
        m_currentAnimCoroutine = StartCoroutine(AnimateOut());
    }

    protected virtual void OnPopupOpened() { }

    protected virtual void OnPopupClosed() { }

    private IEnumerator AnimateIn()
    {
        float elapsed = 0f;
        m_container.localScale = Vector3.one * 0.7f;

        SetOverlayAlpha(0f, 0f);

        while (elapsed < m_animDuration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / m_animDuration;

            float curveT = m_openCurve.Evaluate(t);
            m_container.localScale = Vector3.LerpUnclamped(Vector3.one * 0.7f, Vector3.one, curveT);

            SetOverlayAlpha(t, Mathf.Lerp(0f, m_maxTintAlpha, t));

            yield return null;
        }

        m_container.localScale = Vector3.one;
        SetOverlayAlpha(1f, m_maxTintAlpha);
    }

    private IEnumerator AnimateOut()
    {
        float elapsed = 0f;
        Vector3 startScale = m_container.localScale;
        float startTintAlpha = m_darkTintImage != null ? m_darkTintImage.color.a : m_maxTintAlpha;

        while (elapsed < m_animDuration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / m_animDuration;

            m_container.localScale = Vector3.LerpUnclamped(startScale, Vector3.one * 0.7f, t);

            SetOverlayAlpha(1f - t, Mathf.Lerp(startTintAlpha, 0f, t));

            yield return null;
        }

        OnPopupClosed();
        OnClosed?.Invoke(this);
    }

    private void SetOverlayAlpha(float blurAlpha, float tintAlpha)
    {
        if (m_blurRawImage != null) m_blurRawImage.canvasRenderer.SetAlpha(blurAlpha);

        if (m_darkTintImage != null)
        {
            Color c = m_darkTintImage.color;
            c.a = tintAlpha;
            m_darkTintImage.color = c;
        }
    }
}