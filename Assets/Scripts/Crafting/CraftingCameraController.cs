using System.Collections;
using UnityEngine;

public class CraftingCameraController : MonoBehaviour
{

    [SerializeField] private CraftingStation station;
    [SerializeField] private Transform topDownCameraPoint;
    [SerializeField] private Camera mainCamera;
    [SerializeField] private float transitionDuration = 0.6f;
    [SerializeField] private AnimationCurve transitionCurve = AnimationCurve.EaseInOut(0, 0, 1, 1);

    private Vector3 originalPos;
    private Quaternion originalRot;

    public void TransitionToTopDown(System.Action onComplete = null)
    {
        originalPos = mainCamera.transform.position;
        originalRot = mainCamera.transform.rotation;
        StartCoroutine(TransitionTo(topDownCameraPoint.position, topDownCameraPoint.rotation, onComplete));
    }

    private void OnCraftingStarted()
    {
        originalPos = mainCamera.transform.position;
        originalRot = mainCamera.transform.rotation;
        StartCoroutine(TransitionTo(topDownCameraPoint.position, topDownCameraPoint.rotation));
    }

    public void ReturnToOriginal(System.Action onComplete = null)
    {
        StartCoroutine(TransitionTo(originalPos, originalRot, onComplete));
    }

    private IEnumerator TransitionTo(Vector3 targetPos, Quaternion targetRot, System.Action onComplete = null)
    {
        Vector3 startPos = mainCamera.transform.position;
        Quaternion startRot = mainCamera.transform.rotation;
        float elapsed = 0f;

        while(elapsed < transitionDuration)
        {
            elapsed += Time.deltaTime;
            float t = transitionCurve.Evaluate(Mathf.Clamp01(elapsed / transitionDuration));
            mainCamera.transform.position = Vector3.Lerp(startPos, targetPos, t);
            mainCamera.transform.rotation = Quaternion.Slerp(startRot, targetRot, t);
            yield return null;
        }

        mainCamera.transform.position = targetPos;
        mainCamera.transform.rotation = targetRot;
        onComplete?.Invoke();
    }

}
