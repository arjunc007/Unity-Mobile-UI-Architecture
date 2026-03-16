using UnityEngine;

[CreateAssetMenu(fileName = "NewPopupAnimationProfile", menuName = "UI/Profile/Popup Animation")]
public class PopupAnimProfile : AnimationProfile
{
    public AnimationCurve OpenCurve = AnimationCurve.EaseInOut(0, 0, 1, 1);
    public AnimationCurve CloseCurve = AnimationCurve.EaseInOut(0, 0, 1, 1);
    [Range(0f, 1f)] public float MaxTintAlpha = 0.6f;
}
