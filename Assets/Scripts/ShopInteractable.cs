using UnityEngine;

public class ShopInteractable : MonoBehaviour, IInteractable
{
    [SerializeField] private ShopManager shopManager;

    public bool CanInteract => true;

    public string Prompt => "[E] 상점 열기";

    public void Interact(GameObject who)
    {
        shopManager.OpenShop();
    }
}
