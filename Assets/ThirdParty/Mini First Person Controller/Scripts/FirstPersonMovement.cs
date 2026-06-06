using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class FirstPersonMovement : MonoBehaviour
{
    public float speed = 5;

    [Header("Running")]
    public bool canRun = true;
    public bool IsRunning { get; private set; }
    public float runSpeed = 9;
    public KeyCode runningKey = KeyCode.LeftShift;

    private NavMeshAgent m_Agent;
    /// <summary> Functions to override movement speed. Will use the last added override. </summary>
    public List<System.Func<float>> speedOverrides = new List<System.Func<float>>();

    void Awake()
    {
        m_Agent = GetComponent<NavMeshAgent>();
        if (m_Agent == null)
        {
            Debug.LogError("NavMeshAgent component not found.", this);
        }
    }

    void Update()
    {
        if (m_Agent == null || !m_Agent.isOnNavMesh)
        {
            return;
        }

        IsRunning = canRun && Input.GetKey(runningKey);

        float targetMovingSpeed = IsRunning ? runSpeed : speed;
        if (speedOverrides.Count > 0)
        {
            targetMovingSpeed = speedOverrides[speedOverrides.Count - 1]();
        }

        Vector2 input = new Vector2(Input.GetAxis("Horizontal"), Input.GetAxis("Vertical"));
        Vector3 move = transform.rotation * new Vector3(input.x, 0f, input.y);

        m_Agent.Move(move * targetMovingSpeed * Time.deltaTime);
    }
}