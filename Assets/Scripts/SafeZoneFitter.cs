using UnityEngine;
using UnityEngine.EventSystems;

/// <summary>
/// Fit UI to safe zone of display to accomodate notches, etc.
/// </summary>
[RequireComponent (typeof(RectTransform))]
public class SafeZoneFitter : UIBehaviour
{
    private RectTransform m_rectTransform;
    private Rect m_safeZone = Rect.zero;

    protected override void Awake()
    {
        base.Awake();
        m_rectTransform = GetComponent<RectTransform>();
        ApplySafeZone();
    }

    protected override void OnRectTransformDimensionsChange()
    {
        base.OnRectTransformDimensionsChange();

        if(m_rectTransform != null)
        {
            ApplySafeZone();
        }
    }

    private void ApplySafeZone()
    {
        m_safeZone = Screen.safeArea;

        Vector2 anchorMin = m_safeZone.position;
        Vector2 anchorMax = m_safeZone.position + m_safeZone.size;

        anchorMin.x /= Screen.width;
        anchorMin.y /= Screen.height;
        anchorMax.x /= Screen.width;
        anchorMax.y /= Screen.height;

        m_rectTransform.anchorMin = anchorMin;
        m_rectTransform.anchorMax = anchorMax;
    }
}
