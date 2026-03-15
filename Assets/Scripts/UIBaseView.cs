using System;
using System.Collections;
using UnityEngine;

[RequireComponent(typeof(CanvasGroup))]
public abstract class UIBaseView : MonoBehaviour
{
    public event Action<UIBaseView> OnViewHidden;

    protected CanvasGroup m_canvasGroup;
    private Coroutine m_fadeCoroutine;

    protected virtual void Awake()
    {
        m_canvasGroup = GetComponent<CanvasGroup>();
        m_canvasGroup.alpha = 0f;
        m_canvasGroup.interactable = false;
        m_canvasGroup.blocksRaycasts = false;
    }

    public virtual void Show()
    {
        if (m_fadeCoroutine != null) StopCoroutine(m_fadeCoroutine);
        m_fadeCoroutine = StartCoroutine(Fade(1f, 0.25f, () =>
        {
            m_canvasGroup.interactable = true;
            m_canvasGroup.blocksRaycasts = true;
        }));
    }

    public virtual void Hide()
    {
        m_canvasGroup.interactable = false;
        m_canvasGroup.blocksRaycasts = false;

        if (m_fadeCoroutine != null) StopCoroutine(m_fadeCoroutine);
        m_fadeCoroutine = StartCoroutine(Fade(0f, 0.2f, () =>
        {
            OnViewHidden?.Invoke(this);
        }));
    }

    private IEnumerator Fade(float targetAlpha, float duration, Action onComplete)
    {
        float startAlpha = m_canvasGroup.alpha;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            m_canvasGroup.alpha = Mathf.Lerp(startAlpha, targetAlpha, elapsed / duration);
            yield return null;
        }

        m_canvasGroup.alpha = targetAlpha;
        onComplete?.Invoke();
    }
}