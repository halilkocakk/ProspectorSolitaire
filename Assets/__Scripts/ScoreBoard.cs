using UnityEngine;
using TMPro;

public class ScoreBoard : MonoBehaviour
{
    [SerializeField] private ScoreManager scoreManager;
    [SerializeField] private TMP_Text scoreText;
    [SerializeField] private TMP_Text highScoreText;

    [Header("Floating Score")]
    [SerializeField] private FloatingScore floatingScorePrefab;
    [SerializeField] private RectTransform floatingScoreParent;

    [SerializeField]
    private Vector3 runPosition = new Vector3(0, -100, 0);

    private FloatingScore activeRun;

    private void OnEnable()
    {
        if (scoreManager != null)
        {
            scoreManager.OnScoreChanged += UpdateScore;
            scoreManager.OnRunChanged += UpdateRun;
            scoreManager.OnRunCompleted += AnimateRun;
        }
    }

    private void Start()
    {
        if (scoreManager != null)
        {
            UpdateScore(
                scoreManager.Score,
                scoreManager.HighScore
            );

            UpdateRun(
                scoreManager.RunScore,
                scoreManager.Multiplier
            );
        }
    }

    private void OnDisable()
    {
        if (scoreManager != null)
        {
            scoreManager.OnScoreChanged -= UpdateScore;
            scoreManager.OnRunChanged -= UpdateRun;
            scoreManager.OnRunCompleted -= AnimateRun;
        }

        if (activeRun != null)
            Destroy(activeRun.gameObject);

        activeRun = null;
    }

    private void UpdateScore(int score, int highScore)
    {
        scoreText.text = "Score: " + score;
        highScoreText.text = "High Score: " + highScore;
    }

    private void UpdateRun(int points, int multiplier)
    {
        if (points == 0)
        {
            if (activeRun != null)
                Destroy(activeRun.gameObject);

            activeRun = null;
            return;
        }

        if (activeRun == null)
        {
            activeRun = Instantiate(
                floatingScorePrefab,
                floatingScoreParent
            );

            activeRun.transform.localPosition = runPosition;
        }

        activeRun.SetRunDisplay(points, multiplier);
    }

    private void AnimateRun(int points, int multiplier)
    {
        if (activeRun == null)
            return;

        Vector3 start = activeRun.transform.localPosition;

        Vector3 end = floatingScoreParent.InverseTransformPoint(
            scoreText.rectTransform.position
        );

        Vector3 control = (start + end) / 2f
                          + Vector3.up * 120f;

        activeRun.ShowRun(
            points, multiplier,
            start, control, end
        );

        activeRun = null;
    }
    public void SetRunOrigin(Vector3 worldPosition, Camera gameCamera)
    {
        if (floatingScoreParent == null)
            return;

        Vector2 screenPosition =
            RectTransformUtility.WorldToScreenPoint(
                gameCamera, worldPosition
            );

        Canvas canvas = floatingScoreParent.GetComponentInParent<Canvas>();

        Camera uiCamera = canvas.renderMode == RenderMode.ScreenSpaceOverlay
            ? null
            : canvas.worldCamera;

        if (RectTransformUtility.ScreenPointToLocalPointInRectangle(
            floatingScoreParent,
            screenPosition,
            uiCamera,
            out Vector2 localPosition))
        {
            runPosition = new Vector3(
                localPosition.x,
                localPosition.y + 35f,
                0
            );

            if (activeRun != null)
                activeRun.transform.localPosition = runPosition;
        }
    }
}