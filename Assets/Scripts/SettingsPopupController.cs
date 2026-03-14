using System;
using System.Collections;
using UnityEngine;

public class SettingsPopupController : MonoBehaviour
{
    public event Action OnClosed;

    [SerializeField] private RectTransform m_popupContainer;
    [SerializeField] private CanvasGroup m_canvasGroup;

    private void Start()
    {
        StartCoroutine(AnimateIn());
    }

    private IEnumerator AnimateIn()
    {
        float duration = 0.25f;
        float elapsed = 0f;

        m_popupContainer.localScale = Vector3.one * 0.7f;
        m_canvasGroup.alpha = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / duration;

            m_popupContainer.localScale = Vector3.LerpUnclamped(Vector3.one * 0.7f, Vector3.one, t); // Add ease curve here
            m_canvasGroup.alpha = Mathf.Lerp(0f, 1f, t);

            yield return null;
        }
    }
    public void ClosePopup()
    {
        OnClosed?.Invoke();
    }
}
