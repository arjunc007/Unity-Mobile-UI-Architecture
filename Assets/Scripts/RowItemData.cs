using UnityEngine;

public enum SettingType
{
    Toggle,
    Arrow
}
[CreateAssetMenu(fileName = "RowItemData", menuName = "UI/RowItemData")]
public class RowItemData : ScriptableObject
{
    public SettingType Type;
    public string PrefsKey;
    public string LabelID;
    public Sprite Icon;
}
