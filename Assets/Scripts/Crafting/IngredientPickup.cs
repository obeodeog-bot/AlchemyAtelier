using UnityEngine;

public class IngredientPickup :MonoBehaviour
{
    [SerializeField] private IngredientData data;
    public IngredientData Data => data;

    public void SetData(IngredientData ingredientData)
    {
        data = ingredientData;
    }

}
