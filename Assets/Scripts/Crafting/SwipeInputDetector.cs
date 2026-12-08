using System;
using UnityEngine;

public enum SwipeDirection { Left, UpLeft, UpRight, Right}

public class SwipeInputDetector : MonoBehaviour
{
    [SerializeField] private float minSwipeDistance = 50f;
    [SerializeField] private float angleTolerance = 35f;

    private Vector2 startPos;
    private bool isTracking;

    public event Action<SwipeDirection, Vector2> OnSwipeDetected;

    private void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            startPos = Input.mousePosition;
            isTracking = true;
        }

        if(Input.GetMouseButtonUp(0) && isTracking)
        {
            isTracking = false;
            Vector2 endPos = Input.mousePosition;
            Vector2 delta = endPos - startPos;

            if (delta.magnitude < minSwipeDistance) return;

            SwipeDirection? dir = ClassifyDirection(delta);
            if (dir.HasValue)
                OnSwipeDetected?.Invoke(dir.Value, startPos);
        }
    }

    private SwipeDirection? ClassifyDirection(Vector2 delta)
    {
        float angle = Mathf.Atan2(delta.y, delta.x) * Mathf.Rad2Deg; // 0 = right, 180/-180 = left, -90 = down, 90 = up

        (SwipeDirection dir, float targetAngle)[] directions =
        {
            (SwipeDirection.Right, 0f),
            (SwipeDirection.UpLeft, 135f),
            (SwipeDirection.UpRight, 45f),
            (SwipeDirection.Left, 180f),
        };

        foreach(var (dir, targetAngle) in directions)
        {
            if (Mathf.Abs(Mathf.DeltaAngle(angle, targetAngle)) <= angleTolerance)
                return dir;
        }
        return null;
    }

}
