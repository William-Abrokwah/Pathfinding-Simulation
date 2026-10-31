using UnityEngine;

public class Node
{
    public int x;
    public int z;

    public Vector3 worldPosition;

    public Node(Vector3 worldPosition, int x, int z)
    {
        this.worldPosition = worldPosition;

        this.x = x;
        this.z = z;
    }
}