using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class PlayerMovement : MonoBehaviour
{
    [SerializeField] InputActionReference move, sprint, jump;
    [SerializeField] float walkSpeed = 2.8f, runSpeed = 5.2f;
    [SerializeField] float accel = 14f, gravity = -20f, jumpHeight = 1.2f;

    CharacterController cc;
    Vector3 vel; float yVel;

    public bool CanMove { get; set; } = true;

    void Awake() { cc = GetComponent<CharacterController>(); }
    void OnEnable() { move.action.Enable(); sprint.action.Enable(); jump.action.Enable(); }
    void OnDisable() { move.action.Disable(); sprint.action.Disable(); jump.action.Disable(); vel = Vector3.zero; }

    void Update()
    {
        bool canAct = CanMove && !PauseMenu.IsPaused;
        Vector2 input = canAct ? move.action.ReadValue<Vector2>() : Vector2.zero;

        Vector3 dir = transform.forward * input.y + transform.right * input.x;
        if (dir.sqrMagnitude > 1f) dir.Normalize();

        float target = sprint.action.IsPressed() ? runSpeed : walkSpeed;
        vel = Vector3.MoveTowards(vel, dir * target, accel * Time.deltaTime);

        if (cc.isGrounded && yVel < 0f) yVel = -2f;
        if (canAct && cc.isGrounded && jump.action.WasPressedThisFrame())
            yVel = Mathf.Sqrt(jumpHeight * -2f * gravity);
        yVel += gravity * Time.deltaTime;

        cc.Move((vel + Vector3.up * yVel) * Time.deltaTime);
    }
}
