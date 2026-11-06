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
    public int n = 10;

    public void Awake()
    {
        gridManager.CreateGrid();
    }

    void Start()
    {
        houseManager.SpawnHouses(n);
        climateManager.SpawnInitialRegions(numberOfRegions);
        agentManager.SpawnCharacters(n);
        agentManager.SpawnBots(n);
    }
}