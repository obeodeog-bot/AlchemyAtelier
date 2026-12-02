using UnityEngine;

[CreateAssetMenu(fileName = "IngredientData", menuName = "Alchemy/Ingredient")]
public class IngredientData : ScriptableObject
{
    public string ingredientName;
    public Sprite icon;
    public int price;
    public int unlockLevel;
    public GameObject dropPrefab;
    public GameObject displayPrefab;
    public Color groundColor = Color.white;
}
