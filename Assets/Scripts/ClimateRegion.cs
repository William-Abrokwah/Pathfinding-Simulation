using UnityEngine;
using System.Collections.Generic;

public enum ClimateType {
    Flood, Desert, Plants, Fire, None
}

public class ClimateRegion : MonoBehaviour
{
    [Header("Region")]
    public ClimateType climateType;

    [Range(3, 6)]
    public int numberOfSides;

    public float radius = 1f;

    private LineRenderer lineRenderer;
    private Vector3[] vertices;

    private List<Node> regionNodes = new List<Node>();

    //
    // Region's Node List Functions
    //

    public void AddNodeToRegion(Node node)
    {
        regionNodes.Add(node);
    }

    public List<Node> GetRegionNodes()
    {
        return regionNodes;
    }

    public void ClearRegionNodes()
    {
        // Update node properties
        foreach (Node node in regionNodes)
        {
            node.costMultiplier = 1f;
            node.climateType = ClimateType.None;
        }

        regionNodes.Clear();
    }

    // 
    // Initialize the region and draw the polygon
    //

    public void Initialize(ClimateType type, int sides, float size, Color color) 
    {
        climateType = type;
        numberOfSides = sides;
        radius = size;

        vertices = new Vector3[numberOfSides];

        // Get a random starting angle between 0 and a full circle
        float randomAngleOffset = Random.Range(0f, 2f * Mathf.PI);

        // Determining the positions of each vertex
        for (int i = 0; i < numberOfSides; i++)
        {
            float angle = randomAngleOffset + i * Mathf.PI * 2F / numberOfSides;

            float x = Mathf.Cos(angle) * radius;
            float z = Mathf.Sin(angle) * radius;

            vertices[i] = transform.TransformPoint(new Vector3(x, 0f, z));
        }

        DrawPolygon(color);
    }

    void DrawPolygon(Color color)
    {
        lineRenderer = gameObject.AddComponent<LineRenderer>();

        lineRenderer.positionCount = numberOfSides;
        lineRenderer.loop = true;
        lineRenderer.useWorldSpace = true;
        lineRenderer.startWidth = 0.1f;
        lineRenderer.endWidth = 0.1f;

        lineRenderer.material = new Material(Shader.Find("Sprites/Default"));
        lineRenderer.startColor = color;
        lineRenderer.endColor = color;

        lineRenderer.SetPositions(vertices);
    }

    // 
    // Check if region contains a point
    //

    public bool ContainsPoint(Vector3 point)
    {
        // Tracks if we have detected any positive or negative signed areas
        bool hasPositive = false;
        bool hasNegative = false;

        for (int i = 0, j = vertices.Length - 1; i < vertices.Length; j = i++) {
            Vector3 a = vertices[i];
            Vector3 b = vertices[j];

            float signedArea = (b.x - a.x) * (point.z - a.z) - (b.z - a.z) * (point.x - a.x);

            if (signedArea > 0) hasPositive = true;
            if (signedArea < 0) hasNegative = true;

            // If both are true the point is outside
            if (hasPositive && hasNegative)
            {
                return false;
            }
        }

        // Point is inside
        return true;
    }

    // Region's capacity is half the # of walkable nodes
    public bool HasCapacity()
    {
        int walkableNodes = 0;
        int occupiedNodes = 0;

        foreach (Node node in regionNodes)
        {   
            // skip if node is not walkable
            if (!node.isWalkable)
                continue;

            walkableNodes++;

            if (node.occupant != null)
                occupiedNodes++;
        }

        return occupiedNodes < Mathf.Max(1, walkableNodes / 2);
    }
}