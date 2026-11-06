using UnityEngine;
using System.Collections.Generic;

public class AgentManager : MonoBehaviour
{
    [Header("References")]
    public GameObject agentPrefab;
    public GameObject botPrefab;
    public GridManager gridManager;
    public ClimateManager climateManager;

    public List<AgentController> agents = new List<AgentController>();

    // Keeps track of grid nodes that have already been used as spawn positions.
    HashSet<Node> occupiedSpawnNodes = new HashSet<Node>();

    public void SpawnCharacters(int n)
    {   
        for (int i = 0; i < n; i++)
        {   
            SpawnAgent(agentPrefab, false);
        }
    }

    public void SpawnBots(int n)
    {
        for (int i = 0; i < n; i++)
        {  
            SpawnAgent(botPrefab, true);
        }
    }

    public void SpawnAgent(GameObject prefab, bool isVehicle)
    {
        Node spawnNode = null;

        int maxAttempts = 1000;

        // Try to find an available spawn position for the current agent.
        for (int attempt = 0; attempt < maxAttempts; attempt++)
        {
            // Choose a random grid cell.
            int randomX = Random.Range(0, gridManager.gridWidth);
            int randomZ = Random.Range(0, gridManager.gridHeight);

            // Get the node at the randomly selected grid coordinates.
            Node nodeCandidate = gridManager.GetNode(randomX, randomZ);

            // Skip the candidate if it does not exist or cannot be walked on.
            if (nodeCandidate == null || !nodeCandidate.isWalkable)
                continue;

            // Skip the candidate if another agent is alreadly spawning on this cell.
            if (occupiedSpawnNodes.Contains(nodeCandidate))
                continue;
            
            spawnNode = nodeCandidate;
            break;
        }

        // If no valid position was found, skip this agent.
        if (spawnNode == null)
        {
            Debug.LogWarning(
                "Could not find a valid spawn position for the agent"
            );
            return;
        }

        // Get the node's world position and raise the agent slightly above the grid.
        Vector3 spawnPosition = spawnNode.worldPosition;
        spawnPosition.y = prefab.transform.localScale.y;

        // Create the agent at the selected spawn position.
        GameObject agentObject = Instantiate(
            prefab,
            spawnPosition,
            Quaternion.identity
        );

        // Make sure the prefab has an AgentController component.
        AgentController agent = agentObject.GetComponent<AgentController>();

        if (agent == null)
        {
            Debug.LogError(
                "Agent prefab is missing AgentController!"
            );

            Destroy(agentObject);
            return;
        }

        // Assigning whther the agent is a vehicle or not
        agent.isVehicle = isVehicle;

        // Give the agent references to the grid and climate managers.
        agent.SetGridManager(gridManager);
        agent.SetClimateManager(climateManager);

        // Keep track of agent
        agents.Add(agent);

        // Mark this spawn node as occupied so another agent cannot use it.
        occupiedSpawnNodes.Add(spawnNode);
    }
}