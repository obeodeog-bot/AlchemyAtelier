using UnityEngine;

public class RestorePosition : MonoBehaviour
{
    public static bool PendingLoad;

    void Start()
    {
        if (!PendingLoad) return;
        PendingLoad = false;
        if (!PlayerPrefs.HasKey("SavedX")) return;

        var cc = GetComponent<CharacterController>();
        if (cc) cc.enabled = false;   // 켜져 있으면 위치 이동이 무시됨
        transform.position = new Vector3(
            PlayerPrefs.GetFloat("SavedX"),
            PlayerPrefs.GetFloat("SavedY"),
            PlayerPrefs.GetFloat("SavedZ"));
        if (cc) cc.enabled = true;
    }
}
