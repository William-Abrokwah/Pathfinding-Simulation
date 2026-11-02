using UnityEngine;
using System.Collections.Generic;

public class AgentController : MonoBehaviour, GridObserver
{   
    [Header("References")]
    public GridManager gridManager;

    [Header("Movement")]
    public float baseSpeed = 3.5f;

    public List<Node> currentPath;
    private int targetNodeIndex;

    private Vector3 destination;
    private bool hasDestination;

    private void OnEnable()
    {   
        if (gridManager != null)
            gridManager.RegisterObserver(this);
    }

    public void setGridManager(GridManager gridManager)
    {
        this.gridManager = gridManager;

        if (gridManager != null)
            gridManager.RegisterObserver(this);    
    }

    private void OnDisable()
    {   
        if (gridManager != null)
            gridManager.UnregisterObserver(this);
    }

    // For later consideration. Maybe instead calculating a new path 
    // everytime grid changes, detect if terrain changes affect the 
    // existing path with maybe something like IsCurrentPathValid() 
    // and storing planned costs.
    public void OnGridChanged()
    {
        if (hasDestination)
        {
            RecalculatePath();
        }
    }

    // Set a destination and calculate a path
    public void SetDestination(Vector3 target)
    {
        destination = target;
        hasDestination = true;

        RecalculatePath();
    }

    public void RecalculatePath()
    {
        currentPath = AStar.FindPath(gridManager, transform.position, destination);
        targetNodeIndex = 0;
    }

    void Update()
    {
        if (currentPath == null)
            return;

        if (targetNodeIndex >= currentPath.Count)
        {
            hasDestination = false;
            return;
        }

        MoveAlongPath();
    }

    public void MoveAlongPath()
    {
        Node targetNode = currentPath[targetNodeIndex];
        Vector3 currentWaypoint = targetNode.worldPosition;
        
        // Keep the agent's current height.
        currentWaypoint.y = transform.position.y;

        // Adjust movement speed based on terrain
        float movementSpeed = targetNode.isOnFire 
            ? baseSpeed 
            : baseSpeed / targetNode.costMultiplier;

        // Move towards waypoint
        transform.position = Vector3.MoveTowards(transform.position, currentWaypoint, movementSpeed * Time.deltaTime);

        // Check if agent has reached waypoint
        if (transform.position == currentWaypoint)
        {
            targetNodeIndex++;     
        }     
    }
}