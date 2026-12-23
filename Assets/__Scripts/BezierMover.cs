using System;
using UnityEngine;

public class BezierMover : MonoBehaviour
{
    private Vector3 startPoint;
    private Vector3 controlPoint;
    private Vector3 endPoint;

    private float duration;
    private float elapsedTime;
    private bool isMoving;

    private Action onComplete;

    public void Move(
        Vector3 start,
        Vector3 control,
        Vector3 end,
        float moveDuration,
        Action callback = null)
    {
        startPoint = start;
        controlPoint = control;
        endPoint = end;

        duration = Mathf.Max(0.01f, moveDuration);
        elapsedTime = 0f;
        onComplete = callback;

        transform.localPosition = startPoint;
        isMoving = true;
    }

    private void Update()
    {
        if (!isMoving)
            return;

        elapsedTime += Time.deltaTime;

        float t = Mathf.Clamp01(elapsedTime / duration);

        transform.localPosition = Utils.Bezier(
            t, startPoint, controlPoint, endPoint
        );

        if (t >= 1f)
        {
            isMoving = false;
            onComplete?.Invoke();
        }
    }

    [ContextMenu("Test Movement")]
    private void TestMovement()
    {
        if (!Application.isPlaying)
            return;

        Move(
            new Vector3(-3, -2, 0),
            new Vector3(0, 5, 0),
            new Vector3(3, 2, 0),
            2f
        );
    }
}