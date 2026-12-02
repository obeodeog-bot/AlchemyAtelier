using System;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

public class CodexListItemUI : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerClickHandler
{
    [SerializeField] private TMP_Text nameText;

    public PotionRecipe Recipe { get; private set; }
    private Action<PotionRecipe> onClick;
    private bool isSelected;

    public void Setup(PotionRecipe recipe, Action<PotionRecipe> clickCallback)
    {
        Recipe = recipe;
        onClick = clickCallback;
        nameText.text = recipe.potionName;
        UpdateVisual();
    }

    public void SetSelected(bool selected)
    {
        isSelected = selected;
        UpdateVisual();
    }

    private void UpdateVisual()
    {
        nameText.fontStyle = isSelected ? FontStyles.Bold : FontStyles.Normal;
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        nameText.fontStyle |= FontStyles.Underline;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        nameText.fontStyle &= ~FontStyles.Underline;
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        onClick?.Invoke(Recipe);
    }
}
