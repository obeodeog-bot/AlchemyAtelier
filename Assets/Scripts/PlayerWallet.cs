using System;
using UnityEngine;

public class PlayerWallet : MonoBehaviour
{
    public static PlayerWallet Instance { get; private set; }

    public int Gold => GameManager.Instance != null ? GameManager.Instance.gold : 0;
    public int gold => Gold;
    public event Action<int> OnGoldChanged;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    private void Start()
    {
        if (GameManager.Instance != null)
            GameManager.Instance.OnStatsChanged += HandleStatsChanged;

        OnGoldChanged?.Invoke(Gold);
    }

    private void OnDestroy()
    {
        if (GameManager.Instance != null)
            GameManager.Instance.OnStatsChanged -= HandleStatsChanged;
    }

    private void HandleStatsChanged()
    {
        OnGoldChanged?.Invoke(Gold);
    }

    public bool TrySpend(int amount)
    {
        if (amount < 0)
        {
            return false;
        }

        if (GameManager.Instance == null)
        {
            Debug.LogWarning("GameManager.Instance가 없습니다");
            return false;
        }

        if (GameManager.Instance.gold < amount)
        {
            return false;
        }

        GameManager.Instance.ApplyChange(-amount, 0);
        return true;
    }

    public void AddGold(int amount)
    {
        if (amount < 0 || GameManager.Instance == null) return;
        GameManager.Instance.ApplyChange(amount, 0);
    }

}
