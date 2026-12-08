using System;
using System.Collections;
using System.Collections.Generic;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.Rendering;

public class CraftingStation : MonoBehaviour
{
    private const int MaxSlots = 4;
    private const int MinToStart = 3;

    [SerializeField] private Transform dropZoneA;
    [SerializeField] private float interactRange = 3f;
    [SerializeField] private Transform player;

    [SerializeField] private List<Transform> floatPoints;

    [SerializeField] private CinemachineInputAxisController cameraInput;
    [SerializeField] private PlayerMovement playerMovement;

    private readonly List<IngredientData> placedIngredients = new();
    private readonly List<GameObject> previewObjects = new();

    public IReadOnlyList<GameObject> PreviewObjects => previewObjects;
    public IReadOnlyList<IngredientData> PlacedIngredients => placedIngredients;
    public event Action<List<IngredientData>> OnIngredientChanged;
    public event Action OnCraftingStarted;

    private bool isCrafting;
    public bool IsCrafting => isCrafting;

    private void Update()
    {
        if (isCrafting) return;
        if (!IsPlayerNearBy()) return;
    }

    private bool IsPlayerNearBy()
    {
        if (player == null) return true;
        return Vector3.Distance(player.position, transform.position) <= interactRange;
    }

    public bool TryAddIngredient(IngredientData data)
    {
        if (isCrafting) return false;
        if(placedIngredients.Count >= MaxSlots)
        {
            SFXManager.Instance.Play(SFXType.IngredientSlotFull);
            return false;
        }

        placedIngredients.Add(data);

        Transform point = floatPoints[placedIngredients.Count - 1];
        GameObject preview = Instantiate(data.displayPrefab, point.position, point.rotation);
        if(preview.TryGetComponent<Rigidbody>(out var rb))
        {
            rb.isKinematic = true;
            rb.useGravity = false;
        }
        previewObjects.Add(preview);

        SFXManager.Instance.Play(SFXType.IngredientAppearOnStation);
        StartCoroutine(PopInEffect(preview));

        OnIngredientChanged?.Invoke(placedIngredients);
        return true;
    }

    private void StartCrafting()
    {
        isCrafting = true;
        CursorStateHelper.SetUIMode(true, cameraInput);
        if (playerMovement != null)
            playerMovement.CanMove = false;
        OnCraftingStarted?.Invoke();
    }

    public void ResetStation()
    {
        placedIngredients.Clear();

        foreach (var obj in previewObjects)
            if (obj != null) Destroy(obj);
        previewObjects.Clear();

        isCrafting = false;
        CursorStateHelper.SetUIMode(false, cameraInput);
        if(playerMovement != null)
            playerMovement.CanMove = true;
        OnIngredientChanged?.Invoke(placedIngredients);
    }

    public void StartCraftingExternal()
    {
        if (isCrafting) return;
        if (placedIngredients.Count < MinToStart) return;
        SFXManager.Instance.Play(SFXType.CraftingStart);
        StartCrafting();
    }

    private IEnumerator PopInEffect(GameObject obj)
    {
        Vector3 targetScale = obj.transform.localScale;
        obj.transform.localScale = Vector3.zero;
        float duration = 0.2f;
        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            obj.transform.localScale = Vector3.Lerp(Vector3.zero, targetScale, elapsed / duration);
            yield return null;
        }
        obj.transform.localScale = targetScale;
    }

}
