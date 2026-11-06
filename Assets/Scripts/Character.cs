using UnityEngine;

public class Character : MonoBehaviour
{
    public AgentManager agentManager;
    public HouseManager houseManager;

    private Order currentOrder;
    private float waitTimer;   // Time left before ordering something
    private float orderTimer;  // Time left before the order is cancelled

    void Start()
    {
        waitTimer = Random.Range(1f, 3f);
    }

    void Update()
    {
        // If no order yet, wait then order something
        if (currentOrder == null)
        {
            waitTimer -= Time.deltaTime;
            if (waitTimer <= 0)
                PlaceOrder();
            return;
        }

        // Cancel the order if it takes longer than 10s
        orderTimer -= Time.deltaTime;
        if (orderTimer <= 0)
        {
            agentManager.CancelDelivery(currentOrder);
            currentOrder = null;
            Stats.ordersCancelled++;
            waitTimer = Random.Range(1f, 3f);
        }
    }

    private void PlaceOrder()
    {
        House house = houseManager.GetRandomHouse();
        if (house == null)
            return;

        currentOrder = new Order(this, house, Time.time);
        orderTimer = 10f;
        agentManager.RequestDelivery(currentOrder);
        Stats.ordersPlaced++;
    }

    // Called by the bot when it drops off the order
    public void ReceiveOrder(Order order)
    {
        if (order != currentOrder)
            return;
            
        currentOrder = null;
        Stats.ordersDelivered++;
        waitTimer = Random.Range(1f, 3f);
    }
}