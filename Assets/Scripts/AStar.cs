using UnityEngine;
using System.Collections.Generic;

public static class AStar
{
    public static List<Node> FindPath(GridManager gridManager, Vector3 startPos, Vector3 targetPos, AgentController agent)
    {   
        Stats.pathRequests++;

        // Get the grid nodes for starting position and destination.
        Node startNode = gridManager.GetNodeFromWorldPosition(startPos);
        Node targetNode = gridManager.GetNodeFromWorldPosition(targetPos);

        // Return null if either position is outside the grid
        if (startNode == null || targetNode == null)
            return null;

        // Return null if either the starting node and destination is not walkable.
        if (!startNode.isWalkable || !targetNode.isWalkable)
            return null;

        // Check if starting inside a Fire region
        bool startingInsideFire;
        if (startNode.climateType == ClimateType.Fire){
            startingInsideFire = true;
        }
        else {
            startingInsideFire = false;
        }

        // Reset pathfinding information from any previous A* search.
        ResetAllNodeInfo(gridManager);

        // Create the list of nodes waiting to be explored.
        List<Node> fringe = new List<Node>();
        
        // Initialize the starting node's costs and add it to the fringe.
        startNode.gCost = 0;
        startNode.hCost = CalculateHeuristic(startNode, targetNode);
        fringe.Add(startNode);

        // Get whether the agent is a vehicle or not
        // To plug into GetCostMultiplier(isVehicle)
        bool isVehicle = agent.isVehicle;

        // Continue searching while there are nodes left to explore
        while (fringe.Count > 0)
        {
            // Find the node with the lowest F cost.
            // If two nodes have the same F cost, prioritize the one with the lower H cost.
            Node currentNode = fringe[0];
            for (int i = 1; i < fringe.Count; i++) {
                if (fringe[i].FCost() < currentNode.FCost() ||
                    fringe[i].FCost() == currentNode.FCost() && fringe[i].hCost < currentNode.hCost)
                {
                    currentNode = fringe[i];
                }
            }

            // Remove the selected node from the fringe.
            fringe.Remove(currentNode);

            // Check if the destination has been reached.
            if (currentNode == targetNode)
            {
                // Reconstruct and return the path from start to destination.
                return RetracePath(startNode, targetNode);
            }

            // Examine all walkable neighbouring nodes
            foreach (Node neighbour in gridManager.GetNodeNeighbours(currentNode))
            {
                // Skip fire nodes unless the agent started inside a fire region.
                if ((neighbour.climateType == ClimateType.Fire) && !startingInsideFire)
                    continue;

                // Skip nodes that cannot be traversed.
                if(!neighbour.isWalkable)
                    continue;

                // Skip nodes that another nearby agent is standing on
                if (neighbour.occupant != null && neighbour.occupant != agent)
                {   
                    // distance = the max # of grid squares vertically or horizontally
                    int distance = Mathf.Max(Mathf.Abs(neighbour.x - startNode.x), Mathf.Abs(neighbour.z - startNode.z));
                    if (distance <= 3)
                        continue;
                }
                
                // Calculate the tentative G cost of reaching this neighbour.
                float tempGCostToNeighbour = 
                    currentNode.gCost + 
                    CalculateDistance(currentNode, neighbour) * neighbour.GetCostMultiplier(isVehicle);

                //  if this route is cheaper than Only update the neighbour its previous route.
                if (tempGCostToNeighbour < neighbour.gCost)
                {
                    // Update the neighbour's actual cost from the starting node.
                    neighbour.gCost = tempGCostToNeighbour;

                    // Update the estimated cost from the neighbour to the destination.
                    neighbour.hCost = CalculateHeuristic(neighbour, targetNode);

                    // Record the current node as the neighbour's predecessor.
                    // To allows us to reconstruct the final path later.
                    neighbour.parent = currentNode;

                    // Add the neighbour to the fringe if it hasn't already been added.
                    if (!fringe.Contains(neighbour))
                    {
                        fringe.Add(neighbour);
                    }
                }
            }
        }

        // Return null if no valid path to the destination could be found.
        Stats.pathFailures++;
        return null;
    }

    // Reconstructs the path by following parent references 
    // from the target node back to the starting node.
    private static List<Node> RetracePath(Node startNode, Node targetNode)
    {
        List<Node> path = new List<Node>();
        
        // If the start and target are the same node, 
        // the path only contains that node.
        if(startNode == targetNode)
        {
           path.Add(startNode);
           return path;
        }

        // Start at the target and follow each node's parent until reaching the start.
        Node currentNode = targetNode;

        while (currentNode != startNode)
        {
            path.Add(currentNode);
            currentNode = currentNode.parent;
        }

        // Add startNode at the end of the path
        path.Add(startNode);

        // Reverse the path to get the start-to-target order
        path.Reverse();

        return path;
    }

    // Resets the pathfinding information stored in every grid node.
    // To make sure previous searches do not affect the next A* search.
    private static void ResetAllNodeInfo(GridManager gridManager)
    {
        for (int x = 0; x < gridManager.gridWidth; x++)
        {
            for (int z = 0; z < gridManager.gridHeight; z++)
            {
                Node node = gridManager.GetNode(x, z);

                // Set the G cost to the largest possible value so that
                // any valid path found will be considered cheaper.
                node.gCost = float.MaxValue;

                // Reset the heuristic cost and remove the previous parent reference.
                node.hCost = 0;
                node.parent = null;
            }
        }
    }

    // Calculate the movement distance between two nodes.
    private static float CalculateDistance(Node nodeA, Node nodeB)
    {
        return Vector3.Distance(
            nodeA.worldPosition, nodeB.worldPosition
        );
    }

    // Estimates the remaining cost from a node to the target node.
    private static float CalculateHeuristic(Node nodeA, Node nodeB)
    {
        // Plants have the lowest possible traversal cost. 
        // So using this multiplier will help keep the heuristic 
        // from overestimating the remaining path
        float minCostMultiplier = 0.67f;

        return Vector3.Distance(
            nodeA.worldPosition, nodeB.worldPosition
        ) * minCostMultiplier;
    }
}