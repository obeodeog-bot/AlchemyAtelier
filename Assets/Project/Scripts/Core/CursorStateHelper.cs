using Unity.Cinemachine;
using UnityEngine;

public static class CursorStateHelper
{
    private static int openCount = 0;
    private static CinemachineInputAxisController cachedCameraInput;

    // 에디터에서 Domain Reload를 꺼둔 경우에도 재생할 때마다 초기화
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStatics()
    {
        openCount = 0;
        cachedCameraInput = null;
    }

    public static void RigisterCameraInput(CinemachineInputAxisController cameraInput)
    {
        cachedCameraInput = cameraInput;
    }

    public static void SetUIMode(bool isUIOpen, CinemachineInputAxisController cameraInput = null)
    {
        if (cameraInput != null)
            cachedCameraInput = cameraInput;

        if (isUIOpen) openCount++;
        else openCount = Mathf.Max(0, openCount - 1);

        Apply();
    }

    // 상태가 꼬였을 때 강제로 초기화 (씬 전환, 불러오기 직후 등에 호출)
    public static void ForceReset()
    {
        openCount = 0;
        Apply();
    }

    private static void Apply()
    {
        bool uiOpen = openCount > 0;

        Cursor.lockState = uiOpen ? CursorLockMode.None : CursorLockMode.Locked;
        Cursor.visible = uiOpen;   // UI가 열려 있으면 보이게

        if (cachedCameraInput != null)
            cachedCameraInput.enabled = !uiOpen;
    }
}