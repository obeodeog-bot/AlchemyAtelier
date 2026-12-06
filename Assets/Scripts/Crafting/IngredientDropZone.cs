using UnityEngine;

public class IngredientDropZone : MonoBehaviour
{
    [SerializeField] private CraftingStation station;
    [SerializeField] private float consumeDelay = 0.1f;

    private void OnTriggerEnter(Collider other)
    {
        IngredientPickup pickup = other.GetComponent<IngredientPickup>();
        if (pickup == null || pickup.Data == null) return;

        bool added = station.TryAddIngredient(pickup.Data);

        if (added)
        {
            if (consumeDelay > 0f)
                Destroy(other.gameObject, consumeDelay);
            else
                Destroy(other.gameObject);
        }
    }

}
