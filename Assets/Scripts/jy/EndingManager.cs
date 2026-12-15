using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class EndingManager : MonoBehaviour
{
    public static EndingManager Instance;

    [Header("UI")]
    [SerializeField] GameObject endingPanel;
    [SerializeField] TMP_Text endingTitle;
    [SerializeField] TMP_Text endingBody;

    [Header("Ending Images")]
    [SerializeField] Image goodImage;
    [SerializeField] Image evilImage;
    [SerializeField] Image normalImage;

    void Awake()
    {
        Instance = this;
        endingPanel.SetActive(false);   // 시작할 땐 숨김
        HideAllImages();
    }

    void HideAllImages()
    {
        if (goodImage != null) goodImage.gameObject.SetActive(false);
        if (evilImage != null) evilImage.gameObject.SetActive(false);
        if (normalImage != null) normalImage.gameObject.SetActive(false);
    }

    public void ShowEnding(EndingType type)
    {
        string title, body;
        Image targetImage;
        Color titleColor, bodyColor;

        switch (type)
        {
            case EndingType.Good:
                title = "Good Ending";
                body = "Having earned the villagers' trust, the alchemist became a beloved and respected neighbor.";
                targetImage = goodImage;
                titleColor = new Color(1f, 0.85f, 0.3f);   // 금색
                bodyColor = Color.white;
                break;

            case EndingType.Evil:
                title = "Evil Ending";
                body = "The alchemist's dark name spread through the village like a whisper in the night.";
                targetImage = evilImage;
                titleColor = new Color(0.8f, 0.1f, 0.1f);  // 붉은색
                bodyColor = Color.white;
                break;

            default:
                title = "Neutral Ending";
                body = "The alchemist settled into a quiet, ordinary life in the village.";
                targetImage = normalImage;
                titleColor = Color.white;
                bodyColor = Color.white;
                break;
        }

        endingTitle.text = title;
        endingBody.text = body;
        endingTitle.color = titleColor;
        endingBody.color = bodyColor;

        // 3개 다 끄고, 해당 엔딩 이미지만 켬
        HideAllImages();
        if (targetImage != null)
        {
            targetImage.gameObject.SetActive(true);
            targetImage.preserveAspect = true;
        }

        endingPanel.SetActive(true);

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }
}