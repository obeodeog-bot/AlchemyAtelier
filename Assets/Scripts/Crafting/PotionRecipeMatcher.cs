using System.Collections.Generic;
using UnityEngine;

public static class PotionRecipeMatcher
{
    public static PotionRecipe FindMatch(List<IngredientData> placed, List<PotionRecipe> allRecipes)
    {
        foreach (var recipe in allRecipes)
        {
            if (IsExactMatch(placed, recipe.requiredIngredients))
                return recipe;
        }
        return null;
    }

    private static bool IsExactMatch(List<IngredientData> a, List<IngredientData> b)
    {
        if (a.Count != b.Count) return false;
        var aCopy = new List<IngredientData>(a);
        foreach (var item in b)
        {
            if (!aCopy.Remove(item)) return false;
        }
        return aCopy.Count == 0;
    }
}
