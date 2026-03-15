using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class VictoryTransition : MonoBehaviour
{
    [SerializeField] private RectTransform m_shakeContainer;

    [Header("VFX & Shaders")]
    [SerializeField] private Image m_transitionOverlay;
    [SerializeField] private ParticleSystem m_confettiParticles;

    [Header("2.5D UI Elements")]
    [SerializeField] private RectTransform m_starIcon;
    [SerializeField] private CanvasGroup m_uiCanvasGroup;

    [Header("Animation Curves")]
    [SerializeField] private AnimationCurve m_wipeCurve = AnimationCurve.EaseInOut(0, 0, 1, 1);
    [SerializeField] private AnimationCurve m_starSlamCurve = AnimationCurve.EaseInOut(0, 0, 1, 1);

    private Material _wipeMaterial;
    private readonly int WipeAmountProperty = Shader.PropertyToID("_WipeAmount");

    private Vector3 m_initStarPos;

    private void Awake()
    {
        if (m_transitionOverlay != null)
        {
            _wipeMaterial = new Material(m_transitionOverlay.material);
            m_transitionOverlay.material = _wipeMaterial;
        }

        if(m_starIcon != null)
        {
            m_initStarPos = m_starIcon.anchoredPosition3D;
        }
    }

    public void PlayOpeningSequence()
    {
        m_uiCanvasGroup.alpha = 0f;
        _wipeMaterial.SetFloat(WipeAmountProperty, 0f);

        m_starIcon.anchoredPosition3D = new Vector3(0, 0, 500f);
        m_starIcon.localScale = Vector3.zero;
        m_starIcon.localRotation = Quaternion.Euler(0, 180f, 0);

        StartCoroutine(OrchestrateTransition());
    }

    private IEnumerator OrchestrateTransition()
    {
        yield return StartCoroutine(TweenShaderFloat(_wipeMaterial, WipeAmountProperty, 0f, 1.1f, 0.4f, m_wipeCurve));

        m_uiCanvasGroup.alpha = 1f;

        yield return StartCoroutine(AnimateStarSlam());

        if (m_confettiParticles != null) m_confettiParticles.Play();

        StartCoroutine(ScreenShake(m_shakeContainer, 0.2f, 15f));

        //yield return StartCoroutine(RollAndPulseScore(m_targetScore, 1.2f));

        //// 5. Fade in footer
        //yield return StartCoroutine(FadeCanvasGroup(_footerGroup, 0f, 1f, 0.3f));
        //_footerGroup.interactable = true;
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
        float duration = 0.35f;
        float elapsed = 0f;

        Vector3 endPos = Vector3.zero;
        Vector3 startPos = new Vector3(0, 0, 500f);

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / duration;
            float easedT = m_starSlamCurve.Evaluate(t);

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

    //private IEnumerator RollAndPulseScore(int target, float duration)
    //{
    //    float elapsed = 0f;
    //    int lastValue = 0;
    //    Vector3 baseScale = Vector3.one;
    //    Vector3 punchScale = Vector3.one * 1.2f;

    //    while (elapsed < duration)
    //    {
    //        elapsed += Time.deltaTime;
    //        float t = elapsed / duration;
    //        float easeOut = Mathf.Sin(t * Mathf.PI * 0.5f);

    //        int currentValue = Mathf.RoundToInt(Mathf.Lerp(0, target, easeOut));

    //        // Only punch the scale if the number actually changed this frame
    //        if (currentValue != lastValue)
    //        {
    //            _scoreText.text = currentValue.ToString();
    //            _scoreText.transform.localScale = punchScale; // Pop up
    //            lastValue = currentValue;
    //        }

    //        // Smoothly shrink the text back down to base scale every frame
    //        _scoreText.transform.localScale = Vector3.Lerp(_scoreText.transform.localScale, baseScale, Time.deltaTime * 10f);

    //        yield return null;
    //    }

    //    _scoreText.text = target.ToString();
    //    _scoreText.transform.localScale = baseScale;
    //}

    private void OnDestroy()
    {
        if (_wipeMaterial != null) Destroy(_wipeMaterial);
    }
}