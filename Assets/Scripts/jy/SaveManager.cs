using System.IO;
using UnityEngine;

[System.Serializable]
public class SaveData
{
    public int gold, reputation, day, servedToday;
    // 팀원 데이터(재료, 물약, 공방 단계 등)는 여기에 추가 (SaveData는 한 명만 수정)
}

public class SaveManager : MonoBehaviour
{
    public static SaveManager Instance;
    public static bool loadOnStart;   // 메인 메뉴의 "Continue" 버튼이 true로 바꾼 뒤 씬 이동

    string path;

    void Awake()
    {
        Instance = this;
        path = Path.Combine(Application.persistentDataPath, "save.json");
    }

    void Start()
    {
        if (loadOnStart) { loadOnStart = false; Load(); }
    }

    public bool HasSave() { return File.Exists(path); }

    public void Save()
    {
        GameManager gm = GameManager.Instance;
        SaveData data = new SaveData();
        data.gold = gm.gold;
        data.reputation = gm.reputation;
        data.day = gm.day;
        data.servedToday = WorkshopManager.Instance.ServedToday;

        File.WriteAllText(path, JsonUtility.ToJson(data, true));
    }

    public void Load()
    {
        if (!HasSave()) return;

        SaveData data = JsonUtility.FromJson<SaveData>(File.ReadAllText(path));
        GameManager gm = GameManager.Instance;
        gm.gold = data.gold;
        gm.reputation = data.reputation;
        gm.day = data.day;

        QuestManager.Instance.currentQuest = null;
        WorkshopManager.Instance.ResetState();
        WorkshopManager.Instance.ServedToday = data.servedToday;

        gm.NotifyChanged();
    }

    // "New Game" 버튼에서 호출
    public void DeleteSave()
    {
        if (File.Exists(path)) File.Delete(path);
    }
}
