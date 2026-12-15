using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class PlayerMovement : MonoBehaviour
{
    [Header("Movement Settings")]
    [SerializeField] InputActionReference move;
    [SerializeField] InputActionReference sprint;
    [SerializeField] InputActionReference jump;
    [SerializeField] float walkSpeed = 2.8f;
    [SerializeField] float runSpeed = 5.2f;
    [SerializeField] float accel = 14f;
    [SerializeField] float gravity = -20f;
    [SerializeField] float jumpHeight = 1.2f;

    CharacterController cc;
    Vector3 vel;
    float yVel;

    // 외부(DialogueManager 등)에서 플레이어의 이동을 제어할 때 사용
    public bool CanMove { get; set; } = true;


    void Awake()
    {
        cc = GetComponent<CharacterController>();
    }

    void OnEnable()
    {
        move.action.Enable();
        sprint.action.Enable();
        jump.action.Enable();
    }

    void OnDisable()
    {
        move.action.Disable();
        sprint.action.Disable();
        jump.action.Disable();
        vel = Vector3.zero;
    }

    void Update()
    {
        // 1. 이동 가능 여부 체크 (CanMove 변수 + 일시정지 메뉴 상태)
        // DialogueManager.Instance.IsOpen 체크가 필요하면 여기에 추가 가능합니다.
        bool canAct = CanMove && !PauseMenu.IsPaused;

        // 2. 입력 값 읽기 (이동 불가능 상태면 0 반환)
        Vector2 input = canAct ? move.action.ReadValue<Vector2>() : Vector2.zero;

        // 3. 방향 계산
        Vector3 dir = transform.forward * input.y + transform.right * input.x;
        if (dir.sqrMagnitude > 1f) dir.Normalize();

        // 4. 속도 계산 (가속도 적용)
        float target = sprint.action.IsPressed() ? runSpeed : walkSpeed;
        vel = Vector3.MoveTowards(vel, dir * target, accel * Time.deltaTime);

        // 5. 중력 및 점프 처리
        if (cc.isGrounded && yVel < 0f)
        {
            yVel = -2f; // 바닥에 붙어있도록 살짝 누르는 힘
        }

        // 점프 (이동 가능할 때만)
        if (canAct && cc.isGrounded && jump.action.WasPressedThisFrame())
        {
            yVel = Mathf.Sqrt(jumpHeight * -2f * gravity);
        }

        // 중력 가속도 적용
        yVel += gravity * Time.deltaTime;

        // 6. 최종 이동 적용
        cc.Move((vel + Vector3.up * yVel) * Time.deltaTime);
    }
}
