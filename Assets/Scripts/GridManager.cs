using UnityEngine;
using System.Collections.Generic;

public class GridManager : MonoBehaviour
{
    [Header("Grid Settings")]
    public int gridWidth = 40;
    public int gridHeight = 30;
    public float cellSize = 1f;

    public Node[,] grid;

    // Grid boundaries (read-only and dynamically returned)
    public float minX => transform.position.x;
    public float maxX => transform.position.x + gridWidth * cellSize;

    public float minZ => transform.position.z;
    public float maxZ => transform.position.z + gridHeight * cellSize;

    private List<GridObserver> observers = new List<GridObserver>();

    public void RegisterObserver(GridObserver observer)
    {
        if (observer != null && !observers.Contains(observer))
            observers.Add(observer);
    }

    public void UnregisterObserver(GridObserver observer)
    {
        if (observer != null)
            observers.Remove(observer);
    }

    public void NotifyGridChanged()
    {
        foreach (GridObserver observer in observers)
        {
            if (observer != null)
                observer.OnGridChanged();
        }
    }

    public void CreateGrid() 
    {
        grid = new Node[gridWidth, gridHeight];

        Vector3 origin = transform.position;

        for (int x = 0; x < gridWidth; x++)
        {
            for (int z = 0; z < gridHeight; z++)
            {
                // center of cell
                Vector3 worldPosition = origin + new Vector3(
                    x * cellSize + cellSize / 2f,
                    0,
                    z * cellSize + cellSize / 2f
                );

                grid[x, z] = new Node(worldPosition, x, z);
            }
        }
    }

    public Node GetNode(int x, int z)
    {
        if (x < 0 || x >= gridWidth||
            z < 0 || z >= gridHeight)
        {
            return null;
        }
        return grid[x, z];
    }

    public Node GetNodeFromWorldPosition(Vector3 worldPosition)
    {
        Vector3 localPosition = worldPosition - transform.position;

        int x = Mathf.FloorToInt(localPosition.x / cellSize);
        int z = Mathf.FloorToInt(localPosition.z / cellSize);

        return GetNode(x, z);
    }

    public List<Node> GetNodeNeighbours(Node node)
    {
        List<Node> neigbours = new List<Node>();

        // Check all surronding cells
        for (int x = -1; x <= 1; x++)
        {
            for (int z = -1; z <= 1; z++)
            {
                // Skip the current node
                if (x == 0 && z == 0) continue;

                int neigbourX = node.x + x;
                int neigbourZ = node.z + z;

                Node neighbour = GetNode(neigbourX, neigbourZ);

                if (neighbour == null || !neighbour.isWalkable)
                    continue;

                // Prevent diagonal movement through blocked corners.
                if (x != 0 && z != 0)
                {
                    Node horizontal = GetNode(node.x + x, node.z);
                    Node vertical = GetNode(node.x, node.z + z);

                    if (horizontal == null || !horizontal.isWalkable ||
                        vertical == null || !vertical.isWalkable)
                    {
                        continue;
                    }
                }

                neigbours.Add(neighbour);
            }
        }

        return neigbours;
    }

    void OnDrawGizmos()
    {
        Gizmos.color = Color.green;

        Vector3 origin = transform.position;

        // Draw vertical grid lines
        for (int x = 0; x <= gridWidth; x++)
        {
            Vector3 start = origin + new Vector3(
                x * cellSize, 0.05f, 0
            );

            Vector3 end = origin + new Vector3(
                x * cellSize, 0.05f, gridHeight * cellSize
            );

            Gizmos.DrawLine(start, end);
        }

        // Draw horizontal grid lines
        for (int z = 0; z <= gridHeight; z++)
        {
            Vector3 start = origin + new Vector3(
                0, 0.05f, z * cellSize
            );

            Vector3 end = origin + new Vector3(
                gridWidth * cellSize, 0.05f, z * cellSize
            );

            Gizmos.DrawLine(start, end);
        }
    }
}