using System.Collections;
using UnityEngine;

/// 여닫이 문. targetScene을 채우면 씬 이동 문이 된다. (스킬 05)
public class Door : MonoBehaviour, IInteractable
{
    [SerializeField] Transform hinge;                // 비우면 자기 자신
    [SerializeField] float openAngle = 100f, duration = 0.6f;
    [SerializeField] string targetScene;
    [SerializeField] AudioSource sfx;
    [SerializeField] AudioClip openClip, closeClip;

    bool open, moving; Quaternion closedRot, openRot;

    public string Prompt => !string.IsNullOrEmpty(targetScene) ? "밖으로 나가기" : (open ? "문 닫기" : "문 열기");
    public bool CanInteract => !moving;

    void Awake()
    {
        if (!hinge) hinge = transform;
        closedRot = hinge.localRotation;
        openRot = closedRot * Quaternion.Euler(0, openAngle, 0);
    }

    public void Interact(GameObject who)
    {
        if (!string.IsNullOrEmpty(targetScene)) { SceneLoader.I.Load(targetScene); return; }
        StartCoroutine(Swing(!open));
    }

    IEnumerator Swing(bool toOpen)
    {
        moving = true; open = toOpen;
        if (sfx) sfx.PlayOneShot(toOpen ? openClip : closeClip);
        Quaternion from = hinge.localRotation, to = toOpen ? openRot : closedRot;
        for (float t = 0; t < 1f; t += Time.deltaTime / duration)
        {
            hinge.localRotation = Quaternion.Slerp(from, to, Mathf.SmoothStep(0, 1, t));
            yield return null;
        }
        hinge.localRotation = to; moving = false;
    }
}
