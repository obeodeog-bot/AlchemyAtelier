using System;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class DialogueManager : MonoBehaviour
{
    public static DialogueManager Instance;

    [SerializeField] GameObject panel;
    [SerializeField] TMP_Text speakerText;
    [SerializeField] TMP_Text bodyText;

    DialogueData current;   // 진행 중인 대화
    int index;              // 현재 대사 번호
    Action onClosed;        // 대화가 끝나면 실행할 함수
    bool messageMode;       // 한 줄짜리 메시지 모드
    bool uiModeOn;          // CursorStateHelper에 열림을 알렸는가
    int openedFrame = -1;   // 창이 열린 프레임 (같은 프레임의 키 입력 무시용)

    Choice acceptChoice;    // E 키에 연결된 선택지
    Choice rejectChoice;    // Q 키에 연결된 선택지

    public bool IsOpen { get { return panel.activeSelf; } }

    void Awake()
    {
        Instance = this;
        panel.SetActive(false);
    }

    void OnDisable()
    {
        SetCursorMode(false);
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
        acceptChoice = null;
        rejectChoice = null;
        Open();
        speakerText.text = speaker;
        bodyText.text = text + "\n\n<size=70%>[E / Space] 닫기</size>";
    }

    void Open()
    {
        panel.SetActive(true);
        openedFrame = Time.frameCount;
        SetCursorMode(true);
    }

    void SetCursorMode(bool open)
    {
        if (uiModeOn == open) return;
        uiModeOn = open;
        CursorStateHelper.SetUIMode(open);
    }

    void Show(int i)
    {
        if (i < 0 || i >= current.lines.Length) { End(); return; }

        index = i;
        DialogueLine line = current.lines[i];
        speakerText.text = line.speaker;

        acceptChoice = null;
        rejectChoice = null;

        bool hasChoices = (line.choices != null && line.choices.Length > 0);
        if (!hasChoices)
        {
            bodyText.text = line.text + "\n\n<size=70%>[E / Space] next</size>";
            return;
        }

        // E = 수락 선택지, Q = 거절 선택지
        foreach (Choice c in line.choices)
        {
            if (c.acceptQuest && acceptChoice == null) acceptChoice = c;
            else if (c.rejectQuest && rejectChoice == null) rejectChoice = c;
        }
        // 수락/거절 표시가 없으면 순서대로 (첫 번째 = E, 두 번째 = Q)
        if (acceptChoice == null) acceptChoice = line.choices[0];
        if (rejectChoice == null && line.choices.Length > 1)
            rejectChoice = (line.choices[0] == acceptChoice) ? line.choices[1] : line.choices[0];

        string hint = "\n\n<size=70%>[E] " + acceptChoice.text;
        if (rejectChoice != null) hint += "     [Q] " + rejectChoice.text;
        hint += "</size>";
        bodyText.text = line.text + hint;
    }

    void OnChoice(Choice c)
    {
        QuestData q = current.quest;
        if (c.acceptQuest && q != null) QuestManager.Instance.Accept(q);
        if (c.rejectQuest && q != null) QuestManager.Instance.Reject(q);
        Show(c.nextIndex);
    }

    // NpcController.Update 이후에 실행되도록 LateUpdate 사용
    // (같은 프레임에 E가 대화 닫기와 NPC 상호작용으로 두 번 쓰이는 것을 방지)
    void LateUpdate()
    {
        if (!IsOpen) return;
        if (Time.frameCount == openedFrame) return;   // 창을 연 그 프레임의 키 입력은 무시

        Keyboard k = Keyboard.current;
        if (k == null) return;

        bool e = k.eKey.wasPressedThisFrame;
        bool q = k.qKey.wasPressedThisFrame;
        bool space = k.spaceKey.wasPressedThisFrame;

        if (messageMode)
        {
            if (e || space) End();
            return;
        }

        if (acceptChoice != null || rejectChoice != null)
        {
            if (e && acceptChoice != null) OnChoice(acceptChoice);
            else if (q && rejectChoice != null) OnChoice(rejectChoice);
            return;
        }

        // 선택지가 없는 대사: E 또는 스페이스로 다음 대사
        if (e || space) Show(index + 1);
    }

    void End()
    {
        panel.SetActive(false);
        SetCursorMode(false);

        Action cb = onClosed;
        onClosed = null;
        if (cb != null) cb();
    }
}