using System.Collections.Generic;
using UnityEngine;

public class WorkshopManager : MonoBehaviour
{
    public static WorkshopManager Instance;

    public GameObject defaultNpcPrefab;     // 대화에 프리팹이 없을 때 쓸 기본 NPC
    public DialogueData[] customers;        // 일반 손님 전체 (각 파일의 Day 값으로 일차가 정해짐)
    public DialogueData goodSpecial;        // 마지막 날 선한 특수 의뢰
    public DialogueData evilSpecial;        // 마지막 날 악한 특수 의뢰
    public int lastDay = 5;                 // 마지막 일차
    public int goodThreshold = 15;          // 이 명성 이상이면 선한 특수 의뢰
    public int evilThreshold = -15;         // 이 명성 이하이면 악한 특수 의뢰
    public Transform entrance, counter, exit;
    public float spawnInterval = 4f;        // 다음 손님이 올 때까지의 시간(초)

    public int ServedToday { get; set; }    // 오늘 응대한 손님 수

    float timer;
    bool hasCustomer;              // 지금 손님이 있는가
    bool ended;                    // 엔딩이 이미 나왔는가
    DialogueData currentSpecial;   // 특수 의뢰 진행 중이면 그 데이터

    void Awake() { Instance = this; }

    void Update()
    {
        if (hasCustomer || ended) return;
        if (DialogueManager.Instance.IsOpen) return;   // 대화창이 열려 있으면 대기

        timer += Time.deltaTime;
        if (timer < spawnInterval) return;
        timer = 0;

        SpawnNext();
    }

    List<DialogueData> TodayList()
    {
        List<DialogueData> list = new List<DialogueData>();
        foreach (DialogueData c in customers)
            if (c.day == GameManager.Instance.day) list.Add(c);
        return list;
    }

    void SpawnNext()
    {
        List<DialogueData> list = TodayList();
        if (ServedToday >= list.Count) { EndDay(); return; }
        Spawn(list[ServedToday]);
    }

    void Spawn(DialogueData d)
    {
        GameObject prefab = (d.npcPrefab != null) ? d.npcPrefab : defaultNpcPrefab;
        GameObject go = Instantiate(prefab, entrance.position, entrance.rotation);
        NpcController npc = go.GetComponent<NpcController>();
        npc.dialogue = d;
        npc.counterPoint = counter;
        npc.exitPoint = exit;
        hasCustomer = true;
    }

    void EndDay()
    {
        GameManager gm = GameManager.Instance;
        if (gm.day < lastDay)
        {
            gm.day++;
            ServedToday = 0;
            gm.NotifyChanged();
            SaveManager.Instance.Save();
            DialogueManager.Instance.ShowMessage("", "Day " + gm.day + " begins.");
        }
        else
        {
            StartFinalPhase();
        }
    }

    // 마지막 날 일과가 끝났을 때: 명성으로 특수 의뢰를 정함
    void StartFinalPhase()
    {
        int rep = GameManager.Instance.reputation;

        if (rep >= goodThreshold && goodSpecial != null) currentSpecial = goodSpecial;
        else if (rep <= evilThreshold && evilSpecial != null) currentSpecial = evilSpecial;
        else { Finish(EndingType.Neutral); return; }   // 기준 미충족: 중립

        Spawn(currentSpecial);
    }

    // NpcController가 손님이 떠났을 때 호출
    public void OnCustomerGone(NpcController npc)
    {
        hasCustomer = false;

        if (currentSpecial != null)
        {
            // 특수 의뢰를 완료했으면 선/악, 못 했으면 중립
            Finish(npc.Completed ? currentSpecial.endingIfCompleted : EndingType.Neutral);
            return;
        }

        ServedToday++;
        SaveManager.Instance.Save();   // 손님이 떠날 때마다 자동 저장
    }

    void Finish(EndingType type)
    {
        ended = true;
        EndingManager.Instance.ShowEnding(type);
    }

    // 불러오기 직후 호출: 현재 손님을 지우고 상태 초기화
    public void ResetState()
    {
        foreach (NpcController n in FindObjectsByType<NpcController>(FindObjectsSortMode.None))
            Destroy(n.gameObject);
        hasCustomer = false;
        ended = false;
        currentSpecial = null;
        timer = 0;
    }
}
