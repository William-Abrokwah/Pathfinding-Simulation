using UnityEngine;
using System.Collections.Generic;

public class HouseManager : MonoBehaviour
{
    [Header("References")]
    public GridManager gridManager;
    public House housePrefab;

    [Header("Spawning")]
    public int numberOfHouses = 10;
    public Vector2 houseSize = new Vector2(2f,2f);
    
    private List<House> houses = new List<House>();

    void Start()
    {
        SpawnHouses();
    }

    private void SpawnHouses()
    {
        for (int i = 0; i < numberOfHouses; i++)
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
}