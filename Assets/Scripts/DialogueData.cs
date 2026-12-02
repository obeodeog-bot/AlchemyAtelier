using UnityEngine;

public enum EndingType { Good, Neutral, Evil }

[System.Serializable]
public class Choice
{
    public string text;          // 버튼에 표시할 글
    public int nextIndex = -1;   // 다음 대사 번호 (-1이면 대화 종료)
    public bool acceptQuest;     // 수락 버튼이면 체크
    public bool rejectQuest;     // 거절 버튼이면 체크
}

[System.Serializable]
public class DialogueLine
{
    public string speaker;
    [TextArea] public string text;
    public Choice[] choices;     // 비어 있으면 스페이스바로 다음 대사로 넘어감
}

[CreateAssetMenu(menuName = "Atelier/Dialogue")]
public class DialogueData : ScriptableObject
{
    public string npcName;
    public GameObject npcPrefab;           // 이 손님의 모델 프리팹 (비우면 기본 프리팹 사용)
    public int day = 1;                    // 몇 일차에 오는 손님인가 (특수 의뢰는 0)
    public EndingType endingIfCompleted;   // 특수 의뢰 전용: 완료 시 엔딩
    public DialogueLine[] lines;
    public QuestData quest;
    [TextArea] public string completeText = "Thank you so much!";
    [TextArea] public string missingText = "You don't have the potion yet...";
}
