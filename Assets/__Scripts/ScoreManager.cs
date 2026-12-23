using System;
using UnityEngine;

public enum ScoreCardType
{
    Normal,
    Silver,
    Gold
}

public class ScoreManager : MonoBehaviour
{
    [Header("Score Information")]
    [SerializeField] private int score;
    [SerializeField] private int highScore;

    [Header("Current Run")]
    [SerializeField] private int chain;
    [SerializeField] private int runScore;
    [SerializeField] private int multiplier = 1;

    [SerializeField] private string highScoreKey = "ProspectorHighScore";

    private static int carriedScore;
    private int roundStartScore;
    private bool roundFinished;

    public int Score => score;
    public int HighScore => highScore;
    public int Chain => chain;
    public int RunScore => runScore;
    public int Multiplier => multiplier;
    public int RoundScore => score - roundStartScore;

    public event Action<int, int> OnScoreChanged;
    public event Action<int, int> OnRunChanged;
    public event Action<int, int> OnRunCompleted;
    public void EndRun()
    {
        int earnedPoints = runScore * multiplier;

        if (runScore > 0)
        {
            OnRunCompleted?.Invoke(runScore, multiplier);
        }

        ClearRun();
        AddPoints(earnedPoints);
    }
    [RuntimeInitializeOnLoadMethod(
        RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ClearSession()
    {
        carriedScore = 0;
    }

    private void Awake()
    {
        highScore = PlayerPrefs.GetInt(highScoreKey, 0);
        StartRound();
    }

    public void StartRound()
    {
        score = carriedScore;
        roundStartScore = score;
        roundFinished = false;

        ClearRun();

        OnScoreChanged?.Invoke(score, highScore);
    }

    public void RegisterCard(ScoreCardType cardType)
    {
        if (roundFinished)
            return;

        chain++;
        runScore += chain;

        if (cardType == ScoreCardType.Silver)
        {
            chain++;
            runScore += chain;
        }

        if (cardType == ScoreCardType.Gold)
        {
            multiplier++;
        }

        OnRunChanged?.Invoke(runScore, multiplier);
    }
    public void AddPoints(int points)
    {
        if (points <= 0 || roundFinished)
            return;

        score += points;

        OnScoreChanged?.Invoke(score, highScore);
    }

    public void CompleteRound(bool won)
    {
        if (roundFinished)
            return;

        EndRun();

        if (score > highScore)
        {
            highScore = score;

            PlayerPrefs.SetInt(highScoreKey, highScore);
            PlayerPrefs.Save();
        }

        carriedScore = won ? score : 0;
        roundFinished = true;

        OnScoreChanged?.Invoke(score, highScore);
    }

    private void ClearRun()
    {
        chain = 0;
        runScore = 0;
        multiplier = 1;

        OnRunChanged?.Invoke(runScore, multiplier);
    }

    public void ResetScore()
    {
        carriedScore = 0;
        StartRound();
    }

    [ContextMenu("Test Normal Card")]
    private void TestNormalCard()
    {
        if (Application.isPlaying)
            RegisterCard(ScoreCardType.Normal);
    }

    [ContextMenu("Test Silver Card")]
    private void TestSilverCard()
    {
        if (Application.isPlaying)
            RegisterCard(ScoreCardType.Silver);
    }

    [ContextMenu("Test Gold Card")]
    private void TestGoldCard()
    {
        if (Application.isPlaying)
            RegisterCard(ScoreCardType.Gold);
    }

    [ContextMenu("Test End Run")]
    private void TestEndRun()
    {
        if (Application.isPlaying)
            EndRun();
    }

    [ContextMenu("Test Reset Score")]
    private void TestResetScore()
    {
        if (Application.isPlaying)
            ResetScore();
    }
}