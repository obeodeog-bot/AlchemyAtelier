using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class ShopManager : MonoBehaviour
{
  public static ShopManager Instance { get; private set; }

    [Header("Panel")]
    [SerializeField] private GameObject shopPanel;

    [Header("Header / Footer UI")]
    [SerializeField] private TMP_Text goldText;
    [SerializeField] private TMP_Text totalPriceText;

    [Header("Ingredients")]
    [SerializeField] private List<IngredientData> ingredientDataList;
    [SerializeField] private Transform slotParent;
    [SerializeField] private IngredientSlotUI slotPrefab;

    [Header("Drop")]
    [SerializeField] private Transform dropPoint;
    [SerializeField] private float dropScatterRadius = 0.5f;

    private readonly List<IngredientSlotUI> slots = new List<IngredientSlotUI>();
    private bool isOpen;

    private void Awake()
    {
        Instance = this;
    }
    private void Start()
    {
        BuildSlots();
        PlayerWallet.Instance.OnGoldChanged += UpdateGoldText;
        UpdateGoldText(PlayerWallet.Instance.gold);
        CloseShop();
    }

    private void Update()
    {
        if (Keyboard.current != null && Keyboard.current.qKey.wasPressedThisFrame)
        {
            if (isOpen) CloseShop();
            else OpenShop();
        }
    }

    private void BuildSlots()
    {
        foreach (var data in ingredientDataList)
        {
            IngredientSlotUI slot = Instantiate(slotPrefab, slotParent);
            slot.Setup(data, PlayerLevel.Instance.CurrentLevel);
            slot.OnQuantityChanged += RecalculateTotal;
            slots.Add(slot);
        }
    }

    public void OpenShop()
    {
        isOpen = true;
        shopPanel.SetActive(true);

        foreach (var slot in slots)
            slot.RefreshLockState(PlayerLevel.Instance.CurrentLevel);

        RecalculateTotal();
    }

    public void CloseShop()
    {
        isOpen = false;
        shopPanel.SetActive(false);
    }
    private void RecalculateTotal()
    {
        int total = 0;
        foreach (var slot in slots)
            total += slot.GetSubtotal();

        totalPriceText.text = total.ToString();
    }

    private void UpdateGoldText(int gold)
    {
        goldText.text = gold.ToString();
    }

    public void OnConfirmPurchase()
    {
        int total = 0;
        foreach (var slot in slots)
            total += slot.GetSubtotal();

        if (total <= 0) return;

        if (!PlayerWallet.Instance.TrySpend(total))
        {
            Debug.Log("골드 부족으로 구매 실패");
            return;
        }

        SpawnPurchasedItems();
        ResetAllSlots();
        RecalculateTotal();
        CloseShop();
    }

    private void SpawnPurchasedItems()
    {
        foreach (var slot in slots)
        {
            if (slot.Quantity <= 0 || slot.Data.dropPrefab == null) continue;

            for(int i = 0; i<slot.Quantity; i++)
            {
                Vector3 offset = new Vector3(
                    Random.Range(-dropScatterRadius, dropScatterRadius), 0f,
                    Random.Range(-dropScatterRadius, dropScatterRadius));

                Instantiate(slot.Data.dropPrefab, dropPoint.position + offset, Quaternion.identity);
            }
        }
    }

    private void ResetAllSlots()
    {
        foreach (var slot in slots)
            slot.ResetQuantity();
    }
}
