using UnityEngine;

public enum ClimateType {
    Flood, Desert, Plants, Fire
}

public class ClimateRegion : MonoBehaviour
{
    [Header("Region")]
    public ClimateType regionType;

    [Range(3, 6)]
    public int numberOfSides;

    public float radius = 1f;

    private LineRenderer lineRenderer;
    private Vector3[] vertices;

    public void Initialize(ClimateType type, int sides, float size, Color color) 
    {
        regionType = type;
        numberOfSides = sides;
        radius = size;

        vertices = new Vector3[numberOfSides];

        // Get a random starting angle between 0 and a full circle
        float randomAngleOffset = Random.Range(0f, Mathf.PI + 2f);

        // Determining the positions of each vertex
        for (int i = 0; i < numberOfSides; i++)
        {
            float angle = i * Mathf.PI * 2F / numberOfSides;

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

    /*
    public void ApplyClimateEffects()
    {
        float costMultiplier = 1.0f;
        bool isImpassable = false;

        switch(regionType)
        {
            case ClimateType.Fire:
                costMultiplier = float.maxValue;
                isImpassable = true;
            case ClimateType.Flood:
                costMultiplier = 4.0f;
            case ClimateType.Desert:
                costMultiplier = 2.0f;
            case ClimateType.Plants:
                costMultiplier = 2.0f;
        }
    }*/

    // Contains point function
}