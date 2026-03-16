using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class VictoryTransition : MonoBehaviour
{
    [Header("Data Profile")]
    [SerializeField] private VictoryAnimProfile m_animProfile;

    [Header("VFX & Shaders")]
    [SerializeField] private Image m_transitionOverlay;
    [SerializeField] private ParticleSystem m_confettiParticles;

    [Header("UI References")]
    [SerializeField] private RectTransform m_shakeContainer;
    [SerializeField] private RectTransform m_starIcon;
    [SerializeField] private TextMeshProUGUI m_scoreText;
    [SerializeField] private RectTransform[] m_subRewards;
    [SerializeField] private CanvasGroup m_footerCanvasGroup;
    [SerializeField] private CanvasGroup m_uiCanvasGroup;

    private Material _wipeMaterial;
    private readonly int WipeAmountProperty = Shader.PropertyToID("_WipeAmount");

    private void Awake()
    {
        if (m_transitionOverlay != null)
        {
            _wipeMaterial = new Material(m_transitionOverlay.material);
            m_transitionOverlay.material = _wipeMaterial;
        }
    }

    public void PlayOpeningSequence()
    {
        m_uiCanvasGroup.alpha = 0f;
        m_footerCanvasGroup.alpha = 0f;
        m_footerCanvasGroup.interactable = false;
        m_footerCanvasGroup.blocksRaycasts = false;

        _wipeMaterial.SetFloat(WipeAmountProperty, 0f);

        float zOffset = m_animProfile != null ? m_animProfile.StarZDepthOffset : 500f;
        m_starIcon.anchoredPosition3D = new Vector3(0, 0, zOffset);
        m_starIcon.localScale = Vector3.zero;
        m_starIcon.localRotation = Quaternion.Euler(0, 180f, 0);

        m_scoreText.alpha = 0f;

        if (m_subRewards != null)
        {
            foreach (var reward in m_subRewards)
            {
                reward.localScale = Vector3.zero;
            }
        }

        StartCoroutine(SetupTransition());
    }

    private IEnumerator SetupTransition()
    {
        float wipeDur = m_animProfile != null ? m_animProfile.WipeDuration : 0.4f;
        AnimationCurve wipeCurve = m_animProfile != null ? m_animProfile.WipeCurve : AnimationCurve.Linear(0, 0, 1, 1);

        yield return StartCoroutine(TweenShaderFloat(_wipeMaterial, WipeAmountProperty, 0f, 1.1f, wipeDur, wipeCurve));

        m_uiCanvasGroup.alpha = 1f;

        yield return StartCoroutine(AnimateStarSlam());

        if (m_confettiParticles != null) m_confettiParticles.Play();

        float shakeDur = m_animProfile != null ? m_animProfile.ShakeDuration : 0.2f;
        float shakeMagnitude = m_animProfile != null ? m_animProfile.ShakeMagnitude : 15f;
        StartCoroutine(ScreenShake(m_shakeContainer, shakeDur, shakeMagnitude));

        m_scoreText.alpha = 1f;
        float rollDur = m_animProfile != null ? m_animProfile.ScoreRollDuration : 1.2f;
        yield return StartCoroutine(RollAndPulseScore(250, rollDur));

        if (m_subRewards != null)
        {
            float popDur = m_animProfile != null ? m_animProfile.SubRewardPopDuration : 0.35f;
            float stagger = m_animProfile != null ? m_animProfile.SubRewardStaggerDelay : 0.15f;

            foreach (var reward in m_subRewards)
            {
                StartCoroutine(PopInTransform(reward, popDur));

                yield return new WaitForSeconds(stagger);
            }

            yield return new WaitForSeconds(0.2f);
        }

        float footerDur = m_animProfile != null ? m_animProfile.FooterFadeDuration : 0.3f;
        yield return StartCoroutine(FadeCanvasGroup(m_footerCanvasGroup, 0f, 1f, footerDur));
    }

    private IEnumerator TweenShaderFloat(Material mat, int propertyID, float start, float end, float duration, AnimationCurve curve)
    {
        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / duration;
            mat.SetFloat(propertyID, Mathf.Lerp(start, end, curve.Evaluate(t)));
            yield return null;
        }
        mat.SetFloat(propertyID, end);
    }

    private IEnumerator AnimateStarSlam()
    {
        float duration = m_animProfile != null ? m_animProfile.StarSlamDuration : 0.35f;
        AnimationCurve curve = m_animProfile != null ? m_animProfile.StarSlamCurve : AnimationCurve.Linear(0, 0, 1, 1);
        float zOffset = m_animProfile != null ? m_animProfile.StarZDepthOffset : 500f;

        float elapsed = 0f;

        Vector3 endPos = Vector3.zero;
        Vector3 startPos = new Vector3(0, 0, zOffset);

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / duration;
            float easedT = curve.Evaluate(t);

            m_starIcon.localPosition = Vector3.LerpUnclamped(startPos, endPos, easedT);

            m_starIcon.localScale = Vector3.LerpUnclamped(Vector3.zero, Vector3.one, easedT);

            float currentYRot = Mathf.Lerp(180f, 0f, easedT);
            m_starIcon.localRotation = Quaternion.Euler(0, currentYRot, 0);

            yield return null;
        }

        m_starIcon.localPosition = endPos;
        m_starIcon.localScale = Vector3.one;
        m_starIcon.localRotation = Quaternion.identity;
    }

    private IEnumerator ScreenShake(RectTransform target, float duration, float magnitude)
    {
        Vector3 originalPos = target.anchoredPosition;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            float x = UnityEngine.Random.Range(-1f, 1f) * magnitude;
            float y = UnityEngine.Random.Range(-1f, 1f) * magnitude;

            target.anchoredPosition = new Vector3(originalPos.x + x, originalPos.y + y, originalPos.z);
            elapsed += Time.deltaTime;
            yield return null;
        }
        target.anchoredPosition = originalPos; // Snap back to perfect center
    }

    private IEnumerator RollAndPulseScore(int target, float duration)
    {
        float elapsed = 0f;
        int lastValue = 0;
        Vector3 baseScale = Vector3.one;
        float punchMod = m_animProfile != null ? m_animProfile.ScorePunchScale : 1.3f;
        Vector3 punchScale = Vector3.one * punchMod;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / duration;
            float easeOut = Mathf.Sin(t * Mathf.PI * 0.5f);

            int currentValue = Mathf.RoundToInt(Mathf.Lerp(0, target, easeOut));

            if (currentValue != lastValue)
            {
                m_scoreText.text = currentValue.ToString();
                m_scoreText.transform.localScale = punchScale;
                lastValue = currentValue;
            }

            m_scoreText.transform.localScale = Vector3.Lerp(m_scoreText.transform.localScale, baseScale, Time.deltaTime * 10f);

            yield return null;
        }

        m_scoreText.text = target.ToString();
        m_scoreText.transform.localScale = baseScale;
    }

    private IEnumerator PopInTransform(RectTransform target, float duration)
    {
        AnimationCurve curve = m_animProfile != null ? m_animProfile.SubRewardPopCurve : AnimationCurve.Linear(0, 0, 1, 1);

        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / duration;

            target.localScale = Vector3.LerpUnclamped(Vector3.zero, Vector3.one, curve.Evaluate(t));
            yield return null;
        }
        target.localScale = Vector3.one;
    }

    private IEnumerator FadeCanvasGroup(CanvasGroup canvasGroup, float startAlpha, float endAlpha, float duration)
    {
        float elapsed = 0f;

        canvasGroup.interactable = false;
        canvasGroup.blocksRaycasts = false;

        canvasGroup.alpha = startAlpha;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / duration;

            canvasGroup.alpha = Mathf.Lerp(startAlpha, endAlpha, t);

            yield return null;
        }

        canvasGroup.alpha = endAlpha;

        if (endAlpha > 0.9f)
        {
            canvasGroup.interactable = true;
            canvasGroup.blocksRaycasts = true;
        }
    }

    private void OnDestroy()
    {
        if (_wipeMaterial != null) Destroy(_wipeMaterial);
    }
}