using NUnit.Framework;
using System.Collections.Generic;
using Unity.VisualScripting.Antlr3.Runtime;
using UnityEngine;

[CreateAssetMenu(fileName = "PotionRecipe", menuName = "Alchemy/PotionRecipe")]
public class PotionRecipe : ScriptableObject
{
    public string potionName;
    public List<IngredientData> requiredIngredients;
    public GameObject potionPrefab;
    public Color potionColor;

    [Header("Codex")]
    public Sprite potionIllustration;
    public int sellPrice;
}
