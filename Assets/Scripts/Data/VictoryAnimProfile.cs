using UnityEngine;

[CreateAssetMenu(fileName = "VictoryAnimProfile_", menuName = "UI/Profile/Victory Animation")]
public class VictoryAnimProfile : ScriptableObject
{
    [Header("Portal Wipe")]
    public float WipeDuration = 0.4f;
    public AnimationCurve WipeCurve = AnimationCurve.EaseInOut(0, 0, 1, 1);

    [Header("Star Slam")]
    public float StarSlamDuration = 0.35f;
    public AnimationCurve StarSlamCurve = AnimationCurve.EaseInOut(0, 0, 1, 1);
    public float StarZDepthOffset = 500f;

    [Header("Screen Shake")]
    public float ShakeDuration = 0.2f;
    public float ShakeMagnitude = 15f;

    [Header("Score Rolling")]
    public float ScoreRollDuration = 1.2f;
    public float ScorePunchScale = 1.3f;

    [Header("Sub-Rewards")]
    public float SubRewardPopDuration = 0.35f;
    public float SubRewardStaggerDelay = 0.15f;
    public AnimationCurve SubRewardPopCurve = AnimationCurve.EaseInOut(0, 0, 1, 1);

    [Header("Footer")]
    public float FooterFadeDuration = 0.3f;
}