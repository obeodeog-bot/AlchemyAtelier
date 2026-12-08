using System.Collections.Generic;
using TMPro;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.UI;

public class PotionCodexUI : MonoBehaviour
{
    [SerializeField] private GameObject codexPanel;
    [SerializeField] private List<PotionRecipe> allRecipes;

    [Header("왼쪽 목차")]
    [SerializeField] private Transform listContentParent; // ScrollView Content
    [SerializeField] private CodexListItemUI listItemPrefab;

    [Header("오른쪽 상세")]
    [SerializeField] private Image potionIllustrationImage;
    [SerializeField] private TMP_Text potionNameText;
    [SerializeField] private TMP_Text sellPriceText;
    [SerializeField] private Transform ingredientIconParent;
    [SerializeField] private Image ingredientIconPrefab;

    [SerializeField] private CinemachineInputAxisController cameraInput;

    public bool IsOpen { get; private set; }

    private readonly List<CodexListItemUI> listItems = new();
    private PotionRecipe currentSelected;

    private void Start()
    {
        BuildList();
        codexPanel.SetActive(false);
    }

    private void BuildList()
    {
        foreach (var recipe in allRecipes)
        {
            CodexListItemUI item = Instantiate(listItemPrefab, listContentParent);
            item.Setup(recipe, OnRecipeSelected);
            listItems.Add(item);
        }
    }

    public void Toggle()
    {
        if (IsOpen) Close();
        else Open();
    }

    public void Open()
    {
        IsOpen = true;
        codexPanel.SetActive(true);
        CursorStateHelper.SetUIMode(true);

        if (allRecipes.Count > 0)
            OnRecipeSelected(allRecipes[0]);
    }

    public void Close()
    {
        IsOpen = false;
        codexPanel.SetActive(false);
        CursorStateHelper.SetUIMode(false);
    }

    private void OnRecipeSelected(PotionRecipe recipe)
    {
        SFXManager.Instance.Play(SFXType.CodexSelect);
        currentSelected = recipe;

        potionIllustrationImage.sprite = recipe.potionIllustration;
        potionNameText.text = recipe.potionName;
        sellPriceText.text = recipe.sellPrice.ToString();

        foreach (Transform child in ingredientIconParent)
            Destroy(child.gameObject);

        foreach (var ingredient in recipe.requiredIngredients)
        {
            Image icon = Instantiate(ingredientIconPrefab, ingredientIconParent);
            icon.sprite = ingredient.icon;
        }

        foreach (var item in listItems)
            item.SetSelected(item.Recipe == recipe);
    }

}
