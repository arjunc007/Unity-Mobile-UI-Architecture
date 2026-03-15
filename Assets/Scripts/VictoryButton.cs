using UnityEngine;
using UnityEngine.EventSystems;

public class VictoryButton : MonoBehaviour
{
    public void OnWinButtonClicked()
    {
        UIManager.Instance.ShowVictoryScreen(score: 250, coins: 100, crowns: 8);
    }
}
