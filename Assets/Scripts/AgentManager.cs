using UnityEngine;
using System.Collections.Generic;

public class AgentManager : MonoBehaviour
{
    [Header("Prefabs")]
    public GameObject agentPrefab;
    public GameObject botPrefab;

    [Header("Managers")]
    public GridManager gridManager;
    public ClimateManager climateManager;
    public HouseManager houseManager;
    
    public List<AgentController> agents = new List<AgentController>();
    private List<DeliveryBot> bots = new List<DeliveryBot>();
    private List<Order> pendingOrders = new List<Order>();

    // Keeps track of grid nodes that have already been used as spawn positions.
    HashSet<Node> occupiedSpawnNodes = new HashSet<Node>();

    // Time until the next stats log
    private float statsTimer = 5f; 

    void Update()
    {
        // Every 30 seconds log the stats
        statsTimer -= Time.deltaTime;
        if (statsTimer <= 0)
        {
            statsTimer = 5f;
            Stats.Log(bots.Count);
        }

         // Give the oldest order to the closest idle bot
        while (pendingOrders.Count > 0)
        {
            Order order = pendingOrders[0];
            DeliveryBot closestBot = null;
            float closestDistance = float.MaxValue;

            foreach (DeliveryBot bot in bots)
            {
                // Skip bots not in idle
                if (bot.state != BotState.Idle)
                    continue;

                float distance = Vector3.Distance(bot.transform.position, order.house.transform.position);
                if (distance < closestDistance)
                {
                    closestDistance = distance;
                    closestBot = bot;
                }
            }

            // No idle bots, do nothing
            if (closestBot == null)
                return;

            // Remove order from list and assign to closest bot
            pendingOrders.RemoveAt(0);
            closestBot.AssignOrder(order);
        }
    }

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

        // If agent is a character assign its managers
        Character character = agentObject.GetComponent<Character>();
        if (character != null)
        {
            character.agentManager = this;
            character.houseManager = houseManager;
        }

        // If agent is a bot assign its managers and add to bots list
        DeliveryBot bot = agentObject.GetComponent<DeliveryBot>();
        if (bot != null)
        {
            bot.houseManager = houseManager;
            bot.gridManager = gridManager;
            bots.Add(bot);
        }

        // Mark this spawn node as occupied so another agent cannot use it.
        occupiedSpawnNodes.Add(spawnNode);
    }

    public void RequestDelivery(Order order)
    {
        pendingOrders.Add(order);
    }

    public void CancelDelivery(Order order)
    {
        pendingOrders.Remove(order);

        // Notify bot that delivery was cancelled
        if (order.bot != null)
            order.bot.CancelOrder();
    }
}