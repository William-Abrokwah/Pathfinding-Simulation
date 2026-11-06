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

    // The plant region the agent is walking to
    private ClimateRegion targetPlantRegion;

    // Whether the agent is still heading to a plants region or not
    private bool headingToPlants;

    // Tracks how long an agent should wait before moving to the closest Plants region
    private float plantCheckTimer;

    // Tracks if agent has reached their destination
    public bool ReachedDestination;

    // The node the agent is on
    public Node occupiedNode;

    // The next node the agent has claimed
    // Avoids agents walking on the same cell at the same time
    private Node reservedNode;

    // Tracks how long an agent has been blocked by another
    // agent before calculating a new path around them
    private float blockedTimer;

    // How long an agent should wait when blocked
    private float blockedWaitTime = 0.5f;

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

        // Assigning the current occupied node
        occupiedNode = gridManager.GetNodeFromWorldPosition(transform.position);
        occupiedNode.occupant = this;   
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
        ReachedDestination = false;

        CalculatePath();
    }

    public void CalculatePath()
    {
        // If the agent is partway into the next node, plan from there
        Vector3 startPosition = reservedNode != null 
                    ? reservedNode.worldPosition 
                    : transform.position;

        currentPath = AStar.FindPath(gridManager, startPosition, destination, this);
        targetNodeIndex = 0;

        // If no path is found, finish stepping into node alreadly reserved
        if (currentPath == null && reservedNode != null)
            currentPath = new List<Node> { reservedNode };
    }

    // Sets Destination to a core node in the closest plant region
    public void MoveToClosestPlantRegion()
    {
        // If heading to a plants region and the region has disappeared, stop moving
        if (headingToPlants && targetPlantRegion == null)
        {
            headingToPlants = false;
            StopMoving();
        }

        // If still walking to a plant region, do nothing
        if (currentPath != null && targetNodeIndex < currentPath.Count)
            return;

        // If already standing in a Plants region, do nothing
        if (occupiedNode != null && occupiedNode.climateType == ClimateType.Plants)
            return;

        if (climateManager == null)
        {
            Debug.LogWarning("ClimateManager reference is missing on AgentController!");
            return;
        }

        // Find the closest plant region
        ClimateRegion targetRegion = climateManager.GetClosetPlantRegion(transform.position);

        // If no region is found, do nothing
        if (targetRegion == null)         
            return;

        // Find closest node fully inside the region to walk to
        Node targetNode = climateManager.GetCoreNodeInRegion(targetRegion, this);

        // If node exists, set destination to that node's world position
        if (targetNode != null)
        {
            SetDestination(targetNode.worldPosition);

            targetPlantRegion = targetRegion;
            headingToPlants = true;
        }
    }

    public void StopMoving()
    {
        hasDestination = false;
        ReachedDestination = false;

        // Finish stepping into the node we already claimed
        currentPath = reservedNode != null ? new List<Node> { reservedNode } : null;
        targetNodeIndex = 0;
    }

    public void MoveAlongPath()
    {
        if (currentPath == null || targetNodeIndex >= currentPath.Count)
        {
            hasDestination = false;
            return;
        }

        Node targetNode = currentPath[targetNodeIndex];

        // If another agent is on the next node then wait
        if (targetNode.occupant != null && targetNode.occupant != this)
        {
            blockedTimer += Time.deltaTime;

            // If waited too long, calculate a path around them
            if (blockedTimer >= blockedWaitTime)
            {
                blockedTimer = 0;
                blockedWaitTime = Random.Range(0.3f, 0.7f);
                CalculatePath();
            }
            return;
        }

        blockedTimer = 0;
        targetNode.occupant = this;
        reservedNode = targetNode;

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

            // If we are occupying a node different then in occupiedNode clear
            // its occupancy and update occupiedNode
            if (occupiedNode != targetNode && occupiedNode.occupant == this)
                occupiedNode.occupant = null;

            // Move targetNode from reservedNode to occupiedNode and
            // reset reservedNode
            occupiedNode = targetNode;
            reservedNode = null;

            targetNodeIndex++;

            // Reached destination if on the last node of the path
            if (targetNodeIndex >= currentPath.Count)
                ReachedDestination = true;
        }
    }
}