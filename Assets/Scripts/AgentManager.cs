using UnityEngine;
using System.Collections.Generic;

public class AgentManager : MonoBehaviour
{
    [Header("References")]
    public GameObject agentPrefab;
    public GridManager gridManager;
    public ClimateManager climateManager;

    public List<AgentController> agents = new List<AgentController>();

    // TODO: Need to consider if cell is blocked by house or taken by another agent
    public void SpawnAgents(int n)
    {   
        for (int i = 0; i < n; i++)
        {
            // Choose a random grid cell.
            int randomX = Random.Range(0, gridManager.gridWidth);
            int randomZ = Random.Range(0, gridManager.gridHeight);

            // Get the cell's world position.
            Node spawnNode = gridManager.GetNode(randomX, randomZ);
            
            Vector3 spawnPosition = spawnNode.worldPosition;
            spawnPosition.y = 1f;

            GameObject agentObject = Instantiate(
                agentPrefab,
                spawnPosition,
                Quaternion.identity
            );

            AgentController agent = agentObject.GetComponent<AgentController>();

            if (agent == null)
            {
                Debug.LogError("Agent prefab is missing AgentController!");
                Destroy(agentObject);
                return;
            }

            agent.setGridManager(gridManager);
            agent.setClimateManager(climateManager);
            agents.Add(agent);
        }
    }
}