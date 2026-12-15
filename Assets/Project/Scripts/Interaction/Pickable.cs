using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class Pickable : MonoBehaviour, IInteractable
{
    public string itemId = "item";

    [Header("Prompt Settings")]
    [Tooltip("물건 앞에 있을 때 뜰 문구 (예: [E] 재료)")]
    public string prompt = "[E] 재료";

    [Tooltip("물건을 들고 있을 때 뜰 문구 (예: [Hold E] Down)")]
    public string holdPrompt = "[Hold E] Down";

    // PlayerInteractor에서 이 프로퍼티를 사용하여 현재 상태에 맞는 문구를 가져옵니다.
    public string Prompt => GetCurrentPrompt();
    public bool CanInteract => true;

    // 현재 들고 있는 상태인지 확인하기 위한 변수 (PlayerInteractor와 연동)
    public bool IsBeingHeld => transform.parent != null && transform.parent.GetComponent<PlayerInteractor>() != null;

    public void Interact(GameObject who)
    {
        var hand = who.GetComponent<PlayerInteractor>();
        if (hand) hand.Hold(this);
    }

    public Rigidbody Rb => GetComponent<Rigidbody>();

    // 상태에 따라 어떤 문구를 보여줄지 결정하는 함수
    private string GetCurrentPrompt()
    {
        // 만약 물건을 들고 있다면 (부모가 Player의 holdPoint라면)
        if (IsBeingHeld)
        {
            return holdPrompt;
        }

        // 들고 있지 않다면 기본 prompt 반환
        return prompt;
    }
}
