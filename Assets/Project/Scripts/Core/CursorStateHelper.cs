using Unity.Cinemachine;
using UnityEngine;

public static class CursorStateHelper
{
    private static int openCount = 0;
    private static CinemachineInputAxisController cachedCameraInput;

    public static void RigisterCameraInput(CinemachineInputAxisController cameraInput)
    {
        cachedCameraInput = cameraInput;
    }
    public static void SetUIMode(bool isUIOpen, CinemachineInputAxisController cameraInput = null)
    {
        if (cameraInput != null)
            cachedCameraInput = cameraInput;

        if (isUIOpen)
        {
            openCount++;
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            if (cachedCameraInput != null)
                cachedCameraInput.enabled = false;
        }
        else
        {
            openCount = Mathf.Max(0, openCount - 1);
            bool stillOpen = openCount > 0;

            Cursor.lockState = stillOpen ? CursorLockMode.None : CursorLockMode.Locked;
            Cursor.visible = false;
            if (cachedCameraInput != null)
                cachedCameraInput.enabled = !stillOpen;
        }
    }
}
