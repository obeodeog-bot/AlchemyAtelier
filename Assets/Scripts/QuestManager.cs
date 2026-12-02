using UnityEngine;

public class QuestManager : MonoBehaviour
{
    public static QuestManager Instance;

    public QuestData currentQuest;   // 지금 수락한 의뢰 (없으면 비어 있음)

    void Awake() { Instance = this; }

    // 수락
    public void Accept(QuestData q)
    {
        currentQuest = q;
        GameManager.Instance.NotifyChanged();   // HUD 갱신
    }

    // 거절 또는 포기: 명성 변화만 적용
    public void Reject(QuestData q)
    {
        if (currentQuest == q) currentQuest = null;
        GameManager.Instance.ApplyChange(0, q.rejectReputation);
    }

    // 물약 전달: 성공하면 true
    public bool TryComplete(QuestData q)
    {
        if (currentQuest != q) return false;
        if (!PotionInventory.Instance.Has(q.requiredPotionId)) return false;

        PotionInventory.Instance.Remove(q.requiredPotionId);   // 물약 소모
        currentQuest = null;
        GameManager.Instance.ApplyChange(q.rewardGold, q.rewardReputation);   // 보상
        return true;
    }
}
