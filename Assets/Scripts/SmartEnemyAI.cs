using UnityEngine;
using UnityEngine.AI;
using System.Collections.Generic;

public class SmartEnemyAI : MonoBehaviour
{
    // --- Config ---
    [Header("Settings")]
    public float walkSpeed = 3.5f;
    public float runSpeed = 6.0f;
    public float attackRange = 1.5f;
    public float attackCooldown = 2.0f;

    [Header("Sensor")]
    public float viewRadius = 10f;
    [Range(0, 360)] public float viewAngle = 90f;
    public float eyeHeight = 1.6f; // [เพิ่ม] ความสูงระดับสายตา
    public LayerMask targetMask;
    public LayerMask obstacleMask;

    // --- References ---
    [Header("References")]
    public Transform player;
    public List<Transform> waypoints;
    public Animator animator;

    private NavMeshAgent agent;
    private int currentWaypointIndex = 0;
    private float lastAttackTime;

    // --- FSM States ---
    public enum State { Patrol, Chase, Attack }
    [Header("Current State")]
    public State currentState;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        currentState = State.Patrol;
        agent.speed = walkSpeed;

        if (player == null && GameObject.FindGameObjectWithTag("Player"))
        {
            player = GameObject.FindGameObjectWithTag("Player").transform;
        }

        if (animator == null) animator = GetComponentInChildren<Animator>();
    }

    void Update()
    {
        // [เพิ่ม] เช็คว่ากำลังเดินบนโคลนหรือไม่?
        CheckSurfaceCost();

        switch (currentState)
        {
            case State.Patrol:
                PatrolLogic();
                CheckForPlayer();
                break;
            case State.Chase:
                ChaseLogic();
                break;
            case State.Attack:
                AttackLogic();
                break;
        }

        UpdateAnimationAndEffects();
    }

    // [ใหม่] ฟังก์ชันเช็คพื้นเพื่อลดความเร็ว
    void CheckSurfaceCost()
    {
        // ถ้าไม่ได้อยู่บน NavMesh ไม่ต้องเช็ค
        if (!agent.isOnNavMesh) return;

        NavMeshHit hit;

        // ยิงเช็คพื้นตรงจุดที่ยืนอยู่ (SamplePosition)
        // 1.0f คือระยะค้นหาจากจุดยืน
        if (NavMesh.SamplePosition(transform.position, out hit, 1.0f, NavMesh.AllAreas))
        {
            // hit.mask คือค่า Bitmask ของพื้นที่ยืนอยู่ (เช่น 1, 8, 16...)
            // เราต้องแปลง Bitmask กลับเป็น Index (0, 1, 2, 3...) เพื่อใช้กับ GetAreaCost

            int mask = hit.mask;
            int index = 0;

            // สูตรวนลูปหาว่า Bit ไหนเป็น 1 เพื่อหา Index
            while ((mask >>= 1) > 0)
            {
                index++;
            }

            // ดึงค่า Cost จาก Index ที่หาได้
            float cost = NavMesh.GetAreaCost(index);

            // --- Logic ปรับความเร็ว ---
            // สมมติว่า Walkable = 1, Mud = 10
            if (cost > 5.0f)
            {
                // ถ้า Cost สูงกว่า 5 (เดินในโคลน) ให้เดินช้าลงมากๆ
                agent.speed = 2.0f;
            }
            else
            {
                // ถ้าพื้นปกติ ให้ใช้ความเร็วตาม State ปัจจุบัน
                if (currentState == State.Chase)
                    agent.speed = runSpeed;
                else
                    agent.speed = walkSpeed;
            }
        }
    }

    void UpdateAnimationAndEffects()
    {
        if (animator == null) return;
        float currentSpeed = agent.velocity.magnitude;
        animator.SetFloat("Speed", currentSpeed);
    }

    void PatrolLogic()
    {
        agent.speed = walkSpeed;
        if (waypoints.Count == 0) return;

        agent.SetDestination(waypoints[currentWaypointIndex].position);

        if (!agent.pathPending && agent.remainingDistance < 0.5f)
        {
            currentWaypointIndex = (currentWaypointIndex + 1) % waypoints.Count;
        }
    }

    void ChaseLogic()
    {
        agent.speed = runSpeed;
        agent.SetDestination(player.position);

        float distanceToPlayer = Vector3.Distance(transform.position, player.position);

        if (distanceToPlayer <= attackRange)
        {
            currentState = State.Attack;
        }

        if (distanceToPlayer > viewRadius * 1.5f)
        {
            currentState = State.Patrol;
        }
    }

    void AttackLogic()
    {
        agent.ResetPath();

        // [แก้] LookAt ให้หมุนแต่แกน Y (ตัวไม่เอียงตามความสูงผู้เล่น)
        Vector3 targetPostition = new Vector3(player.position.x, transform.position.y, player.position.z);
        transform.LookAt(targetPostition);

        if (Time.time > lastAttackTime + attackCooldown)
        {
            if (animator != null)
            {
                animator.SetFloat("Speed", 0);
                animator.SetTrigger("Attack");
                lastAttackTime = Time.time;
            }
        }

        float distanceToPlayer = Vector3.Distance(transform.position, player.position);
        if (distanceToPlayer > attackRange)
        {
            currentState = State.Chase;
        }
    }

    void CheckForPlayer()
    {
        if (player == null) return;

        Vector3 eyePos = transform.position + Vector3.up * eyeHeight; // [แก้] จุดตา
        Vector3 dirToTarget = (player.position - transform.position).normalized;
        float distToTarget = Vector3.Distance(transform.position, player.position);

        if (distToTarget < viewRadius)
        {
            // [แก้] 1. เพิ่มการเช็ค FOV (มุมมองด้านหน้า)
            if (Vector3.Angle(transform.forward, dirToTarget) < viewAngle / 2)
            {
                // [แก้] 2. Raycast จากระดับสายตา
                // ยิงไปที่ player.position (เท้า) หรือ player center ก็ได้
                if (!Physics.Raycast(eyePos, dirToTarget, distToTarget, obstacleMask))
                {
                    currentState = State.Chase;
                }
            }
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            currentState = State.Chase;
        }
    }

    private void OnDrawGizmos()
    {
        Vector3 eyePos = transform.position + Vector3.up * eyeHeight;

        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(eyePos, viewRadius);

        Vector3 viewAngleA = DirFromAngle(-viewAngle / 2, false);
        Vector3 viewAngleB = DirFromAngle(viewAngle / 2, false);

        Gizmos.color = Color.blue;
        Gizmos.DrawLine(eyePos, eyePos + viewAngleA * viewRadius);
        Gizmos.DrawLine(eyePos, eyePos + viewAngleB * viewRadius);

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRange);
    }

    public Vector3 DirFromAngle(float angleInDegrees, bool angleIsGlobal)
    {
        if (!angleIsGlobal)
        {
            angleInDegrees += transform.eulerAngles.y;
        }
        return new Vector3(Mathf.Sin(angleInDegrees * Mathf.Deg2Rad), 0, Mathf.Cos(angleInDegrees * Mathf.Deg2Rad));
    }
}