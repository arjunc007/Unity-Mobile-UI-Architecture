using System;
using System.Collections;
using System.Runtime.CompilerServices;
using UnityEngine;

public class BottomBarView: MonoBehaviour
{
    //Debug fields to show/hide the bottom bar using DOTween
    [SerializeField]
    private bool showBar = true;
    private bool showingBar = true;

    public event Action<string> ContentActivated;
    public event Action Closed;

    [SerializeField]
    private NavButtonView[] m_navButtons;

    [Header("Animation Settings")]
    [SerializeField] private float m_animationDuration = 0.3f;
    [SerializeField] private AnimationCurve m_easeCurve = AnimationCurve.EaseInOut(0, 0, 1, 1);

    private RectTransform m_rectTransform;
    private Coroutine m_animationCoroutine;
    private float m_hiddenPosY;

    private void Update()
    {
        if(showBar != showingBar)
        {
            if(showBar)
                ShowBar();
            else
                HideBar();

            showingBar = showBar;
        }
    }

    private void Awake()
    {
        m_rectTransform = GetComponent<RectTransform>();

        m_hiddenPosY = -m_rectTransform.rect.height;
    }
    private void Start()
    {
        foreach (var button in m_navButtons)
        {
            button.OnNavButtonClicked += HandleButtonToggled;
        }

        m_rectTransform.anchoredPosition = new Vector2(m_rectTransform.anchoredPosition.x, 0f);
    }

    public void ShowBar()
    {
        if (m_animationCoroutine != null)
        {
            StopCoroutine(m_animationCoroutine);
        }

        m_animationCoroutine = StartCoroutine(AnimateBarY(0f));
    }

    public void HideBar()
    {
        if (m_animationCoroutine != null)
        {
            StopCoroutine(m_animationCoroutine);
        }

        ForceCloseAllButtons();

        m_animationCoroutine = StartCoroutine(AnimateBarY(m_hiddenPosY));
    }

    private IEnumerator AnimateBarY(float targetY)
    {
        float startY = m_rectTransform.anchoredPosition.y;
        float elapsedTime = 0f;

        while (elapsedTime < m_animationDuration)
        {
            elapsedTime += Time.deltaTime;

            float easeValue = m_easeCurve.Evaluate(elapsedTime / m_animationDuration);
            float newY = Mathf.Lerp(startY, targetY, easeValue);
            m_rectTransform.anchoredPosition = new Vector2(m_rectTransform.anchoredPosition.x, newY);

            yield return null;
        }

        m_rectTransform.anchoredPosition = new Vector2(m_rectTransform.anchoredPosition.x, targetY);
        m_animationCoroutine = null;
    }

    private void HandleButtonToggled(NavButtonView clickedButton)
    {
        if (clickedButton.IsLocked)
        {
            clickedButton.PlayLockedAnimation();
            return;
        }

        bool isAnyContentActive = false;

        foreach (var button in m_navButtons)
        {
            if (button == clickedButton)
            {
                bool isNowOn = !button.IsToggledOn;
                button.SetToggleState(isNowOn);

                if (isNowOn)
                {
                    isAnyContentActive = true;
                    ContentActivated?.Invoke(button.ContentID);
                }
            }
            else
            {
                button.SetToggleState(false);
            }
        }

        if(!isAnyContentActive)
        {
            Closed?.Invoke();
        }
    }

    private void ForceCloseAllButtons()
    {
        foreach(var button in m_navButtons)
        {
            button.SetToggleState(false);
        }
        Closed?.Invoke();
    }

    private void OnDestroy()
    {
        foreach(var button in m_navButtons)
        {
            button.OnNavButtonClicked -= HandleButtonToggled;
        }
    }
}
