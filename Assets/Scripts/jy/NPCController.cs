using UnityEngine;
using UnityEngine.AI;
using UnityEngine.InputSystem;

public class NpcController : MonoBehaviour
{
    enum State { WalkingIn, WaitingAtCounter, Leaving }

    // 아래 3개는 WorkshopManager가 자동으로 넣어 줌
    public DialogueData dialogue;
    public Transform counterPoint;
    public Transform exitPoint;

    public float interactDistance = 15f;
    public bool useOwnInput = true;   // false: A 담당의 상호작용 시스템이 Interact()를 호출

    public bool Completed { get; private set; }   // 의뢰를 완료했는가

    NavMeshAgent agent;
    Animator animator;
    bool hasWalkParam;
    Transform player;
    State state;
    bool questAccepted;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        animator = GetComponentInChildren<Animator>();
        if (animator != null)
            foreach (AnimatorControllerParameter ap in animator.parameters)
                if (ap.name == "IsWalking") hasWalkParam = true;

        GameObject p = GameObject.FindGameObjectWithTag("Player");
        if (p != null) player = p.transform;

        state = State.WalkingIn;
        agent.SetDestination(counterPoint.position);
    }

    void Update()
    {
        if (hasWalkParam)
            animator.SetBool("IsWalking", agent.velocity.magnitude > 0.3f);

        if (state == State.WalkingIn)
        {
            // 카운터에 도착했는지 확인
            if (!agent.pathPending && agent.remainingDistance <= agent.stoppingDistance + 0.1f)
                state = State.WaitingAtCounter;
        }
        else if (state == State.WaitingAtCounter)
        {
            FacePlayer();
            HandleInput();
        }
        else if (state == State.Leaving)
        {
            if (!agent.pathPending && agent.remainingDistance <= 0.5f)
            {
                WorkshopManager.Instance.OnCustomerGone(this);
                Destroy(gameObject);
            }
        }
    }

    // 플레이어 쪽으로 천천히 몸을 돌림
    void FacePlayer()
    {
        if (player == null) return;
        Vector3 dir = player.position - transform.position;
        dir.y = 0;   // 위아래로는 기울이지 않음
        if (dir.sqrMagnitude < 0.01f) return;
        Quaternion target = Quaternion.LookRotation(dir);
        transform.rotation = Quaternion.Slerp(transform.rotation, target, Time.deltaTime * 5f);
    }

    void HandleInput()
    {
        if (!useOwnInput) return;
        if (DialogueManager.Instance.IsOpen) return;
        if (player == null) return;
        if (Vector3.Distance(player.position, transform.position) > interactDistance) return;

        Keyboard k = Keyboard.current;
        if (questAccepted && k.qKey.wasPressedThisFrame) { Abandon(); return; }   // Q: 의뢰 포기
        if (k.eKey.wasPressedThisFrame) Interact();                               // E: 대화/전달
    }

    // A 담당의 상호작용 시스템에서 이 함수를 호출해도 됨
    public void Interact()
    {
        if (state != State.WaitingAtCounter) return;
        DialogueManager dm = DialogueManager.Instance;
        if (dm.IsOpen) return;

        QuestData q = dialogue.quest;

        if (!questAccepted)
        {
            // 처음 대화: 선택지에서 수락/거절
            dm.StartDialogue(dialogue, AfterFirstDialogue);
        }
        else if (QuestManager.Instance.TryComplete(q))
        {
            // 물약 전달 성공
            Completed = true;
            dm.ShowMessage(dialogue.npcName, dialogue.completeText, Leave);
        }
        else
        {
            // 물약이 없음
            dm.ShowMessage(dialogue.npcName, dialogue.missingText);
        }
    }

    void AfterFirstDialogue()
    {
        if (QuestManager.Instance.currentQuest == dialogue.quest)
            questAccepted = true;   // 수락: 물약을 가져올 때까지 기다림
        else
            Leave();                // 거절: 떠남
    }

    void Abandon()
    {
        QuestManager.Instance.Reject(dialogue.quest);   // 포기 패널티 적용
        DialogueManager.Instance.ShowMessage(dialogue.npcName, "I see... Never mind, then.", Leave);
    }

    void Leave()
    {
        state = State.Leaving;
        agent.SetDestination(exitPoint.position);
    }
}
