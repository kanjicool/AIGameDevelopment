using UnityEngine;
using System.Collections.Generic;

public class TestAI : MonoBehaviour
{
    public AStarPathfinding pathfinding;
    public Waypoint startNode;
    public Waypoint goalNode;

    // เก็บผลลัพธ์เส้นทางไว้ในตัวแปรนี้ เพื่อให้ Update มองเห็น
    private List<Waypoint> storedPath;

    void Start()
    {
        //คำนวณเส้นทางแค่ครั้งเดียวตอนเริ่มเกม
        storedPath = pathfinding.FindPath(startNode, goalNode);

        if (storedPath != null)
        {
            Debug.Log("เจอเส้นทางแล้ว! ความยาว: " + storedPath.Count + " จุด");
        }
        else
        {
            Debug.LogError("หาทางไม่เจอ!");
        }
    }

    void Update()
    {
        if (storedPath != null)
        {
            for (int i = 0; i < storedPath.Count - 1; i++)
            {
                // บวก Vector3.up * 0.5f เข้าไปเพื่อให้เส้นลอยสูงจากพื้นนิดหน่อย จะได้ไม่จมดิน
                Vector3 startPos = storedPath[i].transform.position + Vector3.up * 0.5f;
                Vector3 endPos = storedPath[i + 1].transform.position + Vector3.up * 0.5f;

                Debug.DrawLine(startPos, endPos, Color.red);
            }
        }
    }
}