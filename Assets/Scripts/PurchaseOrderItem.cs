using UnityEngine;

public class PurchaseOrderItem
{
    public IngredientData data;
    public int quantity;

    public PurchaseOrderItem(IngredientData data, int quantity)
    {
        this.data = data;
        this.quantity = quantity;
    }
}
