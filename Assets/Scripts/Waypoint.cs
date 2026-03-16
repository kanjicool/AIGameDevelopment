using UnityEngine;

public class Waypoint : MonoBehaviour
{
    public Waypoint[] edges;
    
    void Start()
    {
        
    }

    void Update()
    {
        
    }

    void OnDrawGizmos()
    {
        Gizmos.color = Color.green;
        foreach (Waypoint e in edges)
        {
            Gizmos.DrawLine(transform.position, e.gameObject.transform.position);
        }
    }
}
