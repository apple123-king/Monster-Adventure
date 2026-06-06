using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class view_with_mouse : MonoBehaviour
{
    public float mouseSensitivity = 100f;

    private Camera_manager camManager;
    private Transform playerBody;
    private Transform playerCamera;

    private float xRotation;
    private float yRotation;
    private bool isCursorLocked = true;
    void Start()
    {  
       Init();

    }
   
    void Update()
    {
        OneViewUpdata();
    }

    void OneViewUpdata()
    {      

        if(camManager.viewstyle == Camera_manager.ViewMode.FirstPerson ||
            camManager.viewstyle == Camera_manager.ViewMode.ThirdPerson)
        {
            playerCamera = GameObject.Find("CameraOne").transform;
            if (playerCamera == null)
            {
                Debug.LogError("Player camera not found in the scene.");
            }
            // 检测 ESC 键按下，切换鼠标状态
            if (Input.GetKeyDown(KeyCode.Escape))
            {
                // 取反当前状态
                isCursorLocked = !isCursorLocked;
                SetCursorState(isCursorLocked);
            }

            float MouseX = Input.GetAxis("Mouse X") * mouseSensitivity * Time.deltaTime;
            float MouseY = Input.GetAxis("Mouse Y")* mouseSensitivity * Time.deltaTime;

            xRotation += MouseX;
            yRotation -= MouseY;
            playerBody.localRotation = Quaternion.Euler(0, xRotation, 0);
           
            if(camManager.viewstyle == Camera_manager.ViewMode.ThirdPerson)
            {
                // 在第三人称视角下
                playerCamera = GameObject.Find("CameraThree").transform;
                if (playerCamera == null)
                {
                    Debug.LogError("Third person camera not found in the scene.");
                }
                yRotation = Mathf.Clamp(yRotation, 10f, 900f);
                playerCamera.localRotation = Quaternion.Euler(yRotation, 0, 0);
            } 
            // 限制垂直旋转角度在 -80 到 80 度之间
            yRotation = Mathf.Clamp(yRotation, -80f, 80f);
            playerCamera.localRotation = Quaternion.Euler(yRotation, 0, 0);



        }else
        {
            // 在非第一人称和第三人称视角下，确保鼠标处于解锁状态
            if (isCursorLocked)
            {
                isCursorLocked = false;
                SetCursorState(isCursorLocked);
            }
        }


    }

    void Init()
    {   
        camManager = FindObjectOfType<Camera_manager>();
        if (camManager == null)
        {
            Debug.LogError("Camera_manager component not found in the scene.");
        }
        
        playerBody = GameObject.Find("dwarf_hero").transform;
        if (playerBody == null)
        {
            Debug.LogError("Player body not found in the scene.");
        }

        

        xRotation = playerBody.localRotation.eulerAngles.x;
    }
    private void SetCursorState(bool locked)
    {
        if (locked)
        {
            // 锁定鼠标到窗口中心（Confined 是限制在窗口内，Locked 是固定在中心，优先用 Locked）
            Cursor.lockState = CursorLockMode.Locked;
            // 隐藏鼠标图标
            Cursor.visible = false;
        }
        else
        {
            // 解锁鼠标
            Cursor.lockState = CursorLockMode.None;
            // 显示鼠标图标
            Cursor.visible = true;
        }
    }
}
