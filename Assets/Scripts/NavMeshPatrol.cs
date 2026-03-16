using UnityEngine;
using UnityEngine.AI; // สำคัญ! ต้องมีบรรทัดนี้เพื่อใช้ NavMesh

public class NavMeshPatrol : MonoBehaviour
{
    public Transform[] waypoints; // ลากจุดเป้าหมาย (Cube/Empty) มาใส่ในนี้หลายๆ จุด
    private int currentWaypointIndex = 0;
    private NavMeshAgent agent;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();

        // สั่งให้เดินไปจุดแรกทันที
        if (waypoints.Length > 0)
        {
            agent.SetDestination(waypoints[0].position);
        }
    }

    void Update()
    {
        // เช็คว่าเดินถึงเป้าหมายหรือยัง (remainingDistance คือระยะห่างที่เหลือ)
        if (!agent.pathPending && agent.remainingDistance < 0.5f)
        {
            GoToNextPoint();
        }
    }

    void GoToNextPoint()
    {
        // ถ้าไม่มีจุดเดิน ก็จบ
        if (waypoints.Length == 0) return;

        // ขยับ index ไปจุดถัดไป (ใช้ % เพื่อให้วนกลับมาจุดแรกเมื่อถึงจุดสุดท้าย)
        currentWaypointIndex = (currentWaypointIndex + 1) % waypoints.Length;

        // สั่งเดิน
        agent.SetDestination(waypoints[currentWaypointIndex].position);
    }
}