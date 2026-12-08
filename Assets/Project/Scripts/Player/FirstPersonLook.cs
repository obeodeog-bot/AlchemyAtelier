using UnityEngine;
using UnityEngine.InputSystem;

public class FirstPersonLook : MonoBehaviour
{
    [SerializeField] InputActionReference look;
    [SerializeField] Transform cam;
    [SerializeField] float sensitivity = 0.1f;
    [SerializeField] bool invertY = false;

    [SerializeField] private ShopManager shopManager;
    [SerializeField] private PotionCodexUI codexUI;
    [SerializeField] private CraftingStation craftingStation;

    float pitch;

    void OnEnable() { look.action.Enable(); }
    void OnDisable() { look.action.Disable(); }

    void Update()
    {
        if (PauseMenu.IsPaused) return;
        if (IsInputLockedByUI()) return;

        Vector2 d = look.action.ReadValue<Vector2>() * sensitivity;
        transform.Rotate(0f, d.x, 0f);
        pitch += invertY ? d.y : -d.y;
        pitch = Mathf.Clamp(pitch, -85f, 85f);
        cam.localRotation = Quaternion.Euler(pitch, 0f, 0f);
    }

    private bool IsInputLockedByUI()
    {
        if (shopManager != null && shopManager.IsOpen) return true;
        if (codexUI != null && codexUI.IsOpen) return true;
        if (craftingStation != null && craftingStation.IsCrafting) return true;
        return false;
    }
}
