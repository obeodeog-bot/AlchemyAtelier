using UnityEngine;

public class PotionCodexInteractable : MonoBehaviour, IInteractable
{
    [SerializeField] private PotionCodexUI codexUI;

    public bool CanInteract() => true;
    public void Interact() => codexUI.Toggle();
    public string GetPromptText() => codexUI.IsOpen ? " " : "[E] 도감 열기";
    public Transform GetTransform() => transform;
}
