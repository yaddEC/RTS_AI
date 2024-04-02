using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(CameraController))]
public class LockCamera : MonoBehaviour
{
    //public CameraController cameraControllerScript;
    CameraController cameraControllerScript;
    private bool WasEnabled = false;
    private bool IsEnabled = false;
    void Start()
    {
        cameraControllerScript = GetComponent<CameraController>();
        cameraControllerScript.enabled = false;
    }


    void Update()
    {
        if(Input.GetKeyDown(KeyCode.LeftControl) && !WasEnabled)
        {
            if(IsEnabled)
            {
                cameraControllerScript.enabled = false;
            }
            else
            {
                cameraControllerScript.enabled = true;
            }

            IsEnabled = !IsEnabled;
        }
        WasEnabled = Input.GetKeyDown(KeyCode.LeftControl);
    }
}
