using UnityEngine;

public class ShopInteractable : MonoBehaviour, IInteractable
{
    [SerializeField] private ShopManager shopManager;

    public bool CanInteract() => true;
    public void Interact() => shopManager.OpenShop();
    public string GetPromptText() => "[E] 상점 열기";
    public Transform GetTransform() => transform;
}
