using UnityEngine;

/// 모든 상호작용 오브젝트가 구현. 팀원(조합대/선반/장부)과 공유하는 계약.
public interface IInteractable
{
    string Prompt { get; }
    bool CanInteract { get; }
    void Interact(GameObject who);
}
