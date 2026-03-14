using UnityEngine;

[CreateAssetMenu(fileName = "GlobalUIConfig", menuName = "UI/Global Config")]
public class GlobalUIConfig : ScriptableObject
{
    [Header("Universal Icons")]
    public Sprite PadlockIcon;
    public Sprite DefaultIcon;

    [Header("Text Colors")]
    public Color CurrencyTextColor;
    public Color NavButtonLabelColor;

    [Header("Style Colors")]
    public Color ToggleBGColor;
}
