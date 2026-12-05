using UnityEngine;

/// 서랍/상자 뚜껑 등 위치 이동형 상호작용. (스킬 05)
public class Drawer : MonoBehaviour, IInteractable
{
    [SerializeField] Vector3 openOffset = new Vector3(0, 0, 0.4f);
    [SerializeField] float speed = 4f;
    Vector3 closedPos; bool open;

    public string Prompt => open ? "닫기" : "열기";
    public bool CanInteract => true;

    void Awake() => closedPos = transform.localPosition;
    public void Interact(GameObject who) => open = !open;

    void Update() => transform.localPosition = Vector3.Lerp(transform.localPosition,
        open ? closedPos + openOffset : closedPos, Time.deltaTime * speed);
}
