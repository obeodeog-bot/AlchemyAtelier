using UnityEngine;
using UnityEngine.InputSystem;

public class FirstPersonLook : MonoBehaviour
{
    [SerializeField] InputActionReference look;
    [SerializeField] Transform cam;
    [SerializeField] float sensitivity = 0.1f;
    [SerializeField] bool invertY = false;
    float pitch;

    void OnEnable() { look.action.Enable(); }
    void OnDisable() { look.action.Disable(); }

    void Update()
    {
        if (PauseMenu.IsPaused) return;
        Vector2 d = look.action.ReadValue<Vector2>() * sensitivity;
        transform.Rotate(0f, d.x, 0f);
        pitch += invertY ? d.y : -d.y;
        pitch = Mathf.Clamp(pitch, -85f, 85f);
        cam.localRotation = Quaternion.Euler(pitch, 0f, 0f);
    }
}
