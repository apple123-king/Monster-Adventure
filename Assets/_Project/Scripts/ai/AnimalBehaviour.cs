using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class AnimalBehaviour : MonoBehaviour
{
    private enum AnimalState
    {
        Idle = 0,
        Walk = 1,
        Run = 2
    }

    [Header("Target")]
    [SerializeField] private string m_PlayerTag = "Player";
    [SerializeField] private float m_DetectRadius = 10f;
    [SerializeField] private float m_StopDistance = 1.5f;

    [Header("Movement")]
    [SerializeField] private float m_WalkSpeed = 1.5f;
    [SerializeField] private float m_RunSpeed = 4f;
    [SerializeField] private float m_ReturnThreshold = 0.5f;

    [Header("Animator")]
    [SerializeField] private Animator m_Animator;
    [SerializeField] private string m_StateParam = "State";
    [SerializeField] private string m_SpeedParam = "Speed";

    [Header("Debug")]
    [SerializeField] private bool m_EnableDebugLog = true;
    [SerializeField] private bool m_LogDetectedObjects = true;

    private NavMeshAgent m_Agent;
    private Vector3 m_SpawnPosition;
    private AnimalState m_State;

    private float m_LogTimer;

    private void Awake()
    {
        m_Agent = GetComponent<NavMeshAgent>();
        m_SpawnPosition = transform.position;

        if (m_Agent == null)
        {
            Debug.LogError("NavMeshAgent not found.", this);
        }
    }

    private void Update()
    {
        UpdateBehaviour();
        UpdateAnimator();
        LogState();
    }

    private void UpdateBehaviour()
    {
        if (m_Agent == null || !m_Agent.isOnNavMesh)
        {
            return;
        }

        if (TryGetPlayerInRange(out var player))
        {
            m_Agent.isStopped = false;
            m_Agent.speed = m_RunSpeed;
            m_Agent.stoppingDistance = m_StopDistance;
            bool hasPath = m_Agent.SetDestination(player.position);
            m_State = AnimalState.Run;

            if (m_EnableDebugLog)
            {
                Debug.Log($"[Animal] Run -> Player, SetDestination={hasPath}", this);
            }

            return;
        }

        m_Agent.stoppingDistance = 0f;

        float distanceToSpawn = Vector3.Distance(transform.position, m_SpawnPosition);
        if (distanceToSpawn > m_ReturnThreshold)
        {
            m_Agent.isStopped = false;
            m_Agent.speed = m_WalkSpeed;
            bool hasPath = m_Agent.SetDestination(m_SpawnPosition);
            m_State = AnimalState.Walk;

            if (m_EnableDebugLog)
            {
                Debug.Log($"[Animal] Walk -> Spawn, SetDestination={hasPath}", this);
            }
        }
        else
        {
            m_Agent.ResetPath();
            m_Agent.isStopped = true;
            m_State = AnimalState.Idle;

            if (m_EnableDebugLog)
            {
                Debug.Log("[Animal] Idle at spawn", this);
            }
        }
    }

    private bool TryGetPlayerInRange(out Transform player)
    {
        Collider[] hits = Physics.OverlapSphere(transform.position, m_DetectRadius);

        if (m_LogDetectedObjects && m_EnableDebugLog)
        {
            for (int i = 0; i < hits.Length; i++)
            {
                Debug.Log($"[Animal] Detected: {hits[i].name}, Tag={hits[i].tag}", hits[i]);
            }
        }

        for (int i = 0; i < hits.Length; i++)
        {
            if (hits[i].CompareTag(m_PlayerTag))
            {
                player = hits[i].transform;
                return true;
            }
        }

        player = null;
        return false;
    }

    private void UpdateAnimator()
    {
        if (m_Animator == null || m_Agent == null)
        {
            return;
        }

        m_Animator.SetInteger(m_StateParam, (int)m_State);
        m_Animator.SetFloat(m_SpeedParam, m_Agent.velocity.magnitude);
    }

    private void LogState()
    {
        if (!m_EnableDebugLog || m_Agent == null)
        {
            return;
        }

        m_LogTimer -= Time.deltaTime;
        if (m_LogTimer > 0f)
        {
            return;
        }

        m_LogTimer = 1f;

        Debug.Log(
            $"[Animal] State={m_State}, OnNavMesh={m_Agent.isOnNavMesh}, Speed={m_Agent.speed}, " +
            $"Velocity={m_Agent.velocity.magnitude}, HasPath={m_Agent.hasPath}",
            this);
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, m_DetectRadius);
    }
}