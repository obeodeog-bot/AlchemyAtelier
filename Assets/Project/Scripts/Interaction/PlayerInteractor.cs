using TMPro;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

/// E 하나로 상호작용 + 물건 집기/내려놓기를 처리합니다.
public class PlayerInteractor : MonoBehaviour
{
    [SerializeField] InputActionReference interact;
    [SerializeField] TMP_Text promptText;
    [SerializeField] Transform holdPoint;   // Main Camera 자식 HoldPoint
    [SerializeField] float radius = 1.8f;
    [SerializeField, Range(10, 180)] float viewAngle = 120f;
    [SerializeField] LayerMask mask = ~0;
    [SerializeField] Vector3 originOffset = new Vector3(0, 1f, 0);

    [SerializeField] private CinemachineInputAxisController cameraInputController;

    IInteractable current;
    Pickable held;
    readonly Collider[] hits = new Collider[16];

    public static bool IsHolding { get; private set; }

    void OnEnable() { interact.action.Enable(); interact.action.performed += OnInteract; }
    void OnDisable() { interact.action.performed -= OnInteract; if (promptText) promptText.text = ""; }

    private void Start()
    {
        CursorStateHelper.RigisterCameraInput(cameraInputController);
    }

    string Key()
    {
        var a = interact.action;
        for (int i = 0; i < a.bindings.Count; i++)
        {
            var b = a.bindings[i];
            if (b.isComposite || b.isPartOfComposite) continue;
            if (b.path.Contains("<Keyboard>"))
                return a.GetBindingDisplayString(i);
        }
        return a.GetBindingDisplayString();
    }

    void Update()
    {
        current = held ? null : Find();
        if (promptText)
            promptText.text = held
                ? $"[{Key()}] down"
                : current != null && current.CanInteract
                    ? $"[{Key()}] {current.Prompt}" : "";
    }


    IInteractable Find()
    {
        Vector3 origin = transform.position + originOffset;
        int n = Physics.OverlapSphereNonAlloc(origin, radius, hits, mask, QueryTriggerInteraction.Collide);
        IInteractable best = null; float bestScore = float.MaxValue;

        for (int i = 0; i < n; i++)
        {
            var it = hits[i].GetComponentInParent<IInteractable>();
            if (it == null) continue;

            Vector3 closest = hits[i].ClosestPoint(origin);
            Vector3 to = closest - origin;

            Vector3 toHorizontal = Vector3.ProjectOnPlane(to, Vector3.up);
            float horizontalDist = toHorizontal.magnitude;
            float heightDiff = Mathf.Abs(to.y);

            if (horizontalDist > radius) continue;
            if (heightDiff > 1.5f) continue;

            if (toHorizontal.sqrMagnitude > 0.01f && Vector3.Angle(transform.forward, toHorizontal) > viewAngle * 0.5f && horizontalDist > 0.6f) continue;

            if(horizontalDist < bestScore) { bestScore = horizontalDist; best = it; }

        }
        return best;
    }

    void OnInteract(InputAction.CallbackContext _)
    {
        if (PauseMenu.IsPaused) return;
        if (held) { Drop(); return; }
        if (current != null && current.CanInteract) current.Interact(gameObject);
    }

    public void Hold(Pickable item)
    {
        held = item;
        item.Rb.isKinematic = true;
        foreach (var c in item.GetComponentsInChildren<Collider>()) c.enabled = false;
        item.transform.SetParent(holdPoint);
        item.transform.localPosition = Vector3.zero;
        item.transform.localRotation = Quaternion.identity;
        IsHolding = true;
    }

    void Drop()
    {
        held.transform.SetParent(null);
        foreach (var c in held.GetComponentsInChildren<Collider>()) c.enabled = true;
        held.Rb.isKinematic = false;
        held = null;
        IsHolding = false;
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position + originOffset, radius);
    }
}
