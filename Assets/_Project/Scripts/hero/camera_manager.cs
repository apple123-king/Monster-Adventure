using System.Collections;
using System.Collections.Generic;
using UnityEngine;
   

   
public class Camera_manager : MonoBehaviour
{

    public enum ViewMode { ThirdPerson, TwoPerson, FirstPerson }
    public Camera TargetCamera;
    public ViewMode viewstyle = ViewMode.FirstPerson;

    // Start is called before the first frame update
    void Start()
    {   

        InitializeCamera();

    }

    // Update is called once per frame
    void Update()
    {
        UpdateViewMode();
    }

    void UpdateViewMode()
    {
        if (Input.GetKeyDown(KeyCode.Z))
        {
            Camera temp = TargetCamera;
            if (viewstyle == ViewMode.ThirdPerson)
            {
                viewstyle = ViewMode.TwoPerson;
                TargetCamera = GameObject.Find("Main Camera").GetComponent<Camera>();
                Debug.Log("-gudView Start");
            }
            else if (viewstyle == ViewMode.TwoPerson)
            {
                viewstyle = ViewMode.FirstPerson;
                TargetCamera = GameObject.Find("CameraOne").GetComponent<Camera>();
                Debug.Log("-OnePerson Start");
            }
            else
            {
                viewstyle = ViewMode.ThirdPerson;
                TargetCamera = GameObject.Find("CameraThree").GetComponent<Camera>();
                Debug.Log("-ThirdPerson Start");
            }
            TargetCamera.enabled = true;
            temp.targetDisplay = 1;
            TargetCamera.targetDisplay = 0;
            temp.enabled = false;

        }
    }
    void InitializeCamera()
    {
        TargetCamera = GameObject.Find("CameraThree").GetComponent<Camera>();
        if (TargetCamera.enabled) TargetCamera.enabled = false;
        TargetCamera = GameObject.Find("Main Camera").GetComponent<Camera>();
        if (TargetCamera.enabled) TargetCamera.enabled = false;
        TargetCamera = GameObject.Find("CameraOne").GetComponent<Camera>();
        TargetCamera.enabled = true;
        TargetCamera.targetDisplay = 0;
        
    }
    
}
