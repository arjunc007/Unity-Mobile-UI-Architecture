using System.Collections.Generic;
using UnityEngine;

public class PopupManager : MonoBehaviour
{
    [Header("Dependencies")]
    [SerializeField] private GameObject m_settingsPopupPrefab;
    [SerializeField] private Transform m_popupContainer;
    [SerializeField] private MobileBlurManager m_blurManager;

    private Stack<PopupBase> m_activePopups = new Stack<PopupBase>();

    private RenderTexture m_blurSnapshot;

    private void OnEnable() => UIEvents.OnSettingsRequested += OpenSettings;
    private void OnDisable() => UIEvents.OnSettingsRequested -= OpenSettings;

    private void OpenSettings()
    {
        ShowPopup(m_settingsPopupPrefab);
    }

    public void ShowPopup(GameObject popupPrefab)
    {
        if (m_activePopups.Count == 0)
        {
            m_blurSnapshot = m_blurManager.CreateBlurredSnapshot();
        }

        GameObject popupObj = Instantiate(popupPrefab, m_popupContainer);
        PopupBase popupBase = popupObj.GetComponent<PopupBase>();

        popupBase.Initialize(m_blurSnapshot);

        popupBase.OnClosed += HandlePopupClosed;
        m_activePopups.Push(popupBase);
    }

    private void HandlePopupClosed(PopupBase closedPopup)
    {
        closedPopup.OnClosed -= HandlePopupClosed;

        if (m_activePopups.Count > 0 && m_activePopups.Peek() == closedPopup)
        {
            m_activePopups.Pop();
        }

        // Can instead use a pool of popups to activate/deactivate
        Destroy(closedPopup.gameObject);

        if (m_activePopups.Count == 0 && m_blurSnapshot != null)
        {
            m_blurManager.ReleaseSnapshot(m_blurSnapshot);
            m_blurSnapshot = null;
        }
    }
}