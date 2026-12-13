using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;

public class ScoreKeeper : MonoBehaviour
{
    private const string BestScoreKey = "PrismArena.BestScore";

    [SerializeField] private TextMeshProUGUI scoreText;
    [SerializeField] private TextMeshProUGUI precisionText;

    private readonly List<(TargetType Type, int Points)> destroyedTargets = new();
    private int shots;
    private int hits;

    public int Score => destroyedTargets.Sum(t => t.Points);
    public int BestScore { get; private set; }
    public float Accuracy => shots == 0 ? 0f : 100f * hits / shots;

    private void OnEnable()
    {
        Gun.Fired += OnFired;
        Target.Hit += OnTargetHit;
        Target.Destroyed += OnTargetDestroyed;
    }

    private void OnDisable()
    {
        Gun.Fired -= OnFired;
        Target.Hit -= OnTargetHit;
        Target.Destroyed -= OnTargetDestroyed;
    }

    private void Start()
    {
        BestScore = PlayerPrefs.GetInt(BestScoreKey, 0);
        RefreshDisplay();
    }

    private void OnFired()
    {
        shots++;
        RefreshDisplay();
    }

    private void OnTargetHit(Target target)
    {
        hits++;
        RefreshDisplay();
    }

    private void OnTargetDestroyed(Target target)
    {
        destroyedTargets.Add((target.Type, target.Points));
        RefreshDisplay();
    }

    public Dictionary<TargetType, int> PointsByType()
    {
        return destroyedTargets
            .GroupBy(t => t.Type)
            .ToDictionary(group => group.Key, group => group.Sum(t => t.Points));
    }

    public void SaveBestScoreIfNeeded()
    {
        if (Score <= BestScore)
        {
            return;
        }

        BestScore = Score;
        PlayerPrefs.SetInt(BestScoreKey, BestScore);
        PlayerPrefs.Save();
    }

    public void ResetScore()
    {
        destroyedTargets.Clear();
        shots = 0;
        hits = 0;
        RefreshDisplay();
    }

    private void RefreshDisplay()
    {
        if (scoreText != null)
        {
            scoreText.text = $"SCORE <size=125%><color=#38D9F5><b>{Score}</b></color>";
        }

        if (precisionText != null)
        {
            precisionText.text = $"PRÉCISION <size=125%><color=#FFB52B>{Accuracy:0}%</color></size>";
        }
    }
}