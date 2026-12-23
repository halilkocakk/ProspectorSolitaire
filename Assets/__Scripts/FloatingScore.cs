using UnityEngine;
using TMPro;

[RequireComponent(typeof(BezierMover))]
public class FloatingScore : MonoBehaviour
{
    [SerializeField] private TMP_Text scoreText;
    [SerializeField] private float moveDuration = 1.5f;

    private BezierMover mover;

    private void Awake()
    {
        mover = GetComponent<BezierMover>();

        if (scoreText == null)
            scoreText = GetComponent<TMP_Text>();
    }

    public void SetRunDisplay(int points, int multiplier)
    {
        scoreText.text = multiplier > 1
            ? $"{points} x{multiplier}"
            : $"+{points}";
    }

    public void Show(int points, Vector3 start,
                     Vector3 control, Vector3 end)
    {
        ShowRun(points, 1, start, control, end);
    }

    public void ShowRun(int points, int multiplier,
                        Vector3 start, Vector3 control,
                        Vector3 end)
    {
        SetRunDisplay(points, multiplier);

        mover.Move(
            start,
            control,
            end,
            moveDuration,
            () => Destroy(gameObject)
        );
    }

    [ContextMenu("Test Floating Score")]
    private void TestFloatingScore()
    {
        if (!Application.isPlaying)
            return;

        ShowRun(
            10, 2,
            new Vector3(-180, -100, 0),
            new Vector3(0, 220, 0),
            new Vector3(180, 120, 0)
        );
    }
}