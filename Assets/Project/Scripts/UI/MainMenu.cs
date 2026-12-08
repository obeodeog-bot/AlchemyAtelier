using UnityEngine;

/// MainMenu 씬 Canvas에 부착. 버튼 OnClick에 연결.
public class MainMenu : MonoBehaviour
{
    [SerializeField] GameObject settingsPanel, codexPanel;
    [SerializeField] GameObject continueButton;
    [SerializeField] string gameScene = "Workshop";

    void Start()
    {
        // 저장 데이터가 있을 때만 '이어하기' 표시
        if (continueButton) continueButton.SetActive(PlayerPrefs.HasKey("SavedScene"));
        Cursor.lockState = CursorLockMode.None; Cursor.visible = true;
    }

    public void OnNewGame()
    {
        PlayerPrefs.DeleteKey("SavedScene");
        PlayerPrefs.DeleteKey("SavedX");
        PlayerPrefs.DeleteKey("SavedY");
        PlayerPrefs.DeleteKey("SavedZ");
        RestorePosition.PendingLoad = false;
        SceneLoader.I.Load(gameScene);
    }

    public void OnContinue()
    {
        RestorePosition.PendingLoad = true;
        SceneLoader.I.Load(PlayerPrefs.GetString("SavedScene", gameScene));
    }

    public void OnCodex() => codexPanel.SetActive(true);
    public void OnSettings() => settingsPanel.SetActive(true);
    public void OnBack(GameObject panel) => panel.SetActive(false);
    public void OnQuit() => SceneLoader.I.Quit();
}
