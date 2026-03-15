using UnityEngine;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance { get; private set; }

    [Header("Hierarchy")]
    [SerializeField] private Transform m_viewContainer;

    [Header("View Prefabs")]
    [SerializeField] private HomeScreenView m_homeViewPrefab;
    [SerializeField] private LevelCompleteView m_victoryViewPrefab;

    private UIBaseView m_currentView;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    private void Start()
    {
        ShowHomeScreen();
    }

    public void ShowHomeScreen()
    {
        TransitionToNewView(m_homeViewPrefab, (newView) =>
        {
            newView.Show();
        });
    }

    public void ShowVictoryScreen(int score, int coins, int crowns)
    {
        TransitionToNewView(m_victoryViewPrefab, (newView) =>
        {
            var victoryView = newView as LevelCompleteView;

            victoryView.Initialize(score, coins, crowns);

            victoryView.Show();
        });
    }

    private void TransitionToNewView(UIBaseView prefabToSpawn, System.Action<UIBaseView> onNewViewReady)
    {
        if (m_currentView != null)
        {
            UIBaseView viewToClose = m_currentView;

            viewToClose.OnViewHidden += (closedView) =>
            {
                closedView.OnViewHidden -= null;
                Destroy(closedView.gameObject);

                SpawnView(prefabToSpawn, onNewViewReady);
            };

            viewToClose.Hide();
        }
        else
        {
            SpawnView(prefabToSpawn, onNewViewReady);
        }
    }

    private void SpawnView(UIBaseView prefab, System.Action<UIBaseView> onNewViewReady)
    {
        m_currentView = Instantiate(prefab, m_viewContainer);

        onNewViewReady?.Invoke(m_currentView);
    }
}