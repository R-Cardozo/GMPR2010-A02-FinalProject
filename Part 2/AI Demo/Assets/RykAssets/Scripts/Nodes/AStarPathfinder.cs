using System.Collections.Generic;
using UnityEngine;

public class AStarPathfinder : MonoBehaviour
{
    #region Public Methods

    // Find path between two walkable nodes using A*
    public List<GridNode> FindPath(PathGrid pathGrid, GridNode startNode, GridNode goalNode, bool useTerrainCosts = false)
    {
        List<GridNode> openNodes = new List<GridNode>();

        if(pathGrid == null || startNode == null || goalNode == null || !startNode.IsWalkable || !goalNode.IsWalkable)
            return new List<GridNode>();
        
        pathGrid.ResetSearch();

        startNode.GCost = 0;
        startNode.HCost = CalculateDistance(startNode, goalNode);
        startNode.CalculateFCost();
        startNode.IsOpen = true;
        openNodes.Add(startNode);

        while(openNodes.Count > 0)
        {
            GridNode currentNode = GetLowestCostNode(openNodes);

            if(currentNode == goalNode)
                return ReconstructPath(goalNode);
            
            openNodes.Remove(currentNode);
            currentNode.IsOpen = false;
            currentNode.IsClosed = true;

            foreach(GridNode neighbourNode in pathGrid.GetNeighbours(currentNode))
            {
                if(neighbourNode.IsClosed)
                    continue;
                
                int movementCost = 1;

                if(useTerrainCosts)
                    movementCost = neighbourNode.MovementCost;
                
                int candidateGCost = currentNode.GCost + movementCost;

                if(candidateGCost < neighbourNode.GCost)
                {
                    neighbourNode.Parent = currentNode;
                    neighbourNode.GCost = candidateGCost;
                    neighbourNode.HCost = CalculateDistance(neighbourNode, goalNode);
                    neighbourNode.CalculateFCost();
                }

                if (!neighbourNode.IsOpen)
                {
                    neighbourNode.IsOpen = true;
                    openNodes.Add(neighbourNode);
                }
            }
        }

        return new List<GridNode>();
    }

    #endregion

    #region Private Methods

    // Selects the Open node with the lowest F and H cost
    private GridNode GetLowestCostNode(List<GridNode> openNodes)
    {
        GridNode bestNode = openNodes[0];

        foreach(GridNode candidateNode in openNodes)
        {
            if(candidateNode.FCost < bestNode.FCost || candidateNode.FCost == bestNode.FCost && candidateNode.HCost < bestNode.HCost)
                bestNode = candidateNode;
        }

        return bestNode;
    }

    // Calculates Manhattan grid distance between two nodes
    private int CalculateDistance(GridNode firstNode, GridNode secondNode)
    {
        int horizontalDistance = Mathf.Abs(firstNode.Coordinate.x - secondNode.Coordinate.x);
        int verticalDistance = Mathf.Abs(firstNode.Coordinate.y - secondNode.Coordinate.y);

        return horizontalDistance + verticalDistance;
    }

    // Reconstructs start-to-goal path through Parent links
    private List<GridNode> ReconstructPath(GridNode gridNode)
    {
        List<GridNode> path = new List<GridNode>();
        GridNode currentNode = goalNode;

        while(currentNode != null)
        {
            path.Add(currentNode);
            currentNode = currentNode.Parent;
        }

        path.Reverse();
        return path;
    }

    #endregion
}
