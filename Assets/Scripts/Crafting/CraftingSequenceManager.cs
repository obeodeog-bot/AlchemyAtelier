using System.Collections.Generic;
using UnityEngine;

public class CraftingSequenceManager : MonoBehaviour
{
    [SerializeField] private CraftingStation station;
    [SerializeField] private CraftingCameraController cameraController;
    [SerializeField] private DropToPlateSequence dragToPlateSequence;
    [SerializeField] private PestleGrindingSequence pestleGrindingSequence;
    [SerializeField] private PourIntoPotSequence pourIntoPotSequence;
    [SerializeField] private PourIntoPotSequence pourSequence;
    [SerializeField] private HeatingSequence heatingSequence;

    private List<IngredientData> currentPlacedIngredients;
    [SerializeField] private Transform finalPotionSpawnPoint;

    private void OnEnable()
    {
        station.OnCraftingStarted += HandleCraftingStarted;
        dragToPlateSequence.OnAllIngredientsPlated += HandleIngredientsPlated;
        pestleGrindingSequence.OnGrindingComplete += HandleGrindingComplete;
        pourSequence.OnPourComplete += HandlePourComplete;
        heatingSequence.OnHeatingComplete += HandleHeatingComplete;
    }

    private void OnDisable()
    {
        station.OnCraftingStarted -= HandleCraftingStarted;
        dragToPlateSequence.OnAllIngredientsPlated -= HandleIngredientsPlated;
        pestleGrindingSequence.OnGrindingComplete -= HandleGrindingComplete;
        pourSequence.OnPourComplete -= HandlePourComplete;
        heatingSequence.OnHeatingComplete -= HandleHeatingComplete;
    }

    private void HandleCraftingStarted()
    {
        CursorStateHelper.SetUIMode(true);

        currentPlacedIngredients = new List<IngredientData>(station.PlacedIngredients);
        List<GameObject> existingPreviewObjects = new List<GameObject>(station.PreviewObjects);

        cameraController.TransitionToTopDown(onComplete: () =>
        {
            dragToPlateSequence.StartSequence(currentPlacedIngredients, existingPreviewObjects);
        });
    }

    private void HandleIngredientsPlated(List<(GameObject obj, IngredientData data)> bowlIngredients)
    {
        pestleGrindingSequence.StartGrinding(bowlIngredients.Count, bowlIngredients);
    }

    private void HandleGrindingComplete()
    {
        pourIntoPotSequence.StartSequence();
    }

    private void HandlePourComplete()
    {
        heatingSequence.StartSequence(currentPlacedIngredients);
    }

    private void HandleHeatingComplete(PotionRecipe matchedRecipe)
    {
        cameraController.ReturnToOriginal(onComplete: () =>
        {
            if (matchedRecipe != null)
            {
                Instantiate(matchedRecipe.potionPrefab, finalPotionSpawnPoint.position, Quaternion.identity);
            }

            station.ResetStation();
            CursorStateHelper.SetUIMode(false);
        });
    }

}
