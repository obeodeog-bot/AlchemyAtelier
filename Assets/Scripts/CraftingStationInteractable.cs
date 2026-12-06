using UnityEngine;

public class CraftingStationInteractable : MonoBehaviour, IInteractable
{
    [SerializeField] private CraftingStation station;
    private const int MinToStart = 3;

    public bool CanInteract
    {
        get
        {
            if (station == null) return false;
            if (station.IsCrafting) return false;
            return station.PlacedIngredients.Count >= MinToStart;
        }
    }

    public string Prompt => "[E] 제조 시작";

    public void Interact(GameObject who)
    {
        if (station != null)
            station.StartCraftingExternal();
    }
}
