using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class LevelCompleteView : UIBaseView
{
    [SerializeField] private Button m_homeButton;
    [SerializeField] private VictoryTransition m_transitionController;

    [Header("UI References")]
    [SerializeField] private TextMeshProUGUI m_scoreText;
    [SerializeField] private TextMeshProUGUI m_coinsText;
    [SerializeField] private TextMeshProUGUI m_crownsText;

    protected override void Awake()
    {
        base.Awake();

        m_homeButton.onClick.AddListener(() =>
        {
            UIManager.Instance.ShowHomeScreen();
        });
    }

    public void Initialize(int score, int coins, int crowns)
    {
        m_scoreText.text = score.ToString();
        m_coinsText.text = coins.ToString();
        m_crownsText.text = crowns.ToString();
    }

    public override void Show()
    {
        base.Show();
        m_transitionController.PlayOpeningSequence();
    }
}