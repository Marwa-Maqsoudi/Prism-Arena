using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using TMPro;

public class RoundEndUI : MonoBehaviour
{
    [SerializeField] private RoundTimer roundTimer;
    [SerializeField] private ScoreKeeper roundScore;
    [SerializeField] private GameObject endRoundPanel;
    [SerializeField] private TargetSpawner targetSpawner;
    [SerializeField] private TextMeshProUGUI targetBreakdownText;
    [SerializeField] private GameObject scoreHud;
    [SerializeField] private GameObject precisionHud;
    [SerializeField] private GameObject timerHud;
    [SerializeField] private GameObject modeHud;

    private void LateUpdate()
    {
        bool roundEnded = !roundTimer.IsRunning;
        if (timerHud != null) timerHud.SetActive(!roundEnded);
        if (modeHud != null) modeHud.SetActive(!roundEnded);
        if (endRoundPanel.activeSelf == roundEnded)
        {
            return;
        }

        if (roundEnded)
        {
            if (SoundManager.Instance) SoundManager.Instance.PlayRoundEnd();
            roundScore.SaveBestScoreIfNeeded();

            Dictionary<TargetType, int> pointsByType = roundScore.PointsByType();
            string breakdown = string.Join(" · ",
                Enum.GetValues(typeof(TargetType))
                    .Cast<TargetType>()
                    .Select(type => $"{Label(type)} {(pointsByType.TryGetValue(type, out int p) ? p : 0)}"));

            targetBreakdownText.text =
                $"<size=145%><color=#38D9F5><b>Score total · {roundScore.Score} pts</b></color></size>\n" +
                $"<size=110%>Précision · {roundScore.Accuracy:0} %</size>\n" +
                $"<size=85%>{breakdown} pts</size>\n" +
                $"Record · {roundScore.BestScore} pts";
        }

        endRoundPanel.SetActive(roundEnded);
        scoreHud.SetActive(!roundEnded);
        precisionHud.SetActive(!roundEnded);
    }

    private static string Label(TargetType type)
    {
        switch (type)
        {
            case TargetType.Fixed: return "Fixes";
            case TargetType.Moving: return "Mobiles";
            default: return "Renforcées";
        }
    }

    public void Replay()
    {
        roundScore.ResetScore();
        roundTimer.RestartTimer();
        targetSpawner.ResetTargets();
        endRoundPanel.SetActive(false);
        scoreHud.SetActive(true);
        precisionHud.SetActive(true);
    }
}