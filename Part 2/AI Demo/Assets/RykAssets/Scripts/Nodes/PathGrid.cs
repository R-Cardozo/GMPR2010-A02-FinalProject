using System.Collections.Generic;
using UnityEngine;

public class PathGrid : MonoBehaviour
{
    #region Inspector Variables

    [Header("Grid Settings")]
    [SerializeField] private int gridWidth = 8;
    [SerializeField] private int gridHeight = 8;
    [SerializeField] private Transform gridOrigin;

    [Header("Node Settings")]
    [SerializeField] float nodeSize = 1f;
    [SerializeField] private List<GridNode> nodes = new List<GridNode>();

    [Header("Pathfinding Settings")]
    [SerializeField] private LayerMask obstacleMask;
    [SerializeField] private AStarPathfinder pathfinder;

    #endregion

    #region Private Variables

    private List<GridNode> currentPath = new List<GridNode>();

    #endregion
}
