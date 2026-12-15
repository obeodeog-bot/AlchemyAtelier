using UnityEngine;

public enum Alignment { Good, Neutral, Evil }   // 선 / 중립 / 악

[CreateAssetMenu(menuName = "Atelier/Quest")]
public class QuestData : ScriptableObject
{
    public string questId;             // 고유 번호 (예: Q001)
    public string title;               // 의뢰 제목 (HUD에 표시)
    public Alignment alignment;        // 의뢰 성향
    public string requiredPotionId;    // 필요한 물약 ID (인벤토리 ID와 완전히 같아야 함, 예: digestive)
    public string potionName;          // 화면에 표시할 물약 이름 (영어)
    public int rewardGold;             // 완료 시 골드
    public int rewardReputation;       // 완료 시 명성 변화
    public int rejectReputation;       // 거절/포기 시 명성 변화
}
