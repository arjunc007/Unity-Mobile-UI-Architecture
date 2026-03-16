using UnityEngine;

public enum CurrencyType
{
    Coins,
    Hearts,
    Stars
}

[CreateAssetMenu(fileName = "CurrencyData_", menuName = "UI/Currency Data")]
public class CurrencyDisplayData : ScriptableObject
{
    public CurrencyType Type;
    public Sprite MainIcon;
    public bool ShowAdd;

    //Adding a dummy value here
    public int Value = 5;
}
