using TMPro;
using UnityEngine;

[RequireComponent(typeof(TextMeshProUGUI))]
public class RoundTimerDisplay : MonoBehaviour
{
    [SerializeField] private RoundTimer roundTimer;

    private TextMeshProUGUI timerText;

    private void Awake()
    {
        timerText = GetComponent<TextMeshProUGUI>();
    }

    private void LateUpdate()
    {
        if (roundTimer == null)
        {
            return;
        }

        int totalSeconds = Mathf.CeilToInt(roundTimer.RemainingSeconds);
        int minutes = totalSeconds / 60;
        int seconds = totalSeconds % 60;

        timerText.text = $"{minutes:00}:{seconds:00}";
    }
}