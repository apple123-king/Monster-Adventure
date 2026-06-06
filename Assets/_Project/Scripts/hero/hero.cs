using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class hero : MonoBehaviour
{

    //public enum ViewMode { ThirdPerson, TwoPerson, FirstPerson }
    // 定义组件变量
    private NavMeshAgent agent;
    //private Animator animator;
    private Camera_manager camManager;
    public float moveSpeed = 3.5f;
    // Start is called before the first frame update
    void Start()
    {
        Init();
    }

    // Update is called once per frame
    void Update()
    {
        Move();
        //UpdateAnimation();
    }
    
    void Init()
    {
        // 获取组件
        agent = GetComponent<NavMeshAgent>();
        //animator = GetComponent<Animator>();
        camManager = FindObjectOfType<Camera_manager>();
        if (camManager == null)
        {
            Debug.LogError("Camera Manager not found in the scene.");
        }
    }

    void Move()
    {   
        
        if (camManager.viewstyle == Camera_manager.ViewMode.TwoPerson)
        {   
            if (Input.GetMouseButtonDown(0))
            {   
                Ray ray = camManager.TargetCamera.ScreenPointToRay(Input.mousePosition);
                RaycastHit hit;
                if (Physics.Raycast(ray, out hit))
                {
                    agent.SetDestination(hit.point);
                }
            }

        }
        else if(camManager.viewstyle == Camera_manager.ViewMode.ThirdPerson)
        {
            agent.ResetPath();
            float h = Input.GetAxis("Horizontal");
            float v = Input.GetAxis("Vertical");
            Vector3 direction = new Vector3(h, 0, v).normalized;
            if (direction.magnitude > 0.1f)
            {
                Vector3 moveDirection = transform.TransformDirection(direction);
                moveDirection.y = 0; // 保持水平移动
                agent.Move(moveDirection * moveSpeed * Time.deltaTime);
                //transform.rotation = Quaternion.LookRotation(moveDirection);
            }
        }
        else
        {
            agent.ResetPath();
            float h = Input.GetAxis("Horizontal");
            float v = Input.GetAxis("Vertical");
            Vector3 direction = new Vector3(h, 0, v).normalized;
            if (direction.magnitude > 0.1f)
            {
                Vector3 moveDirection = transform.TransformDirection(direction);
                moveDirection.y = 0; // 保持水平移动
                agent.Move(moveDirection * moveSpeed * Time.deltaTime);
                //transform.rotation = Quaternion.LookRotation(moveDirection);
            }
        }
    }

    //void UpdateAnimation()
    //{
    //    bool isMoving = false;

    //    if (camManager.viewstyle == camera_manager.ViewMode.ThirdPerson || camManager.viewstyle == camera_manager.ViewMode.TwoPerson)
    //    {
    //        isMoving = agent.velocity.magnitude > 0.1f;
    //    }
    //    else
    //    {
    //        // WASD模式：检测输入
    //        float h = Input.GetAxis("Horizontal");
    //        float v = Input.GetAxis("Vertical");
    //        isMoving = (Mathf.Abs(h) > 0.1f || Mathf.Abs(v) > 0.1f);
    //    }
    //    animator.SetBool("iswalking", isMoving);
    //}

}









