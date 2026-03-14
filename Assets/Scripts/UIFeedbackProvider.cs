using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;

public class UIFeedbackProvider : MonoBehaviour,
    IPointerDownHandler, IPointerUpHandler,
    IPointerEnterHandler, IPointerExitHandler
{
    [Header("Target")]
    [Tooltip("The transform to scale. If left null, uses this object's transform.")]
    [SerializeField] private Transform m_targetTransform;

    [Header("Feedback Settings")]
    [SerializeField] private float m_pressedScale = 0.9f;
    [SerializeField] private float m_hoverScale = 1.05f;
    [SerializeField] private float m_animationDuration = 0.1f;
    [SerializeField] private AnimationCurve m_easeCurve = AnimationCurve.EaseInOut(0, 0, 1, 1);

    private Vector3 m_originalScale;
    private Coroutine m_scaleCoroutine;
    private bool m_isPressed = false;
    private bool m_isHovered = false;

    private void Awake()
    {
        if (m_targetTransform == null) m_targetTransform = transform;
        m_originalScale = m_targetTransform.localScale;
    }

    private void OnDisable()
    {
        if (m_targetTransform != null)
        {
            m_targetTransform.localScale = m_originalScale;
        }
        m_isPressed = false;
        m_isHovered = false;
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        m_isHovered = true;
        if (!m_isPressed) AnimateToScale(m_originalScale * m_hoverScale);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        m_isHovered = false;
        if (!m_isPressed) AnimateToScale(m_originalScale);
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        m_isPressed = true;
        AnimateToScale(m_originalScale * m_pressedScale);
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        m_isPressed = false;

        float target = m_isHovered ? m_hoverScale : 1f;
        AnimateToScale(m_originalScale * target);
    }

    private void AnimateToScale(Vector3 targetScale)
    {
        if (!gameObject.activeInHierarchy) return;

        if (m_scaleCoroutine != null) StopCoroutine(m_scaleCoroutine);
        m_scaleCoroutine = StartCoroutine(ScaleRoutine(targetScale));
    }

    private IEnumerator ScaleRoutine(Vector3 targetScale)
    {
        float elapsed = 0f;
        Vector3 startScale = m_targetTransform.localScale;

        while (elapsed < m_animationDuration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / m_animationDuration;

            m_targetTransform.localScale = Vector3.LerpUnclamped(startScale, targetScale, m_easeCurve.Evaluate(t));

            yield return null;
        }

        m_targetTransform.localScale = targetScale;
    }
}