using UnityEngine;

public class DisplaySetting : MonoBehaviour
{
    const string Key = "Fullscreen";

    public void SetFullscreen() => Apply(true);
    public void SetWindowed() => Apply(false);

    public static void Apply(bool full)
    {
        if (full) Screen.fullScreenMode = FullScreenMode.FullScreenWindow;
        else Screen.SetResolution(1280, 720, FullScreenMode.Windowed);
        PlayerPrefs.SetInt(Key, full ? 1 : 0);
        PlayerPrefs.Save();
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void LoadSaved() => Apply(PlayerPrefs.GetInt(Key, 1) == 1);
}
