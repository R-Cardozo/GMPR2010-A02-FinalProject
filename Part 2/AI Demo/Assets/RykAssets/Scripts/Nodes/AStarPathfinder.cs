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
    }

    #endregion
}
