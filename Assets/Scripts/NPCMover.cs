using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class NPCMover : MonoBehaviour
{
    public AStarPathfinding pathfinder; // ลาก GameManager ที่มี A* มาใส่
    public Transform target;            // ลากวัตถุเป้าหมาย (เช่น Sphere หรือ Cube) มาใส่
    public float speed = 5f;            // ความเร็วการเดิน

    private void Start()
    {

    }

    void Update()
    {
        // กด Spacebar เพื่อสั่งให้เดิน (เพื่อความง่ายในการเทส)
        if (Input.GetKeyDown(KeyCode.Space))
        {
            StartCoroutine(MoveToTarget());
        }
    }

    IEnumerator MoveToTarget()
    {
        // 1. หา Waypoint ที่ใกล้ตัวเราที่สุด (Start Node)
        Waypoint startNode = GetClosestWaypoint(transform.position);

        // 2. หา Waypoint ที่ใกล้เป้าหมายที่สุด (Goal Node)
        Waypoint goalNode = GetClosestWaypoint(target.position);

        // 3. คำนวณเส้นทาง
        List<Waypoint> path = pathfinder.FindPath(startNode, goalNode);

        if (path != null)
        {
            // 4. เริ่มเดินตามเส้นทางทีละจุด
            foreach (Waypoint wp in path)
            {
                // หมุนหน้าไปหาจุดที่จะเดินไป
                transform.LookAt(wp.transform);

                // เดินไปเรื่อยๆ จนกว่าจะถึงจุดนั้น (ใช้ Vector3.MoveTowards)
                while (Vector3.Distance(transform.position, wp.transform.position) > 0.1f)
                {
                    transform.position = Vector3.MoveTowards(transform.position, wp.transform.position, speed * Time.deltaTime);
                    yield return null; // รอเฟรมถัดไป
                }
            }
            Debug.Log("ถึงเป้าหมายแล้ว!");
        }
        else
        {
            Debug.LogError("ไม่เจอเส้นทาง!");
        }
    }

    // ฟังก์ชันหา Waypoint ที่ใกล้ที่สุด โดยการวนลูปเช็คทุกอันในฉาก
    Waypoint GetClosestWaypoint(Vector3 position)
    {
        Waypoint[] allWaypoints = FindObjectsOfType<Waypoint>();

        Waypoint closest = null;
        float minDistance = Mathf.Infinity;

        foreach (Waypoint wp in allWaypoints)
        {
            float dist = Vector3.Distance(position, wp.transform.position);
            if (dist < minDistance)
            {
                minDistance = dist;
                closest = wp;
            }
        }
        return closest;
    }
}