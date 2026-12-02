using UnityEngine;
using System.Collections.Generic;

public class PlayerInteractor : MonoBehaviour
{
    [SerializeField] private Transform interactionOrigin; // 카메라 Transform (나중에 실제 카메라로 교체)
    [SerializeField] private float interactRange = 3f;
    [SerializeField] private LayerMask interactableLayer;
    [SerializeField] private GameObject interactPromptUI;
    [SerializeField] private TMPro.TMP_Text promptText;

    private IInteractable currentTarget;
    public static bool IsAnyUIOpen;

    private void Update()
    {

        if (IsAnyUIOpen)
        {
            if (interactPromptUI.activeSelf) interactPromptUI.SetActive(false);
            return;
        }

        DetectInteractable();

        if (currentTarget != null && Input.GetKeyDown(KeyCode.E) && currentTarget.CanInteract())
        {
            currentTarget.Interact();
        }
    }

    private void DetectInteractable()
    {
        IInteractable found = null;

        // 바라보고 있는 것 레이캐스트로 체크
        Ray ray = new Ray(interactionOrigin.position, interactionOrigin.forward);
        if (Physics.Raycast(ray, out RaycastHit hit, interactRange, interactableLayer))
        {
            found = hit.collider.GetComponent<IInteractable>();
        }

        UpdateTarget(found);
    }

    private void UpdateTarget(IInteractable newTarget)
    {
        if (newTarget == currentTarget)
        {
            if (currentTarget != null)
                RefreshPrompt();
            return;
        }

        currentTarget = newTarget;
        RefreshPrompt();
    }

    private void RefreshPrompt()
    {
        if (currentTarget != null && currentTarget.CanInteract())
        {
            interactPromptUI.SetActive(true);
            promptText.text = currentTarget.GetPromptText();
        }
        else
        {
            interactPromptUI.SetActive(false);
        }
    }

}
