using UnityEngine;

public enum BotState { Idle, GoingToHouse, PausingAtHouse, GoingToCharacter, PausingAtCharacter }

public class DeliveryBot : MonoBehaviour
{
    public BotState state = BotState.Idle;
    public HouseManager houseManager;
    public GridManager gridManager;

    private AgentController agent;
    private Order currentOrder;
    private float pauseTimer;

    void Awake()
    {
        agent = GetComponent<AgentController>();
    }

    public void AssignOrder(Order order)
    {
        currentOrder = order;
        order.bot = this;
        state = BotState.GoingToHouse;

        // Go to a free cell next to the house or stop moving
        Node target = houseManager.GetFreeNodeNextToHouse(order.house, transform.position, agent);
        if (target != null)
            agent.SetDestination(target.worldPosition);
        else
            agent.StopMoving();
    }

    public void CancelOrder()
    {
        currentOrder = null;
        state = BotState.Idle;
        agent.StopMoving();
    }

    void Update()
    {
        if (currentOrder == null)
            return;

        switch (state)
        {
            case BotState.GoingToHouse:
                // When the bot reaches the the house, it pauses
                if (agent.ReachedDestination)
                {
                    pauseTimer = Random.Range(0.3f, 0.5f);
                    state = BotState.PausingAtHouse;
                }
                break;

            case BotState.PausingAtHouse:
                // When the bot is done pausing at house, it goes to the character
                pauseTimer -= Time.deltaTime;
                if (pauseTimer <= 0)
                {
                    GoToCharacter();
                    state = BotState.GoingToCharacter;
                }
                break;

            case BotState.GoingToCharacter:
                // When the bot reaches the character, it pauses
                if (agent.ReachedDestination)
                {
                    pauseTimer = Random.Range(0.3f, 0.5f);
                    state = BotState.PausingAtCharacter;
                }
                break;

            // When the bot is done pausing at the character, it resets and the chracter receives the order
            case BotState.PausingAtCharacter:
                pauseTimer -= Time.deltaTime;
                if (pauseTimer <= 0)
                {
                    Order order = currentOrder;
                    currentOrder = null;
                    state = BotState.Idle;
                    order.character.ReceiveOrder(order);
                }
                break;
        }
    }

    private void GoToCharacter()
    {
        Node characterNode = currentOrder.character.GetComponent<AgentController>().occupiedNode;
        Node targetNode = null;
        float closestDistance = float.MaxValue;

        // Go to the free cell next to the character that is closest to the bot
        foreach (Node neighbour in gridManager.GetNodeNeighbours(characterNode))
        {   
            if (neighbour.occupant != null && neighbour.occupant != agent)
                continue;

            float distance = Vector3.Distance(neighbour.worldPosition, transform.position);
            if (distance < closestDistance)
            {
                closestDistance = distance;
                targetNode = neighbour;
            }
        }

        // If no target node is found, stop moving
        if (targetNode != null)
            agent.SetDestination(targetNode.worldPosition);
        else
            agent.StopMoving(); 
    }
}