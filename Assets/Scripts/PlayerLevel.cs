using System;
using UnityEngine;

public class PlayerLevel : MonoBehaviour
{
    public static PlayerLevel Instance { get; private set; }

    [SerializeField] private int startingLevel = 1;
    [SerializeField] private int maxLevel = 5;

    public int CurrentLevel { get; private set; }

    public event Action<int> OnLevelChanged;

    private void Awake()
    {
        if(Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        CurrentLevel = startingLevel;
    }

    private void Start()
    {
        OnLevelChanged?.Invoke(CurrentLevel);
    }
    public void LevelUp(int amount = 1)
    {
        CurrentLevel = Mathf.Min(CurrentLevel + amount, maxLevel);
        OnLevelChanged?.Invoke(CurrentLevel);
    }

    public bool IsUnlocked(int requiredLevel)
    {
        return CurrentLevel >= requiredLevel;
    }

    [ContextMenu("Level Up (Test)")]
    private void DebugLevelUp() => LevelUp();
}
