using UnityEngine;
using UnityEngine.UI;

public class HudView : MonoBehaviour
{
    [SerializeField] private RectTransform healthFill;
    [SerializeField] private Text timeText;
    [SerializeField] private GameObject endScreen;
    [SerializeField] private Text endTitle;

    public void ShowStatus(float healthRatio, float remainingTime)
    {
        healthFill.anchorMax = new Vector2(Mathf.Clamp01(healthRatio), 1f);

        int seconds = Mathf.CeilToInt(remainingTime);
        timeText.text = $"Time {seconds / 60}:{seconds % 60:00}";
    }

    public void ShowEndScreen(string title)
    {
        endTitle.text = title;
        endScreen.SetActive(true);
    }

    public void HideEndScreen()
    {
        endScreen.SetActive(false);
    }
}
