using Unity.Cinemachine;
using UnityEngine;

/// 조합대: 상호작용 시 고정 시점 카메라로 블렌딩하고 이동을 잠근다. (스킬 22)
/// 실제 조합 UI는 시스템 담당 팀원이 onEnter/onExit 이벤트로 연결.
public class CraftStation : MonoBehaviour, IInteractable
{
    [SerializeField] CinemachineCamera craftCam;
    [SerializeField] PlayerMovement player;
    [SerializeField] UnityEngine.Events.UnityEvent onEnter, onExit;
    bool inUse;

    public string Prompt => inUse ? "조합 종료" : "조합대 사용";
    public bool CanInteract => true;

    public void Interact(GameObject who) => SetUse(!inUse);

    void Update()
    {
        if (inUse && UnityEngine.InputSystem.Keyboard.current.escapeKey.wasPressedThisFrame) SetUse(false);
    }

    void SetUse(bool value)
    {
        inUse = value;
        craftCam.Priority = value ? 20 : 0;
        player.CanMove = !value;
        Cursor.lockState = value ? CursorLockMode.None : CursorLockMode.Locked;
        Cursor.visible = value;
        (value ? onEnter : onExit)?.Invoke();
    }
}
