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
    [SerializeField] float gizmoHeight = 0.3f;
    [SerializeField] private List<GridNode> nodes = new List<GridNode>();

    [Header("Pathfinding Settings")]
    [SerializeField] private LayerMask obstacleMask;
    [SerializeField] private AStarPathfinder pathfinder;

    #endregion

    #region Private Variables

    private List<GridNode> currentPath = new List<GridNode>();

    #endregion

    #region Public Properties

    public List<GridNode> CurrentPath
    {
        get
        {
            return CurrentPath;
        }
    }

    public int GridWidth
    {
        get
        {
            return gridWidth;
        }
    }

    public int GridHeight
    {
        get
        {
            return gridHeight;
        }
    }

    public float NodeSize
    {
        get
        {
            return nodeSize;
        }
    }

    public GridNode StartNode
    {
        get
        {
            return null;
        }
    }

    public GridNode GoalNode
    {
        get
        {
            return null;
        }
    }

    #endregion

    #region Unity Methods

    private void Awake()
    {
        RefreshWalkability();
    }

    #endregion

    #region Public Methods



    #endregion
}
