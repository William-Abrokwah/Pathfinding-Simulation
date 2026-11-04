using UnityEngine;

public class GameManager : MonoBehaviour
{
    [Header("References")]
    public GridManager gridManager;
    public ClimateManager climateManager;
    public HouseManager houseManager;
    public AgentManager agentManager;
    
    [Header("Settings")]
    public int numberOfRegions = 10;
    public int numberOfHouses = 10;
    public int numberOfAgents = 5;

    public void Awake()
    {
        gridManager.CreateGrid();
    }

    void Start()
    {
        houseManager.SpawnHouses(numberOfHouses);
        climateManager.SpawnInitialRegions(numberOfRegions);
        agentManager.SpawnAgents(numberOfAgents);
    }
}