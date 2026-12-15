using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class PotionInventory : MonoBehaviour
{
    public static PotionInventory Instance;
    public List<string> potions = new List<string>();

    void Awake() { Instance = this; }

    void Update()
    {
        if (Keyboard.current.pKey.wasPressedThisFrame)
        {
            QuestData q = QuestManager.Instance.currentQuest;
            if (q != null) Add(q.requiredPotionId);
        }
    }

    // 물약 획득 (줍기 코드에서 이 함수를 호출)
    public void Add(string id)
    {
        potions.Add(id);
        Debug.Log($"물약 획득: '{id}' (보유 {potions.Count}개)");
    }

    public bool Has(string id) { return potions.Contains(id); }
    public void Remove(string id) { potions.Remove(id); }

    // 가지고 있으면 1개 소비하고 true, 없으면 false
    public bool TryConsume(string id)
    {
        if (!potions.Remove(id)) return false;
        Debug.Log($"물약 사용: '{id}' (보유 {potions.Count}개)");
        return true;
    }
}