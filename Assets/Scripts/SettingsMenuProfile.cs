using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class SettingsRowData
{
    public enum RowType { Toggle, NavigationArrow }

    public RowType Type;
    public string LocalizationKey;
    public string PlayerPrefsKey;
    public Sprite Icon;
    public bool DefaultToggleState = true;
}

[CreateAssetMenu(fileName = "SettingsMenuProfile", menuName = "UI/Profile/Settings Menu")]
public class SettingsMenuProfile : ScriptableObject
{
    [Header("Row Data Config")]
    public List<SettingsRowData> Rows;

    [Header("UI View Prefabs")]
    public GameObject ToggleRowPrefab;
    public GameObject ArrowRowPrefab;
}
