using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System.Linq; // จำเป็นสำหรับการใช้ Sort และ OrderBy


public class AStarPathfinding : MonoBehaviour
{
    // Return: List ของ Waypoint ที่เรียงลำดับจาก Start -> Goal
    public List<Waypoint> FindPath(Waypoint start, Waypoint goal)
    {
        // 1. เตรียมตะกร้าข้อมูล
        List<Waypoint> openSet = new List<Waypoint>(); // Set รอตรวจสอบ
        HashSet<Waypoint> closedSet = new HashSet<Waypoint>(); // Set ที่ตรวจสอบแล้ว

        // เก็บเส้นทางย้อนกลับ: cameFrom[จุดลูก] = จุดพ่อแม่
        Dictionary<Waypoint, Waypoint> cameFrom = new Dictionary<Waypoint, Waypoint>();

        // gScore: ระยะทางเดินจริงจากจุดเริ่มต้นถึงปัจจุบัน
        Dictionary<Waypoint, float> gScore = new Dictionary<Waypoint, float>();

        // fScore: ค่าคะแนนรวม (g + h) เอาไว้ตัดสินใจเลือกทางเดิน
        Dictionary<Waypoint, float> fScore = new Dictionary<Waypoint, float>();


        //ตั้งค่าเริ่มต้น 2. 
        openSet.Add(start);
        gScore[start] = 0;
        fScore[start] = Heuristic(start, goal); // ค่า h คือการเดาระยะทาง

        // 3. เริ่มลูปค้นหา
        while (openSet.Count > 0)
        {
            // เลือกจุดที่มี fScore ต่ำที่สุดใน openSet ออกมา (จำลอง Priority Queue)
            Waypoint current = openSet.OrderBy(n => fScore.ContainsKey(n) ? fScore[n] : float.MaxValue).First();

            // ถ้าเจอเป้าหมายแล้ว ให้สร้างเส้นทางย้อนกลับทันที
            if (current == goal)
            {
                return ReconstructPath(cameFrom, current);
            }

            openSet.Remove(current);
            closedSet.Add(current);

            foreach (Waypoint neighbor in current.edges)
            {
                if (closedSet.Contains(neighbor)) continue; // ถ้าเคยตรวจแล้ว ข้ามไป

                // คำนวณ gScore ใหม่ (ระยะทางเก่า + ระยะห่างไปเพื่อนบ้าน)
                float tentative_gScore = gScore[current] + Vector3.Distance(current.transform.position, neighbor.transform.position);

                // ถ้าเพื่อนบ้านนี้ยังไม่เคยอยู่ใน openSet หรือเจอเส้นทางใหม่ที่สั้นกว่าเดิม
                if (!openSet.Contains(neighbor) || tentative_gScore < gScore[neighbor])
                {
                    cameFrom[neighbor] = current; // บันทึกพ่อแม่
                    gScore[neighbor] = tentative_gScore;
                    fScore[neighbor] = gScore[neighbor] + Heuristic(neighbor, goal);

                    if (!openSet.Contains(neighbor))
                    {
                        openSet.Add(neighbor);
                    }
                }

            }

        }

        return null;
    }

    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    // ฟังก์ชัน Heuristic: ใช้ระยะทางเส้นตรง (Euclidean Distance) ในการเดา
    float Heuristic(Waypoint a, Waypoint b)
    {
        return Vector3.Distance(a.transform.position, b.transform.position);
    }

    // ฟังก์ชันสร้างเส้นทางย้อนกลับ: ไล่จาก Goal -> Start แล้วกลับด้าน List
    List<Waypoint> ReconstructPath(Dictionary<Waypoint, Waypoint> cameFrom, Waypoint current)
    {
        List<Waypoint> totalPath = new List<Waypoint>();
        totalPath.Add(current);

        while (cameFrom.ContainsKey(current))
        {
            current = cameFrom[current];
            totalPath.Add(current);
        }

        totalPath.Reverse(); // กลับหัวให้เป็น Start -> Goal
        return totalPath;
    }
}
