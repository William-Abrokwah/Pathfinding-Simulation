using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class ClimateManager : MonoBehaviour
{
    [Header("References")]
    public GridManager gridManager;
    public ClimateRegion climateRegionPrefab;

    [Header("Spawning")]
    public int numberOfRegions = 10;
    public float minRadius = 1f;
    public float maxRadius = 3f;

    [Header("Region Persistence")]
    public float minLifetime = 3f;
    public float maxLifetime = 5f;

    private List<ClimateRegion> climateRegions = new List<ClimateRegion>();

    void Start()
    {
        SpawnInitialRegions();
    }

    void SpawnInitialRegions()
    {
        for (int i = 0; i < numberOfRegions; i++) {
            ClimateRegion region = TrySpawnRegion();

            if (region != null)
            {
                StartCoroutine(RegionLifecycle(region));
            }
        }
        
        ApplyClimateRegions();
        Debug.Log("Spawned " + climateRegions.Count + " climate regions.");
    }

    public ClimateRegion TrySpawnRegion()
    {
        ClimateRegion region = null;

        Vector3 firstNode = gridManager.grid[0, 0].worldPosition;
        Vector3 lastNode = gridManager.grid[
            gridManager.gridWidth - 1,
            gridManager.gridHeight - 1
        ].worldPosition;

        // Area Bounds
        float minX = Mathf.Min(firstNode.x, lastNode.x);
        float maxX = Mathf.Max(firstNode.x, lastNode.x);
        float minZ = Mathf.Min(firstNode.z, lastNode.z);
        float maxZ = Mathf.Max(firstNode.z, lastNode.z);

        int maxAttempts = 100;

        // Random climate type
        ClimateType type = (ClimateType)Random.Range(0, 4);

        // Random polygon shape and size
        int sides = Random.Range(3, 7); // 3, 4, 5, or 6
        float radius = Random.Range(minRadius, maxRadius);

        bool validPosition = false;
        Vector3 position = Vector3.zero;

        // Finding a position without overlapping other regions
        for (int attempt = 0; attempt < maxAttempts; attempt++)
        {
            // Random position inside the grid
            float x = Random.Range(minX, maxX);
            float z = Random.Range(minZ, maxZ);

            position = new Vector3(x, firstNode.y + 0.1f, z);

            validPosition = true;
            foreach (ClimateRegion existingRegion in climateRegions)
            {
                float distance = Vector2.Distance(
                    new Vector2(position.x, position.z),
                    new Vector2(
                        existingRegion.transform.position.x,
                        existingRegion.transform.position.z
                    )
                );

                float minDistance = radius + existingRegion.radius;

                if (distance < minDistance)
                {
                    validPosition = false;
                    break;
                }
            }

            if (!validPosition)
                continue;
            
            // Spawn region
            region = Instantiate(
                climateRegionPrefab,
                position,
                Quaternion.identity,
                transform
            );

            region.Initialize(type, sides, radius, GetClimateColor(type));

            climateRegions.Add(region);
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

        // Remove the expired region
        climateRegions.Remove(region);
        Destroy(region.gameObject);

        // Update grid effects
        ApplyClimateRegions();

        // Try to spawn a replacement
        ClimateRegion replacement = null;

        while (replacement == null)
        {
            yield return new WaitForSeconds(0.5f);

            replacement = TrySpawnRegion();
        }

        ApplyClimateRegions();

        // Start the replacement's lifetime cycle
        StartCoroutine(RegionLifecycle(replacement));
    }

    public void ApplyClimateRegions()
    {
        // Reset all nodes
        foreach (Node node in gridManager.grid)
        {
            node.isOnFire = false;
            node.costMultiplier = 1f;
        }

        // Apply active region effects
        foreach (Node node in gridManager.grid)
        {
            foreach (ClimateRegion region in climateRegions)
            {
                if (region.ContainsPoint(node.worldPosition))
                {
                    switch(region.regionType)
                    {
                        case ClimateType.Fire:
                            node.isOnFire = true;
                            node.costMultiplier = 8f;
                            break;

                        case ClimateType.Flood:
                            node.costMultiplier = 4f;
                            break;

                        case ClimateType.Desert:
                            node.costMultiplier = 2f;
                            break;

                        case ClimateType.Plants:
                            node.costMultiplier = 0.67f;
                            break;
                    }

                    break;
                }
            }
        }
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