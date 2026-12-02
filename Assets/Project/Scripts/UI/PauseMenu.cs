using UnityEngine;
using UnityEngine.InputSystem;

/// Workshop 씬 Canvas에 부착. ESC로 일시정지. (스킬 42)
public class PauseMenu : MonoBehaviour
{
    [SerializeField] InputActionReference pause;
    [SerializeField] GameObject panel, settingsPanel;
    public static bool IsPaused { get; private set; }

    void OnEnable()  { pause.action.Enable(); pause.action.performed += Toggle; }
    void OnDisable() { pause.action.performed -= Toggle; }

    void Toggle(InputAction.CallbackContext _) => Set(!IsPaused);

    public void Set(bool paused)
    {
        IsPaused = paused;
        panel.SetActive(paused);
        if (!paused && settingsPanel) settingsPanel.SetActive(false);
        Time.timeScale = paused ? 0f : 1f;
        Cursor.lockState = paused ? CursorLockMode.None : CursorLockMode.Locked;
        Cursor.visible = paused;
    }

    public void Resume()     => Set(false);
    public void ToMainMenu() { Set(false); SceneLoader.I.Load("MainMenu"); }
    public void Quit()       => SceneLoader.I.Quit();
}
