using TMPro;
using UnityEngine;

public class EndingManager : MonoBehaviour
{
    public static EndingManager Instance;

    [SerializeField] GameObject endingPanel;
    [SerializeField] TMP_Text endingTitle;
    [SerializeField] TMP_Text endingBody;

    void Awake()
    {
        Instance = this;
        endingPanel.SetActive(false);   // 시작할 땐 숨김
    }

    public void ShowEnding(EndingType type)
    {
        string title, body;
        switch (type)
        {
            case EndingType.Good:
                title = "Good Ending";
                body = "Having earned the villagers' trust, the alchemist became a beloved and respected neighbor.";
                break;
            case EndingType.Evil:
                title = "Evil Ending";
                body = "The alchemist's dark name spread through the village like a whisper in the night.";
                break;
            default:
                title = "Neutral Ending";
                body = "The alchemist settled into a quiet, ordinary life in the village.";
                break;
        }

        endingTitle.text = title;
        endingBody.text = body;
        endingPanel.SetActive(true);

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }
}
