using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PourIntoPotSequence : MonoBehaviour
{
    [Header("Camera")]
    [SerializeField] private Camera sceneCamera;
    [SerializeField] private Transform potCameraPoint;
    [SerializeField] private float cameraMoveDuration = 0.6f;
    [SerializeField] private AnimationCurve cameraCurve = AnimationCurve.EaseInOut(0, 0, 1, 1);

    [Header("Pot & Bowl")]
    [SerializeField] private GameObject potObj;
    [SerializeField] private Transform bowlPivot; // 그릇 기울임 회전 축
    [SerializeField] private Transform bowlFloatPosition; // 냄비 위치
    [SerializeField] private Transform bowlParticleParent;
    [SerializeField] private float tiltAngle = 110f; // 기울이는 최대 각도
    [SerializeField] private Transform bowlOriginalPosition;
    [SerializeField] private GameObject bowlVisualRoot;

    [Header("Pour Guide Arrow")]
    [SerializeField] private RectTransform pourArrowUI;

    [Header("Pot Trigger")]
    [SerializeField] private Collider potInsideCollider;

    [Header("Pour Swipe Settings")]
    [SerializeField] private float minSwipeDistance = 80f;
    [SerializeField] private float tiltDuration = 0.4f;

    private int remainingParticles;
    private bool isPouring;
    private Vector2 dragStart;
    private Vector2 swipeStartPos;
    private bool isTracking;
    private bool hasTilted;
    private bool isFinishing;

    public event Action OnPourComplete;

    public void StartSequence()
    {
        StartCoroutine(MoveCameraToPot());
    }

    private IEnumerator MoveCameraToPot()
    {
        Vector3 startPos = sceneCamera.transform.position;
        Quaternion startRot = sceneCamera.transform.rotation;
        float elapsed = 0f;

        potObj.SetActive(true);

        SetBowlPhysicsKinematic(true);
        bowlPivot.position = bowlFloatPosition.position;
        bowlPivot.rotation = Quaternion.identity;

        while (elapsed < cameraMoveDuration)
        {
            elapsed += Time.deltaTime;
            float t = cameraCurve.Evaluate(Mathf.Clamp01(elapsed / cameraMoveDuration));
            sceneCamera.transform.position = Vector3.Lerp(startPos, potCameraPoint.position, t);
            sceneCamera.transform.rotation = Quaternion.Slerp(startRot, potCameraPoint.rotation, t);
            yield return null;
        }

        sceneCamera.transform.position = potCameraPoint.position;
        sceneCamera.transform.rotation = potCameraPoint.rotation;

        SetBowlPhysicsKinematic(false);

        BeginPourInput();
    }

    private void SetBowlPhysicsKinematic(bool kinematic)
    {
        Rigidbody[] allRigidbodies = bowlParticleParent.GetComponentsInChildren<Rigidbody>(true);
        foreach(var rb in allRigidbodies)
        {
            rb.isKinematic = kinematic;
        }
    }

    private void BeginPourInput()
    {
        remainingParticles = bowlParticleParent.childCount;
        isPouring = true;
        pourArrowUI.gameObject.SetActive(true);
    }

    private void Update()
    {
        if (!isPouring) return;

        if (!hasTilted)
        {
            if (Input.GetMouseButtonDown(0))
            {
                swipeStartPos = Input.mousePosition;
                isTracking = true;
            }

            if (Input.GetMouseButtonUp(0) && isTracking)
            {
                isTracking = false;
                Vector2 endPos = Input.mousePosition;
                float deltaY = swipeStartPos.y - endPos.y;

                if (deltaY >= minSwipeDistance)
                {
                    hasTilted = true;
                    pourArrowUI.gameObject.SetActive(false);
                    StartCoroutine(TiltBowlFully());
                }
            }
        }
        else
        {
            CheckParticlesLeft();
        }
    }

    private IEnumerator TiltBowlFully()
    {
        float elapsed = 0f;
        Quaternion startRot = bowlPivot.localRotation;
        Quaternion targetRot = startRot * Quaternion.Euler(tiltAngle, 0f, 0f);

        while (elapsed < tiltDuration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / tiltDuration;
            bowlPivot.localRotation = Quaternion.Slerp(startRot, targetRot, t);
            yield return null;
        }

        bowlPivot.localRotation = targetRot;
    }

    private void CheckParticlesLeft()
    {
        if (isFinishing) return;

        int remaining = bowlParticleParent.GetComponentsInChildren<Rigidbody>(true).Length;

        if(remaining <= 0)
        {
            isFinishing = true;
            isPouring = false;
            StartCoroutine(FinishPouring());
        }
    }

    private IEnumerator FinishPouring()
    {
        yield return new WaitForSeconds(0.3f);

        SetBowlPhysicsKinematic(true);

        bowlPivot.position = bowlOriginalPosition.position;
        bowlPivot.rotation = bowlOriginalPosition.rotation;

        bowlVisualRoot.SetActive(false);

        isFinishing = false;
        hasTilted = false;
        isPouring = false;

        foreach (Transform child in bowlParticleParent)
            Destroy(child.gameObject);

        OnPourComplete?.Invoke();
    }
}
