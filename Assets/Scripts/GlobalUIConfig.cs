using UnityEngine;

[CreateAssetMenu(fileName = "GlobalUIConfig", menuName = "UI/Global Config")]
public class GlobalUIConfig : ScriptableObject
{
    [Header("Universal Icons")]
    public Sprite PadlockIcon;
    public Sprite DefaultIcon;

    [Header("Universal Colors")]
    public Color CurrencyTextColor;
    public Color NavButtonLabelColor;
}
