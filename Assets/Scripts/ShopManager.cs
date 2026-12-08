using System.Collections.Generic;
using TMPro;
using Unity.Cinemachine;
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

    [Header("Owl")]
    [SerializeField] private OwlDelivery owlPrefab;
    [SerializeField] private Transform owlSpawnPoint;
    [SerializeField] private Transform owlDeliveryPoint;

    [SerializeField] private CinemachineInputAxisController cameraInput;

    private readonly List<IngredientSlotUI> slots = new List<IngredientSlotUI>();
    private bool isOpen;
    public bool IsOpen => isOpen;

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
        if (isOpen) return;
        isOpen = true;
        shopPanel.SetActive(true);

        CursorStateHelper.SetUIMode(true);

        //CursorStateHelper.SetUIMode(true, cameraInput);

        foreach (var slot in slots)
            slot.RefreshLockState(PlayerLevel.Instance.CurrentLevel);

        RecalculateTotal();
    }

    public void CloseShop()
    {
        isOpen = false;
        shopPanel.SetActive(false);
        CursorStateHelper.SetUIMode(false);
        CursorStateHelper.SetUIMode(false, cameraInput);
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
            return;
        }

        SFXManager.Instance.Play(SFXType.ShopPurchaseComplete);
        List<PurchaseOrderItem> order = BuildOrder();
        SpawnOwl(order);

        ResetAllSlots();
        RecalculateTotal();
        CloseShop();
    }

    private List<PurchaseOrderItem> BuildOrder()
    {
        var order = new List<PurchaseOrderItem>();
        foreach(var slot in slots)
        {
            if (slot.Quantity > 0)
                order.Add(new PurchaseOrderItem(slot.Data, slot.Quantity));
        }
        return order;
    }

    private void SpawnOwl(List<PurchaseOrderItem> order)
    {
        OwlDelivery owl = Instantiate(owlPrefab, owlSpawnPoint.position, Quaternion.identity);
        owl.Init(owlSpawnPoint.position, owlDeliveryPoint.position, order);
    }

    private void ResetAllSlots()
    {
        foreach (var slot in slots)
            slot.ResetQuantity();
    }

}
