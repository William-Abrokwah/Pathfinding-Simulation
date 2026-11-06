using UnityEngine;

public class Node
{
    // MOVE PATH ELEMENTS INTO A PATHNODE CLASS after
    public int x;
    public int z;

    public Vector3 worldPosition;

    public float gCost; // Actual Distance from the Start
    public float hCost; // Heuristic Estimate to Goal

    public Node parent;

    public bool isWalkable;
    public ClimateType climateType = ClimateType.None;
    public float costMultiplier;
    
    // The agent standing on, or moving into this node
    public AgentController occupant;

    public Node(Vector3 worldPosition, int x, int z)
    {
        this.worldPosition = worldPosition;

        this.x = x;
        this.z = z;
        
        isWalkable = true;
        costMultiplier = 1f;
        climateType = ClimateType.None;
    }

    public float GetCostMultiplier(bool isVehicle)
    {
        // Vehicles shouldn't be affected by plants
        if (isVehicle && climateType == ClimateType.Plants)
        {
            return 1f;
        }

        return costMultiplier;
    }

    public float FCost()
    {
        return gCost + hCost;
    }
}