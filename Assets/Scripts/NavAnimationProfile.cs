using UnityEngine;

[CreateAssetMenu(fileName = "NewNavAnimProfile", menuName = "UI/Nav Animation Profile")]
public class NavAnimationProfile : ScriptableObject
{
    public float Duration = 0.15f;
    public AnimationCurve EaseCurve = AnimationCurve.EaseInOut(0, 0, 1, 1);
    public float TargetFlexibleWidth = 1.5f;
    public float TargetPosY = 50.0f;
    public float TargetBGExtension = 25f;
}
