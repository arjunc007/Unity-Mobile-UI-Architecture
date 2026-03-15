using UnityEngine;
using UnityEngine.UI;

public class HomeScreenView : UIBaseView
{
    [SerializeField] private Button m_winLevelButton;

    protected override void Awake()
    {
        base.Awake();

        m_winLevelButton.onClick.AddListener(() =>
        {
            // Get data from service. Hardcoded for now.
            UIManager.Instance.ShowVictoryScreen(250, 100, 8);
        });
    }
}