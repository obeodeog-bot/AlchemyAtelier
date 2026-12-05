using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

/// Boot 씬에 배치. 페이드 전환 + Additive 로딩 + 종료 처리. (스킬 03)
public class SceneLoader : MonoBehaviour
{
    public static SceneLoader I { get; private set; }
    [SerializeField] CanvasGroup fade;
    [SerializeField] float fadeTime = 0.5f;
    [SerializeField] string firstScene = "MainMenu";

    void Awake()
    {
        if (I != null) { Destroy(gameObject); return; }
        I = this; DontDestroyOnLoad(gameObject);
        fade.alpha = 0f; fade.blocksRaycasts = false;
    }

    void Start()
    {
        // Boot 씬에서 시작했을 때만 첫 씬으로 이동
        if (SceneManager.GetActiveScene().name == "Boot") Load(firstScene);
    }

    public void Load(string scene, bool additive = false) => StartCoroutine(Routine(scene, additive));

    public void Unload(string scene) => SceneManager.UnloadSceneAsync(scene);

    IEnumerator Routine(string scene, bool additive)
    {
        Time.timeScale = 1f;
        yield return Fade(1f);
        var op = SceneManager.LoadSceneAsync(scene, additive ? LoadSceneMode.Additive : LoadSceneMode.Single);
        while (!op.isDone) yield return null;
        if (additive) SceneManager.SetActiveScene(SceneManager.GetSceneByName(scene));
        yield return Fade(0f);
    }

    IEnumerator Fade(float target)
    {
        fade.blocksRaycasts = true;
        float start = fade.alpha, t = 0f;
        while (t < fadeTime)
        {
            t += Time.unscaledDeltaTime;
            fade.alpha = Mathf.Lerp(start, target, t / fadeTime);
            yield return null;
        }
        fade.alpha = target;
        fade.blocksRaycasts = target > 0.5f;
    }

    public void Quit()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
