using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class PathfindingTester : MonoBehaviour
{
    [Header("References")]
    public AgentManager agentManager;
    public GridManager gridManager;

    public List<AgentController> agents;

    private List<Node> path;

    void Start()
    {   
        agents = agentManager.agents;
        
        foreach (AgentController agent in agents)
        {
            agent.MoveToClosestPlantRegion();
        }
    }

    void Update()
    {
        foreach (AgentController agent in agents)
        {
            agent.MoveToClosestPlantRegion();
        }
    }
    
    void OnDrawGizmos()
    {
        if (gridManager == null || gridManager.grid == null)
            return;

        // Draw obstacle cells
        Gizmos.color = Color.red;

        for (int x = 0; x < gridManager.gridWidth; x++)
        {
            for (int z = 0; z < gridManager.gridHeight; z++)
            {
                Node node = gridManager.GetNode(x, z);

                if (node != null && !node.isWalkable)
                {
                    Gizmos.DrawCube(
                        node.worldPosition,
                        new Vector3(
                            gridManager.cellSize * 0.9f,
                            0.1f,
                            gridManager.cellSize * 0.9f
                        )
                    );
                }
            }
        }

        // Draw climate region cells
        Gizmos.color = new Color(1f, 0.4f, 0.7f, 1f);

        for (int x = 0; x < gridManager.gridWidth; x++)
        {
            for (int z = 0; z < gridManager.gridHeight; z++)
            {
                Node node = gridManager.GetNode(x, z);

                if (node != null && node.isInClimateRegion)
                {
                    Gizmos.DrawCube(
                        node.worldPosition,
                        new Vector3(
                            gridManager.cellSize * 0.9f,
                            0.1f,
                            gridManager.cellSize * 0.9f
                        )
                    );
                }
            }
        }

        foreach (AgentController agent in agents)
        {
            // Draw agent's current path
            if (agent == null) return;
            List<Node> path = agent.currentPath;

            if (path == null) return;

            Gizmos.color = Color.yellow;

            for (int i = 0; i < path.Count; i++)
            {
                Vector3 position = path[i].worldPosition + Vector3.up * 0.1f;

                Gizmos.DrawSphere(position, 0.15f);

                if (i > 0)
                {
                    Vector3 previousPosition =
                        path[i - 1].worldPosition + Vector3.up * 0.1f;

                    Gizmos.DrawLine(previousPosition, position);
                }
            }
        }
        
    }
}