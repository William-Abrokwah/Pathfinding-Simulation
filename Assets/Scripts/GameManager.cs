using UnityEngine;

public class GameManager : MonoBehaviour
{
    [Header("References")]
    public GridManager gridManager;
    public ClimateManager climateManager;
    public HouseManager houseManager;
    public AgentManager agentManager;
    
    public void Awake()
    {
        gridManager.CreateGrid();
    }

    void Start()
    {
        houseManager.SpawnHouses();
        agentManager.SpawnAgent();
        climateManager.SpawnInitialRegions();
    }
}