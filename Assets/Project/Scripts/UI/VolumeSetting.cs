
using UnityEngine;
using UnityEngine.UI;

public class VolumeSetting : MonoBehaviour
{
    [SerializeField] string param = "BGMVol";
    [SerializeField] Slider slider;

    void Start()
    {
        slider.SetValueWithoutNotify(PlayerPrefs.GetFloat(param, 0.8f));

        Apply(slider.value);
        slider.onValueChanged.AddListener(Apply);
    }

    void Apply(float v)
    {
        if (AudioManager.instance == null)
            return;

        if (param == "BGMVol")
            AudioManager.instance.SetBGMVolume(v);

        else if (param == "SFXVol")
            AudioManager.instance.SetSFXVolume(v);

        PlayerPrefs.SetFloat(param, v);
    }

    void OnDestroy()
    {
        if (slider != null)
            slider.onValueChanged.RemoveListener(Apply);
    }
}
