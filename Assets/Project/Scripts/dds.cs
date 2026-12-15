using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class FullDiag : MonoBehaviour
{
    void Update()
    {
        var kb = Keyboard.current;
        var ms = Mouse.current;

        if (kb != null && kb.spaceKey.wasPressedThisFrame)
            Debug.Log("[스페이스 입력됨] timeScale=" + Time.timeScale);

        if (ms != null && ms.leftButton.wasPressedThisFrame)
        {
            Debug.Log("[클릭됨] keyboard null? " + (kb == null)
                + " / timeScale=" + Time.timeScale
                + " / 커서=" + Cursor.lockState
                + " / DialogueOpen=" + (DialogueManager.Instance != null && DialogueManager.Instance.IsOpen));

            var es = EventSystem.current;
            if (es == null) { Debug.Log("EventSystem 없음"); return; }
            Debug.Log("입력 모듈: " + (es.currentInputModule != null ? es.currentInputModule.GetType().Name : "없음"));

            var data = new PointerEventData(es) { position = ms.position.ReadValue() };
            var results = new List<RaycastResult>();
            es.RaycastAll(data, results);
            Debug.Log("마우스 아래 UI 개수: " + results.Count);
            foreach (var r in results) Debug.Log(" - " + r.gameObject.name);
        }
    }
}