using UnityEngine;
using System.Collections.Generic;

public class AgentController : MonoBehaviour
{
    [Header("Movement")]
    public float baseSpeed = 3.5f;

    private List<Node> currentPath;
    private int targetNodeIndex;
    
    public void SetPath(List<Node> path)
    {
        currentPath = path;
        targetNodeIndex = 0;
    }

    void Update()
    {
        if (currentPath == null || targetNodeIndex >= currentPath.Count)
            return;

        MoveAlongPath();
    }

    // Need to consider repathing


    public void MoveAlongPath()
    {
        Node targetNode = currentPath[targetNodeIndex];
        Vector3 currentWaypoint = targetNode.worldPosition;

        // Adjust movement speed based on terrain
        float movementSpeed;
        if (!targetNode.isOnFire)
        {
            movementSpeed = baseSpeed;
        }
        else
        {
            movementSpeed = baseSpeed / targetNode.costMultiplier;
        }

        // Move towards waypoint
        transform.position = Vector3.MoveTowards(transform.position, currentWaypoint, baseSpeed * Time.deltaTime);

        // Check if agent has reached waypoint
        if (transform.position == currentWaypoint)
        {
            targetNodeIndex++;     
        }     
    }
}