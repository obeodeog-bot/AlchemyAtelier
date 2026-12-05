using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class Pickable : MonoBehaviour, IInteractable
{
    public string itemId = "item";
    public string prompt = "E";

    public string Prompt => prompt;
    public bool CanInteract => true;

    public void Interact(GameObject who)
    {
        var hand = who.GetComponent<PlayerInteractor>();
        if (hand) hand.Hold(this);
    }

    public Rigidbody Rb => GetComponent<Rigidbody>();
}
