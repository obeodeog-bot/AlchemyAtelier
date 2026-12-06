using UnityEngine;

public class CraftingStationInteractable : MonoBehaviour, IInteractable
{
    [SerializeField] private CraftingStation station;
    private const int MinToStart = 3;

    public bool CanInteract()
    {
        if (station == null) return false;
        if (station.IsCrafting) return false;
        return station.PlacedIngredients.Count >= MinToStart;
    }
    public void Interact()
    {
        if(station != null)
            station.StartCraftingExternal();
    }
    public string GetPromptText() => "[E] 제조 시작";
    public Transform GetTransform() => transform;
}
