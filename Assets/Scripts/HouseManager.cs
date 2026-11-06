using UnityEngine;
using System.Collections.Generic;

public class HouseManager : MonoBehaviour
{
    [Header("References")]
    public GridManager gridManager;
    public House housePrefab;

    [Header("Spawning")]
    public Vector2 houseSize = new Vector2(2f,2f);
    
    private List<House> houses = new List<House>();

    public void SpawnHouses(int n)
    {
        for (int i = 0; i < n; i++)
        {
            House house = TrySpawnHouse();

            if (house != null)
            {
                houses.Add(house);
            }
        }

        Debug.Log("Spawned " + houses.Count + " houses.");
        gridManager.NotifyGridChanged();
    }

    House TrySpawnHouse()
    {
        // House dimensions in terms of cells
        int houseWidth = Mathf.CeilToInt(houseSize.x / gridManager.cellSize);
        int houseDepth = Mathf.CeilToInt(houseSize.y / gridManager.cellSize);

        int maxAttempts = 100;

        // Randomize rotation
        int direction = Random.Range(0, 4);
        Quaternion rotation = Quaternion.Euler(0, direction * 90f, 0);

        for (int attempt = 0; attempt < maxAttempts; attempt++)
        {
            // Picking a random grid coordinate where bottom-left corner of the house will start
            int x = Random.Range(0, gridManager.gridWidth - houseWidth + 1);
            int z = Random.Range(0, gridManager.gridHeight - houseDepth + 1);

            // Check if cells are available for house
            if (!CanPlaceHouse(x, z, houseWidth, houseDepth))
                continue;

            // Calculate the world position of the house's center
            float worldX = gridManager.minX + (x + houseWidth / 2f) * gridManager.cellSize;
            float worldZ = gridManager.minZ + (z + houseDepth / 2f) * gridManager.cellSize;

            Vector3 position = new Vector3(worldX, 0, worldZ);

            House house = Instantiate(
                housePrefab,
                position,
                rotation,
                transform
            );

            // Mark occupied grid cells as unwalkable
            for (int i = x; i < x + houseWidth; i++)
            {
                for (int j = z; j < z + houseDepth; j++)
                {
                    Node node = gridManager.GetNode(i, j);
                    if (node != null)
                        node.isWalkable = false;
                }
            }

            house.size = houseSize;
            house.gridX = x;
            house.gridZ = z;
            house.gridWidth = houseWidth;
            house.gridDepth = houseDepth;

            return house;
        }
        
        Debug.LogWarning("Could not find a valid position for a house.");
        return null;
    }

    bool CanPlaceHouse(int startX, int startZ, int width, int depth)
    {   
        // Expand the checking area by one cell in every direction
        int minX = startX - 1;
        int maxX = startX + width;
        int minZ = startZ - 1;
        int maxZ = startZ + depth;

        for (int x = minX; x <= maxX; x++)
        {
            for (int z = minZ; z <= maxZ; z++)
            {
                Node node = gridManager.GetNode(x, z);

                if (node == null || !node.isWalkable)
                    return false;
            }
        }
        return true;
    }

    public House GetRandomHouse()
    {
        if (houses.Count == 0)
            return null;

        return houses[Random.Range(0, houses.Count)];
    }

    // Gets the free node next to the house closest to a position
    public Node GetFreeNodeNextToHouse(House house, Vector3 fromPosition, AgentController agent)
    {
        Node closestNode = null;
        float closestDistance = float.MaxValue;

        // Loop over the 1-cell perimeter of cells around the house
        for (int x = house.gridX - 1; x <= house.gridX + house.gridWidth; x++)
        {
            for (int z = house.gridZ - 1; z <= house.gridZ + house.gridDepth; z++)
            {
                Node node = gridManager.GetNode(x, z);

                // Skip cell if outside the grid, inside the house, on fire
                if (node == null || !node.isWalkable || node.climateType == ClimateType.Fire)
                    continue;

                // Skip cell if occupied
                if (node.occupant != null && node.occupant != agent)
                    continue;

                // Determining the closest cell to agent
                float distance = Vector3.Distance(node.worldPosition, fromPosition);
                if (distance < closestDistance)
                {
                    closestDistance = distance;
                    closestNode = node;
                }
            }
        }

        return closestNode;
    }
}