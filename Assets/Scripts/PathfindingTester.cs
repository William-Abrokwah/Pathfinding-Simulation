using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class PathfindingTester : MonoBehaviour
{
    [Header("References")]
    public AStar aStar;
    public AgentController agent;
    public Transform startPoint;
    public Transform targetPoint;

    private List<Node> path;

    void Start()
    {
        FindPath();
    }

    void Update()
    {
        if (Keyboard.current != null && Keyboard.current.rKey.wasPressedThisFrame)
        {
            FindPath();
        }
    }

    void FindPath()
    {
        path = aStar.FindPath(startPoint.position, targetPoint.position);

        if (path != null)
        {
            Debug.Log("Path found! Number of nodes: " + path.Count);
            agent.SetPath(path);
        } 
        else
        {
            Debug.LogWarning("No path found!");
        }
    }

    void OnDrawGizmos()
    {
        if (path == null) return;

        Gizmos.color = Color.yellow;

        for (int i = 0; i < path.Count; i++)
        {
            Vector3 position = path[i].worldPosition + Vector3.up * 0.1f;
            Gizmos.DrawSphere(position, 0.15f);

            if (i > 0)
            {
                Vector3 previousPosition =
                    path[i - 1].worldPosition + Vector3.up * 0.1f;

                Gizmos.DrawLine(previousPosition, position);
            }
        }
    }
}