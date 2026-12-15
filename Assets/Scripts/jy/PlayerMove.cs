using UnityEngine;
using UnityEngine.InputSystem;

// TEMPORARY first-person player. Not needed if teammate A's player is used
// (that player just needs the "Player" tag and must stop moving while DialogueManager.Instance.IsOpen).
[RequireComponent(typeof(CharacterController))]
public class PlayerMove : MonoBehaviour
{
    public float speed = 5f;
    public float mouseSensitivity = 0.1f;
    public Transform cameraTransform;   // drag Main Camera here

    CharacterController cc;
    float pitch;

    void Start()
    {
        cc = GetComponent<CharacterController>();
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        if (DialogueManager.Instance != null && DialogueManager.Instance.IsOpen) return;

        if (Cursor.lockState != CursorLockMode.Locked)
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }

        Vector2 look = Mouse.current.delta.ReadValue() * mouseSensitivity;
        transform.Rotate(0, look.x, 0);
        pitch = Mathf.Clamp(pitch - look.y, -80f, 80f);
        cameraTransform.localRotation = Quaternion.Euler(pitch, 0, 0);

        Keyboard k = Keyboard.current;
        float x = 0, z = 0;
        if (k.aKey.isPressed) x -= 1;
        if (k.dKey.isPressed) x += 1;
        if (k.wKey.isPressed) z += 1;
        if (k.sKey.isPressed) z -= 1;

        Vector3 move = (transform.right * x + transform.forward * z).normalized * speed;
        move.y = -2f;
        cc.Move(move * Time.deltaTime);
    }
}
