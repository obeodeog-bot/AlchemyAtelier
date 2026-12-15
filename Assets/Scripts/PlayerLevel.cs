using System;
using UnityEngine;

public class PlayerLevel : MonoBehaviour
{
    public static PlayerLevel Instance { get; private set; }

    public int CurrentLevel => GameManager.Instance != null ? GameManager.Instance.day : 1;
    public event Action<int> OnLevelChanged;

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

        OnLevelChanged?.Invoke(CurrentLevel);
    }

    private void OnDestroy()
    {
        if (GameManager.Instance != null)
            GameManager.Instance.OnStatsChanged -= HandleStatsChanged;
    }

    private void HandleStatsChanged()
    {
        OnLevelChanged?.Invoke(CurrentLevel);
    }

    public bool IsUnlocked(int requiredLevel)
    {
        return CurrentLevel >= requiredLevel;
    }
}
