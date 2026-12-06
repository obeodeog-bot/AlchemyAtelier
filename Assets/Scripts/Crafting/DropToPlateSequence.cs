using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class IngredientFloatSlot
{
    public Transform floatPoint;
    public SwipeDirection requiredSwipe;
    public RectTransform arrowUI;
    [HideInInspector] public GameObject spawnedIngredientObj;
    [HideInInspector] public IngredientData ingredientData;
    [HideInInspector] public Vector3 bowlOffset;
    [HideInInspector] public bool isCompleted;
}

public class DropToPlateSequence : MonoBehaviour
{
    [SerializeField] private Camera sceneCamera; // 탑다운 연출 카메라
    [SerializeField] private SwipeInputDetector swipeDetector;
    [SerializeField] private Transform bowlCenter;
    [SerializeField] private float bowlSpreadRadius = 0.15f; // 재료 반경
    [SerializeField] private List<IngredientFloatSlot> allSlots;
    [SerializeField] private float moveDuration = 0.5f;
    [SerializeField] private AnimationCurve moveCurve = AnimationCurve.EaseInOut(0, 0, 1, 1);
    [SerializeField] private float arcHeight = 0.5f;

    [SerializeField] private GameObject bowlVisualRoot;

    [Header("스와이프 판정 범위")]
    [SerializeField] private float hitRadiusPixels = 150f;  // 시작 인정 위치 조절
    [SerializeField] private Vector2 arrowScreenOffset = new Vector2(0f, 60f);  // 재료에서 부터의 화살표 위치

    private List<IngredientFloatSlot> activeSlots;
    public event Action<List<(GameObject obj, IngredientData data)>> OnAllIngredientsPlated;

    private void OnEnable() => swipeDetector.OnSwipeDetected += HandleSwipe;
    private void OnDisable() => swipeDetector.OnSwipeDetected -= HandleSwipe;

    private void Update()
    {
        if (activeSlots == null) return;
        foreach(var slot in activeSlots)
        {
            if (slot.isCompleted || slot.spawnedIngredientObj == null) continue;

            Vector3 screenPos = sceneCamera.WorldToScreenPoint(slot.floatPoint.position);
            slot.arrowUI.position = (Vector2)screenPos + arrowScreenOffset;
        }
    }

    public void StartSequence(List<IngredientData> placedIngredients, List<GameObject> existingPreviewObjects)
    {
        activeSlots = new List<IngredientFloatSlot>();
        List<SwipeDirection> usedDirections = GetDirectionsForCount(placedIngredients.Count);

        bowlVisualRoot.SetActive(true);

        for (int i = 0; i < placedIngredients.Count; i++)
        {
            if (existingPreviewObjects == null || i >= existingPreviewObjects.Count || existingPreviewObjects[i] == null)
                continue;

            var slot = allSlots.Find(s => s.requiredSwipe == usedDirections[i]);
            if (slot == null) continue;

            slot.isCompleted = false;
            slot.ingredientData = placedIngredients[i];
            slot.spawnedIngredientObj = existingPreviewObjects[i];

            float angle = (360f / placedIngredients.Count) * i * Mathf.Deg2Rad;
            slot.bowlOffset = new Vector3(Mathf.Cos(angle) * bowlSpreadRadius, 0f, Mathf.Sin(angle) * bowlSpreadRadius);

            slot.arrowUI.gameObject.SetActive(true);
            activeSlots.Add(slot);
        }
    }

    private List<SwipeDirection> GetDirectionsForCount(int count)
    {
        switch (count)
        {
            case 2: return new List<SwipeDirection> { SwipeDirection.Left, SwipeDirection.Right };
            case 3: return new List<SwipeDirection> { SwipeDirection.Left, SwipeDirection.UpLeft, SwipeDirection.UpRight };
            case 4: return new List<SwipeDirection> { SwipeDirection.Left, SwipeDirection.UpLeft, SwipeDirection.UpRight, SwipeDirection.Right};
            default: return new List<SwipeDirection>();
        }
    }

    private void HandleSwipe(SwipeDirection dir, Vector2 startScreenPos)
    {
        IngredientFloatSlot matched = null;
        if (activeSlots == null) return;

        foreach(var slot in activeSlots)
        {
            if (slot.isCompleted || slot.requiredSwipe != dir) continue;
            if (slot.spawnedIngredientObj == null || sceneCamera == null) continue;

            Vector3 screenPos = sceneCamera.WorldToScreenPoint(slot.spawnedIngredientObj.transform.position);
            float distance = Vector2.Distance(startScreenPos, screenPos);

            if(distance <= hitRadiusPixels)
            {
                matched = slot;
                break;
            }
        }

        if (matched == null) return;

        matched.isCompleted = true;
        matched.arrowUI.gameObject.SetActive(false);
        StartCoroutine(MoveToBowl(matched));
    }

    private IEnumerator MoveToBowl(IngredientFloatSlot slot)
    {
        foreach (var col in slot.spawnedIngredientObj.GetComponentsInChildren<Collider>())
            col.enabled = false;

        Vector3 start = slot.floatPoint.position;
        Vector3 end = bowlCenter.position + slot.bowlOffset;
        float elapsed = 0f;

        while (elapsed < moveDuration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / moveDuration;
            float eased = moveCurve.Evaluate(t);

            Vector3 pos = Vector3.Lerp(start, end, eased);
            pos.y += Mathf.Sin(t * Mathf.PI) * arcHeight;
            slot.spawnedIngredientObj.transform.position = pos;
            slot.spawnedIngredientObj.transform.localScale = Vector3.Lerp(Vector3.one, Vector3.one * 0.6f, t);

            yield return null;
        }

        slot.spawnedIngredientObj.transform.position = end;

        SFXManager.Instance.Play(SFXType.IngredientDropIntoPot);

        if (activeSlots.TrueForAll(s => s.isCompleted))
        {
            var bowlIngredients = new List<(GameObject obj, IngredientData data)>();
            foreach (var s in activeSlots)
                bowlIngredients.Add((s.spawnedIngredientObj, s.ingredientData));
            OnAllIngredientsPlated?.Invoke(bowlIngredients);
        }
    }

}
