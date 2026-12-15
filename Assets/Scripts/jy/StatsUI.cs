using TMPro;
using UnityEngine;

public class StatsUI : MonoBehaviour
{
    [SerializeField] TMP_Text text;

    void Start()
    {
        GameManager.Instance.OnStatsChanged += Refresh;   // 값이 바뀌면 Refresh 실행
        Refresh();
    }

    void OnDestroy()
    {
        if (GameManager.Instance != null)
            GameManager.Instance.OnStatsChanged -= Refresh;
    }

    void Refresh()
    {
        GameManager g = GameManager.Instance;
        string quest = "None";
        QuestData q = QuestManager.Instance.currentQuest;
        if (q != null) quest = q.title + " (Needs: " + q.potionName + ")";

        text.text = "Day " + g.day + "  Gold " + g.gold + "  Reputation " + g.reputation + "  Quest: " + quest;
    }
}
