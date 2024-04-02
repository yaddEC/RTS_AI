using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LockCamera : MonoBehaviour
{
    public CameraController cameraControllerScript;
    private bool WasEnabled = false;
    private bool IsEnabled = false;
    void Start()
    {
        cameraControllerScript.enabled = false;
    }

    // Update is called once per frame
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
