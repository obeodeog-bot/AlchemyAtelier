using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.InputSystem;

/// Boot 씬에서 저장된 음량/키 설정을 게임 시작 시 한 번에 적용. (스킬 15, 42)
public class GameSettingsLoader : MonoBehaviour
{
    [SerializeField] AudioMixer mixer;
    [SerializeField] InputActionAsset actions;
    static readonly string[] Params = { "MasterVol", "BGMVol", "SFXVol" };

    void Awake()
    {
        foreach (var p in Params)
            mixer.SetFloat(p, Mathf.Log10(Mathf.Max(PlayerPrefs.GetFloat(p, 0.8f), 0.0001f)) * 20f);
        var json = PlayerPrefs.GetString("Bindings", "");
        if (!string.IsNullOrEmpty(json)) actions.LoadBindingOverridesFromJson(json);
    }
}
