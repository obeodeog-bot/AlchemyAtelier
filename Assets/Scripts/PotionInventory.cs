using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

// 테스트용 임시 인벤토리
public class PotionInventory : MonoBehaviour
{
    public static PotionInventory Instance;
    public List<string> potions = new List<string>();

    void Awake() { Instance = this; }

    void Update()
    {
        // 테스트용 치트: P 키를 누르면 현재 의뢰에 필요한 물약을 얻음
        if (Keyboard.current.pKey.wasPressedThisFrame)
        {
            QuestData q = QuestManager.Instance.currentQuest;
            if (q != null) potions.Add(q.requiredPotionId);
        }
    }

    public bool Has(string id) { return potions.Contains(id); }
    public void Remove(string id) { potions.Remove(id); }
}
