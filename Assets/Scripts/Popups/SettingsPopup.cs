using System.Collections.Generic;
using UnityEngine;

public class SettingsPopup : PopupBase
{
    [Header("Settings Data")]
    [SerializeField] private SettingsMenuProfile m_menuProfile;

    [Header("View References")]
    [SerializeField] private Transform m_rowsContainer;

    private List<SettingsToggle> m_activeToggles = new List<SettingsToggle>();

    protected override void Start()
    {
        base.Start();
        BuildMenu();
    }

    private void BuildMenu()
    {
        if (m_menuProfile == null || m_rowsContainer == null) return;

        for (int i = m_menuProfile.Rows.Count - 1; i >= 0;--i)
        {
            GameObject prefabToSpawn = m_menuProfile.Rows[i].Type == SettingsRowData.RowType.Toggle
                ? m_menuProfile.ToggleRowPrefab
                : m_menuProfile.ArrowRowPrefab;

            GameObject newRow = Instantiate(prefabToSpawn, m_rowsContainer);
            newRow.transform.SetAsFirstSibling();

            if (m_menuProfile.Rows[i].Type == SettingsRowData.RowType.Toggle)
            {
                if (newRow.TryGetComponent<SettingsToggle>(out var toggleScript))
                {
                    toggleScript.Initialise(m_menuProfile.Rows[i]);
                    m_activeToggles.Add(toggleScript);
                }
            }
            else
            {
                if(newRow.TryGetComponent<SettingsSimple>(out var settingScript))
                {
                    settingScript.Initialise(m_menuProfile.Rows[i]);
                }
            }
        }
    }
}