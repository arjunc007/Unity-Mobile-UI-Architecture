using UnityEngine;

[CreateAssetMenu(fileName = "NavButtonData_", menuName = "UI/Nav Button Data")]
public class NavButtonData : ScriptableObject
{
    public string ContentID;
    public Sprite ContentIcon;
    public string LabelID;
}
