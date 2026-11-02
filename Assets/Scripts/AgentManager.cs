using UnityEngine;
using System.Collections.Generic;

public class AgentManager : MonoBehaviour
{
    [Header("References")]
    public GameObject agentPrefab;
    public GridManager gridManager;

    public List<AgentController> agents = new List<AgentController>();

    void Awake()
    {
        SpawnAgent();
    }

    public void SpawnAgent()
    {
        // Spawn at the bottom-leftmost grid cell.
        Vector3 spawnPosition = new Vector3(
            gridManager.minX + gridManager.cellSize / 2f,
            1f,
            gridManager.minZ + gridManager.cellSize / 2f
        );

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
        agents.Add(agent);
    }
}