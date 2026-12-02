using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class IngredientSlotUI : MonoBehaviour
{
    [Header("Data")]
    [SerializeField] private IngredientData data;

    [Header("UI References")]
    [SerializeField] private Image iconImage;
    [SerializeField] private TMP_Text nameText;
    [SerializeField] private TMP_Text costText;
    [SerializeField] private TMP_Text quantityText;
    [SerializeField] private TMP_Text priceText;
    [SerializeField] private Button minusButton;
    [SerializeField] private Button plusButton;
    [SerializeField] private GameObject lockOverlay;

    public IngredientData Data => data;
    public int Quantity { get; private set; }
    public bool IsUnlocked { get; private set; }

    public event Action OnQuantityChanged;

    private void Awake()
    {
        minusButton.onClick.AddListener(OnMinus);
        plusButton.onClick.AddListener(OnPlus);
    }

    public void Setup(IngredientData ingredientData, int playerLevel)
    {
        data = ingredientData;
        Quantity = 0;

        iconImage.sprite = data.icon;
        nameText.text = data.ingredientName;
        costText.text = $"{data.price}G";

        RefreshLockState(playerLevel);
        UpdateDisplay();
    }

    public void RefreshLockState(int playerLevel)
    {
        IsUnlocked = playerLevel >= data.unlockLevel;
        lockOverlay.SetActive(!IsUnlocked);

        minusButton.interactable = IsUnlocked && Quantity > 0;
        plusButton.interactable = IsUnlocked;
    }

    private void OnPlus()
    {
        if (!IsUnlocked) return;
        Quantity++;
        SFXManager.Instance.Play(SFXType.ButtonPlusMinus);
        UpdateDisplay();
        OnQuantityChanged?.Invoke();
    }
    
    private void OnMinus()
    {
        if (!IsUnlocked || Quantity <= 0) return;
        Quantity--;
        SFXManager.Instance.Play(SFXType.ButtonPlusMinus);
        UpdateDisplay();
        OnQuantityChanged?.Invoke();
    }

    private void UpdateDisplay()
    {
        quantityText.text = Quantity.ToString();
        priceText.text = (Quantity * data.price).ToString();
        minusButton.interactable = IsUnlocked && Quantity > 0;
    }

    public int GetSubtotal() => Quantity * (data != null ? data.price : 0);

    public void ResetQuantity()
    {
        Quantity = 0;
        UpdateDisplay();
    }
}
