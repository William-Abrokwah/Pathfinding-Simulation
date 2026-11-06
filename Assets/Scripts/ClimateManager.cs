using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class ClimateManager : MonoBehaviour
{
    [Header("References")]
    public GridManager gridManager;
    public ClimateRegion climateRegionPrefab;

    [Header("Spawning")]
    public float minRadius = 1f;
    public float maxRadius = 3f;

    [Header("Region Persistence")]
    public float minLifetime = 3f;
    public float maxLifetime = 5f;

    private List<ClimateRegion> climateRegions = new List<ClimateRegion>();
    private List<ClimateRegion> plantRegions = new List<ClimateRegion>();

    public void SpawnInitialRegions(int numberOfRegions)
    {
        for (int i = 0; i < numberOfRegions; i++) {
            ClimateRegion region = TrySpawnRegion();

            if (region != null)
            {
                StartCoroutine(RegionLifecycle(region));
            }
        }
        
        ApplyClimateRegions();

        // Notify all observers after region effects are updated
        gridManager.NotifyGridChanged();

        Debug.Log("Spawned " + climateRegions.Count + " climate regions.");
    }

    public ClimateRegion TrySpawnRegion()
    {   
        ClimateRegion region = null;

        // region's y world position
        float regionY = gridManager.grid[0, 0].worldPosition.y + 0.1f;

        // Random climate type
        ClimateType type = (ClimateType)Random.Range(0, 4);

        // Random polygon shape and size
        int sides = Random.Range(3, 7); // 3, 4, 5, or 6
        float radius = Random.Range(minRadius, maxRadius);

        int maxAttempts = 100;
        Vector3 position;
        bool validPosition;

        // Finding a position without overlapping other regions
        for (int attempt = 0; attempt < maxAttempts; attempt++)
        {
            // Random x and z world position inside the grid
            float x = Random.Range(gridManager.minX + radius, gridManager.maxX - radius);
            float z = Random.Range(gridManager.minZ + radius, gridManager.maxZ - radius);

            // Instializing region's world position
            position = new Vector3(x, regionY, z);

            validPosition = true;
            foreach (ClimateRegion existingRegion in climateRegions)
            {
                // Determining the distance between the region's center and an existing region's center
                float distance = Vector2.Distance(
                    new Vector2(position.x, position.z),
                    new Vector2(
                        existingRegion.transform.position.x,
                        existingRegion.transform.position.z
                    )
                );

                // Calculating minimum distance we want region to have from other regions
                float minDistance = radius + existingRegion.radius;

                // If distance between the regions is less then the minimum distance. Not a valid position.
                if (distance < minDistance)
                {
                    validPosition = false;
                    break;
                }
            }

            // If not a valid position continue to next attempt
            if (!validPosition)
                continue;

            // Spawn region
            region = Instantiate(
                climateRegionPrefab,
                position,
                Quaternion.identity,
                transform
            );

            if (region == null)
                Debug.LogError("Region was not instantiated!");

            region.Initialize(type, sides, radius, GetClimateColor(type));

            climateRegions.Add(region);

            // Add Plants region to plantRegions
            if (region.climateType == ClimateType.Plants)
                plantRegions.Add(region);

            return region;
        }

        Debug.LogWarning("Could not find a valid position for the climate region");

        return region;
    }

    IEnumerator RegionLifecycle(ClimateRegion region)
    {
        // Wait for the region's random lifetime
        float lifetime = Random.Range(minLifetime, maxLifetime);
        yield return new WaitForSeconds(lifetime);

        RemoveRegion(region);

        // Try to spawn a replacement
        ClimateRegion replacement = null;

        while (replacement == null)
        {
            yield return new WaitForSeconds(0.5f);

            replacement = TrySpawnRegion();
        }

        ApplyClimateRegion(replacement);
        gridManager.NotifyGridChanged();

        // Start the replacement's lifetime cycle
        StartCoroutine(RegionLifecycle(replacement));
    }

    public void RemoveRegion(ClimateRegion region)
    {
        // Remove the expired region from climateRegions
        region.ClearRegionNodes();

        climateRegions.Remove(region);

        // If region is a Plants region, remove also from plantsRegions
        if (region.climateType == ClimateType.Plants)
            plantRegions.Remove(region);

        Destroy(region.gameObject);
    }

    public void ApplyClimateRegion(ClimateRegion region)
    {
        foreach (Node node in gridManager.grid)
        {
            // Don't waste time on nodes not in radius of region
            float distance = Vector2.Distance(
                new Vector2(node.worldPosition.x, node.worldPosition.z),
                new Vector2(region.transform.position.x, region.transform.position.z));
                
            if (distance > region.radius)
                continue;

            // If a node is in a region, add node to region's list, and update node's properties accordingly
            if (region.ContainsPoint(node.worldPosition))
            {                  
                region.AddNodeToRegion(node);
                
                switch(region.climateType)
                {
                    case ClimateType.Fire:
                        node.costMultiplier = 1f;
                        node.climateType = ClimateType.Fire;
                        break;

                    case ClimateType.Flood:
                        node.costMultiplier = 4f;
                        node.climateType = ClimateType.Flood;
                        break;

                    case ClimateType.Desert:
                        node.costMultiplier = 2f;
                        node.climateType = ClimateType.Desert;
                        break;

                    case ClimateType.Plants:
                        node.costMultiplier = 0.67f;
                        node.climateType = ClimateType.Plants;
                        break;
                }
            }
        }
    }

    public void ApplyClimateRegions()
    {
        // Reset all nodes
        foreach (Node node in gridManager.grid)
        {
            node.costMultiplier = 1f;
            node.climateType = ClimateType.None;
        }

        // Apply active region effects
        foreach (ClimateRegion region in climateRegions)
        {
            ApplyClimateRegion(region);
        }
    }

    // Should make it the closest available after
    // Finds the closest Plants region relative to a position
    public ClimateRegion GetClosetPlantRegion(Vector3 position)
    {
        ClimateRegion closestRegion = null;
        float closestDistance = float.MaxValue;

        foreach (ClimateRegion region in plantRegions)
        {   
            // Skip regions that are already full
            if (!region.HasCapacity())
                continue;
                
            // Distance from position to region's center
            float distance = Vector2.Distance(
                new Vector2(position.x, position.z),
                new Vector2(region.transform.position.x, region.transform.position.z)
            );
            
            // Approximate distance to region boundary
            // Set to 0 if alreadly inside closest Plants region
            distance = Mathf.Max(0f, distance - region.radius);

            // Update if there is a closer region
            if (distance < closestDistance)
            {
                closestDistance = distance;
                closestRegion = region;
            }
        }

        return closestRegion;
    }


    // Finds a free walkable node in the middle/core of the region 
    public Node GetCoreNodeInRegion(ClimateRegion region, AgentController agent)
    {
        Node coreNode = null;
        float closestToCenter = float.MaxValue;

        foreach (Node node in region.GetRegionNodes())
        {   
            // Skip Node if not walkable
            if (!node.isWalkable)
                continue;

            // Skip Node if another agent is already on it
            if (node.occupant != null && node.occupant != agent)
                continue;

            // Distance from the node to the region's cente
            float distanceToCenter = Vector2.Distance(
                new Vector2(node.worldPosition.x, node.worldPosition.z),
                new Vector2(region.transform.position.x, region.transform.position.z)
            );

            // Pick the node closest to the center of the region
            if (distanceToCenter < closestToCenter)
            {
                closestToCenter = distanceToCenter;
                coreNode = node;
            }
        }

        return coreNode;
    }


    public Color GetClimateColor(ClimateType type)
    {
        switch (type)
        {
            case ClimateType.Flood:
                return Color.blue;

            case ClimateType.Desert:
                return Color.yellow;

            case ClimateType.Plants:
                return Color.green;

            case ClimateType.Fire:
                return Color.red;

            default:
                return Color.white;
        }
    }    
}