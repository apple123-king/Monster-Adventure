using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class Hero_animation : MonoBehaviour
{
    private Animator animator;
    private Camera_manager camManager;
    private NavMeshAgent agent;
    // Start is called before the first frame update
    void Start()
    {
        Init();
    }

    // Update is called once per frame
    void Update()
    {
        UpdateAnimation();
    }
    void Init()
    {
        // 获取组件
        agent=GetComponent<NavMeshAgent>();
        animator = GetComponent<Animator>();
        camManager = FindObjectOfType<Camera_manager>();
        if (camManager == null)
        {
            Debug.LogError("Camera Manager not found in the scene.");
        }
    }
    void UpdateAnimation()
    {
        bool isMoving = false;

        if (camManager.viewstyle == Camera_manager.ViewMode.TwoPerson)
        {
            isMoving = agent.velocity.magnitude > 0.1f;
        }
        else if (camManager.viewstyle == Camera_manager.ViewMode.ThirdPerson)
        {
            // WASD模式：检测输入
            float h = Input.GetAxis("Horizontal");
            float v = Input.GetAxis("Vertical");
            isMoving = (Mathf.Abs(h) > 0.1f || Mathf.Abs(v) > 0.1f);
        }
        else
        {
            // WASD模式：检测输入
            float h = Input.GetAxis("Horizontal");
            float v = Input.GetAxis("Vertical");
            isMoving = (Mathf.Abs(h) > 0.1f || Mathf.Abs(v) > 0.1f);
        }
        animator.SetBool("iswalking", isMoving);
    }
}
