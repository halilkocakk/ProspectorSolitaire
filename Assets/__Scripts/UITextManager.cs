using UnityEngine;
using TMPro;

public class UITextManager : MonoBehaviour
{
    private static UITextManager S;

    [Header("Inscribed")]
    public TMP_Text gameOverText;
    public TMP_Text roundResultText;
    public TMP_Text highScoreText;
    public ScoreManager scoreManager;

    [Header("Dynamic")]
    [SerializeField]
    private bool _resultsUIFieldsVisible = false;

    public bool resultsUIFieldsVisible
    {
        get { return _resultsUIFieldsVisible; }
        private set
        {
            _resultsUIFieldsVisible = value;
            if (gameOverText != null)
                gameOverText.gameObject.SetActive(value);
            if (roundResultText != null)
                roundResultText.gameObject.SetActive(value);
        }
    }

    private void Awake()
    {
        if (S != null && S != this)
            Debug.LogWarning("Attempt to set Singleton S again!");
        S = this;

        if (scoreManager == null)
            scoreManager = GetComponent<ScoreManager>();

        if (scoreManager == null)
            scoreManager = FindFirstObjectByType<ScoreManager>();
    }

    private void OnEnable()
    {
        if (scoreManager != null)
            scoreManager.OnScoreChanged += HandleScoreChanged;
    }

    private void OnDisable()
    {
        if (scoreManager != null)
            scoreManager.OnScoreChanged -= HandleScoreChanged;
    }

    private void Start()
    {
        ShowHighScore();
        resultsUIFieldsVisible = false;
    }

    private void HandleScoreChanged(int currentScore, int currentHighScore)
    {
        ShowHighScore();
    }

    private void ShowHighScore()
    {
        if (highScoreText == null || scoreManager == null)
            return;

        highScoreText.text = $"High Score: {scoreManager.HighScore:#,##0}";
    }

    /// <summary>
    /// Static wrapper for S.GameOverUI(). Called when the game is over.
    /// </summary>
    /// <param name="won">True if the player won.</param>
    public static void GAME_OVER_UI(bool won)
    {
        if (S == null)
        {
            Debug.LogWarning("UITextManager instance is missing in the scene.");
            return;
        }

        S.GameOverUI(won);
    }

    /// <summary>
    /// Called when the game is over.
    /// </summary>
    /// <param name="won">True if the player won.</param>
    public void GameOverUI(bool won)
    {
        if (scoreManager == null)
        {
            Debug.LogError("ScoreManager reference is missing on UITextManager.");
            return;
        }

        int score = scoreManager.Score;
        string str;

        if (won)
        {
            gameOverText.text = "Round Over";
            str = "You won this round!\n"
                + $"Round Score: {scoreManager.RoundScore:#,##0}";
        }
        else
        {
            gameOverText.text = "Game Over";
            if (scoreManager.HighScore <= score && score > 0)
            {
                str = $"You got the high score!\nHigh score: {score:#,##0}";
            }
            else
            {
                str = $"Your final score was:\n{score:#,##0}";
            }
        }

        roundResultText.text = str;
        resultsUIFieldsVisible = true;
        ShowHighScore();
    }
}
