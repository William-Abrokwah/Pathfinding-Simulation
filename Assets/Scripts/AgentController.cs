using UnityEngine;
using System.Collections.Generic;

public class AgentController : MonoBehaviour, GridObserver
{   
    [Header("References")]
    public GridManager gridManager;
    public ClimateManager climateManager;

    [Header("Movement")]
    public float baseSpeed = 3.5f;

    public List<Node> currentPath;
    private int targetNodeIndex;

    private Vector3 destination;
    private bool hasDestination;

    private float plantCheckTimer;

    public bool isVehicle;

    void Update()
    {
        if (!isVehicle)
        {
            plantCheckTimer -= Time.deltaTime;

            // Check if the timer has counted down to zero or below.
            // If true, reset timer to 1s and move to closest plant region
            if (plantCheckTimer <= 0)
            {
                plantCheckTimer = 1f;
                MoveToClosestPlantRegion();
            }
        }

        // Move along the path every frame
        MoveAlongPath();
    }

    private void OnEnable()
    {   
        if (gridManager != null)
            gridManager.RegisterObserver(this);
    }

    public void SetGridManager(GridManager gridManager)
    {   
        // Prevent duplicate observers
        if (this.gridManager != null)
            this.gridManager.UnregisterObserver(this);

        this.gridManager = gridManager;

        if (gridManager != null)
            gridManager.RegisterObserver(this);    
    }

    public void SetClimateManager(ClimateManager climateManager)
    {
        this.climateManager = climateManager;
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
        // If Grid has changed. Calculate a new path to the destination.
        if (hasDestination)
        {
            CalculatePath();
        }
    }

    // Set a destination and calculate a path
    public void SetDestination(Vector3 target)
    {
        destination = target;
        hasDestination = true;

        CalculatePath();
    }

    public void CalculatePath()
    {
        currentPath = AStar.FindPath(gridManager, transform.position, destination, isVehicle);
        targetNodeIndex = 0;
    }

    // Sets Destination to a core node in the closest plant region
    public void MoveToClosestPlantRegion()
    {
        if (climateManager == null)
        {
            Debug.LogWarning("ClimateManager reference is missing on AgentController!");
            return;
        }

        // Find the closest plant region
        ClimateRegion targetRegion = climateManager.GetClosetPlantRegion(transform.position);

        if (targetRegion == null)
        {
            Debug.Log("No plant regions found!");
            return;
        }

        // Find closest node fully inside the region to walk to
        Node targetNode = climateManager.GetCoreNodeInRegion(targetRegion);

        // If node exists, set destination to that node's world position
        if (targetNode != null)
        {
            SetDestination(targetNode.worldPosition);
        }
    }

    public void MoveAlongPath()
    {
        if (currentPath == null || targetNodeIndex >= currentPath.Count)
        {
            hasDestination = false;
            return;
        }

        Node targetNode = currentPath[targetNodeIndex];
        Vector3 currentWaypoint = targetNode.worldPosition;

        // Keep the agent's current height.
        currentWaypoint.y = transform.position.y;

        // Adjust movement speed based on terrain
        float movementSpeed;
        if (targetNode.climateType == ClimateType.Fire)
        {
            movementSpeed = baseSpeed;
        } 
        else 
        {
            movementSpeed = baseSpeed / targetNode.GetCostMultiplier(isVehicle);
        }

        // Move towards waypoint
        transform.position = Vector3.MoveTowards(transform.position, currentWaypoint, movementSpeed * Time.deltaTime);

        // Check if agent has reached waypoint using a small distance threshold
        float distanceToWayPoint = Vector3.Distance(transform.position, currentWaypoint);

        // If agent is close enough to waypoint, snap to it
        if (distanceToWayPoint <= 0.05f)
        {
            transform.position = currentWaypoint;
            targetNodeIndex++;  
        }    
    }
}