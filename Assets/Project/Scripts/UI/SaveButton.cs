using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SaveButton : MonoBehaviour
{
    [SerializeField] TMP_Text feedback;       // 선택: "저장되었습니다" 표시용

    public void OnSave()
    {
        var p = FindFirstObjectByType<PlayerMovement>();
        PlayerPrefs.SetString("SavedScene", SceneManager.GetActiveScene().name);
        if (p)
        {
            PlayerPrefs.SetFloat("SavedX", p.transform.position.x);
            PlayerPrefs.SetFloat("SavedY", p.transform.position.y);
            PlayerPrefs.SetFloat("SavedZ", p.transform.position.z);
        }
        PlayerPrefs.Save();
        if (feedback) feedback.text = "저장되었습니다";
    }
}
