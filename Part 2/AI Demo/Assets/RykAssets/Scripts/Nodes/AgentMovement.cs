using System.Collections.Generic;
using UnityEngine;

public class AgentMovement : MonoBehaviour
{
    #region Inspector Variables

    [Header("Pathfinding Settings")]
    [SerializeField] private PathGrid pathGrid;
    [SerializeField] private Transform prizeLocation;
    [SerializeField] private bool useTerrainCosts;

    [Header("Movement Settings")]
    [SerializeField] private float moveSpeed = 1.5f;

    // Visualize path while in demo
    [Header("Path Visualization")]
    [SerializeField] private LineRenderer pathLine;

    #endregion
    
    #region Private Variables

    private List<GridNode> currentPath = new List<GridNode>();
    private int currentPathIndex;
    private Vector3 movementOffset;
    private bool isMoving;

    #endregion
    
    #region Unity Methods

    private void Update()
    {
        if(!isMoving)
            return;
        
        MoveAlongPath();
    }

    #endregion
}
