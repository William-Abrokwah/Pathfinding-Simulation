using UnityEngine;
using System.Collections.Generic;

public static class AStar
{
    public static List<Node> FindPath(GridManager gridManager, Vector3 startPos, Vector3 targetPos)
    {
        Node startNode = gridManager.GetNodeFromWorldPosition(startPos);
        Node targetNode = gridManager.GetNodeFromWorldPosition(targetPos);

        if (startNode == null || targetNode == null)
            return null;

        if (!startNode.isWalkable || !targetNode.isWalkable)
            return null;

        bool startingInsideFire = startNode.isOnFire;
        ResetAllNodeInfo(gridManager);

        List<Node> fringe = new List<Node>();
        
        startNode.gCost = 0;
        startNode.hCost = CalculateDistance(startNode, targetNode);
        fringe.Add(startNode);

        while (fringe.Count > 0)
        {
            // Find the node in fringe with minimum F cost (or less H cost if both F cost are the same)
            Node currentNode = fringe[0];
            for (int i = 1; i < fringe.Count; i++) {
                if (fringe[i].FCost() < currentNode.FCost() ||
                    fringe[i].FCost() == currentNode.FCost() && fringe[i].hCost < currentNode.hCost)
                {
                    currentNode = fringe[i];
                }
            }
            fringe.Remove(currentNode);

            // Destination reached
            if (currentNode == targetNode)
            {
                return RetracePath(startNode, targetNode);
            }

            foreach (Node neighbour in gridManager.GetNodeNeighbours(currentNode))
            {
                // Don't enter Fire unless the agent started inside Fire
                if (neighbour.isOnFire && !startingInsideFire)
                    continue;

                if(!neighbour.isWalkable)
                    continue;
                
                float tempGCostToNeighbour = currentNode.gCost + CalculateDistance(currentNode, neighbour) * neighbour.costMultiplier;

                if (tempGCostToNeighbour < neighbour.gCost)
                {
                    neighbour.gCost = tempGCostToNeighbour;
                    neighbour.hCost = CalculateDistance(neighbour, targetNode);

                    neighbour.parent = currentNode;

                    if (!fringe.Contains(neighbour))
                    {
                        fringe.Add(neighbour);
                    }
                }
            }
        }
        // No path found
        return null;
    }

    private static List<Node> RetracePath(Node startNode, Node targetNode)
    {
        List<Node> path = new List<Node>();
        
        if(startNode == targetNode)
        {
           path.Add(startNode);
           return path;
        }

        Node currentNode = targetNode;

        while (currentNode != startNode)
        {
            path.Add(currentNode);
            currentNode = currentNode.parent;
        }
        path.Reverse();
        return path;
    }

    private static void ResetAllNodeInfo(GridManager gridManager)
    {
        for (int x = 0; x < gridManager.gridWidth; x++)
        {
            for (int z = 0; z < gridManager.gridHeight; z++)
            {
                Node node = gridManager.GetNode(x, z);

                node.gCost = float.MaxValue;
                node.hCost = 0;
                node.parent = null;
            }
        }
    }

    private static float CalculateDistance(Node nodeA, Node nodeB)
    {
        return Vector3.Distance(
            nodeA.worldPosition, nodeB.worldPosition
        );
    }
}