using System;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class DialogueManager : MonoBehaviour
{
    public static DialogueManager Instance;

    [SerializeField] GameObject panel;
    [SerializeField] TMP_Text speakerText;
    [SerializeField] TMP_Text bodyText;
    [SerializeField] Transform choiceContainer;
    [SerializeField] Button choiceButtonPrefab;

    DialogueData current;   // 진행 중인 대화
    int index;              // 현재 대사 번호
    Action onClosed;        // 대화가 끝나면 실행할 함수
    bool messageMode;       // 한 줄짜리 메시지 모드

    public bool IsOpen { get { return panel.activeSelf; } }

    void Awake()
    {
        Instance = this;
        panel.SetActive(false);
    }

    public void StartDialogue(DialogueData data, Action closed = null)
    {
        current = data;
        onClosed = closed;
        messageMode = false;
        Open();
        Show(0);
    }

    // 한 줄 메시지 (완료 대사, 물약 없음, 일차 알림 등)
    public void ShowMessage(string speaker, string text, Action closed = null)
    {
        onClosed = closed;
        messageMode = true;
        Open();
        ClearChoices();
        speakerText.text = speaker;
        bodyText.text = text;
    }

    void Open()
    {
        panel.SetActive(true);
        // 버튼을 마우스로 누르려면 커서가 보여야 함
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    void Show(int i)
    {
        if (i < 0 || i >= current.lines.Length) { End(); return; }

        index = i;
        DialogueLine line = current.lines[i];
        speakerText.text = line.speaker;
        bodyText.text = line.text;
        ClearChoices();

        if (line.choices == null) return;
        foreach (Choice c in line.choices)
        {
            Button btn = Instantiate(choiceButtonPrefab, choiceContainer);
            btn.GetComponentInChildren<TMP_Text>().text = c.text;
            Choice captured = c;   // 버튼마다 자기 선택지를 기억하게 하는 복사본
            btn.onClick.AddListener(() => OnChoice(captured));
        }
    }

    void OnChoice(Choice c)
    {
        QuestData q = current.quest;
        if (c.acceptQuest && q != null) QuestManager.Instance.Accept(q);
        if (c.rejectQuest && q != null) QuestManager.Instance.Reject(q);
        Show(c.nextIndex);
    }

    void Update()
    {
        if (!IsOpen) return;
        if (!Keyboard.current.spaceKey.wasPressedThisFrame) return;

        if (messageMode) { End(); return; }

        DialogueLine line = current.lines[index];
        bool noChoices = (line.choices == null || line.choices.Length == 0);
        if (noChoices) Show(index + 1);   // 선택지가 있으면 버튼을 눌러야 함
    }

    void End()
    {
        panel.SetActive(false);
        ClearChoices();
        Action cb = onClosed;
        onClosed = null;
        if (cb != null) cb();
    }

    void ClearChoices()
    {
        foreach (Transform t in choiceContainer) Destroy(t.gameObject);
    }
}
