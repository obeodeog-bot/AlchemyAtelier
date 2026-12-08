using UnityEngine;

public class PotionCodexInteractable : MonoBehaviour, IInteractable
{
    [SerializeField] private PotionCodexUI codexUI;

    public bool CanInteract => true;

    public string Prompt => codexUI.IsOpen ? " " : "[E] 도감 열기";

    public void Interact(GameObject who)
    {
        codexUI.Toggle();
    }
}
