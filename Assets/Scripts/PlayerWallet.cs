using System;
using UnityEngine;

public class PlayerWallet : MonoBehaviour
{
    public static PlayerWallet Instance { get; private set; }

    [SerializeField] private int startingGold = 1000;
    public int gold { get; private set; }
    public event Action<int> OnGoldChanged;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        gold = startingGold;
    }

    private void Start()
    {
        OnGoldChanged?.Invoke(gold);
    }

    public bool TrySpend(int amount)
    {
        if(amount < 0)
        {
            Debug.LogWarning("TrySpend: 음수 금액 요청");
            return false;
        }
        if(gold < amount)
        {
            Debug.Log("자본 부족");
            return false;
        }

        gold -= amount;
        OnGoldChanged?.Invoke(gold);
        return true;
    }

    public void AddGold(int amount)
    {
        if (amount < 0) return;
        gold += amount;
        OnGoldChanged?.Invoke(gold);
    }

    [ContextMenu("Add 100 Gold(Test)")]
    private void DebugAddGold() => AddGold(100);

}
