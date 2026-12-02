using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

/// 키 변경 버튼 1개당 1개 부착.
public class RebindButton : MonoBehaviour
{
    [SerializeField] InputActionReference action;
    [SerializeField] int bindingIndex = 0;          // 복합(WASD)이면 1~4 사용
    [SerializeField] TMP_Text label, keyText;
    InputActionRebindingExtensions.RebindingOperation op;

    static event System.Action OnBindingsReset;

    void OnEnable()
    {
        if (label) label.text = action.action.name;
        OnBindingsReset += Refresh;
        Refresh();
    }

    void OnDisable() => OnBindingsReset -= Refresh;

    void Refresh() =>
        keyText.text = action.action.GetBindingDisplayString(bindingIndex);

    public void StartRebind()
    {
        keyText.text = "...";
        action.action.Disable();
        op = action.action.PerformInteractiveRebinding(bindingIndex)
            .WithControlsExcluding("Mouse")
            .WithCancelingThrough("<Keyboard>/escape")
            .OnComplete(o => Done())
            .OnCancel(o => Done())
            .Start();
    }

    void Done()
    {
        op.Dispose();
        action.action.Enable();
        PlayerPrefs.SetString("Bindings", action.action.actionMap.asset.SaveBindingOverridesAsJson());
        Refresh();
    }

    public void ResetAll()
    {
        action.action.actionMap.asset.RemoveAllBindingOverrides();
        PlayerPrefs.DeleteKey("Bindings");
        PlayerPrefs.Save();
        OnBindingsReset?.Invoke();
    }
}
