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
    private bool hasReachedDestination;

    #endregion

    #region Properties

    public bool IsMoving => isMoving;
    public bool HasReachedDestination => hasReachedDestination;
    public bool HasValidPath => currentPath.Count > 0;

    #endregion
    
    #region Unity Methods

    private void Update()
    {
        if(!isMoving)
            return;
        
        MoveAlongPath();
    }

    #endregion
    
    #region Public Methods

    // Respawn agents if game has ended
    public void Respawn(Vector3 spawnPosition)
    {
        StopNavigation();
        transform.position = spawnPosition;
    }

    // Calculate path to prize and begin moving
    public bool BeginNavigation()
    {
        StopNavigation();

        if(pathGrid == null || prizeLocation == null)
        {
            Debug.LogError($"{name} is missing pathfinding references.");
            return false;
        }

        GridNode startNode = pathGrid.WorldToNode(transform.position);
        GridNode goalNode = pathGrid.WorldToNode(prizeLocation.position);

        if(startNode == null || goalNode == null)
        {
            Debug.LogWarning($"{name} could not find a valid starting or destination node.");
            return false;
        }

        if(!startNode.IsWalkable || !goalNode.IsWalkable)
        {
            Debug.LogWarning($"{name} is an on inaccessible tile, or the prize is inaccessible.");
            return false;
        }

        currentPath = pathGrid.RunSearch(startNode, goalNode, useTerrainCosts);

        if(currentPath.Count == 0)
        {
            Debug.LogWarning($"{name} could not find a valid path.");
            return false;
        }

        // Start agent at centre of tile so that movement and path positions line up better with the grid
        movementOffset = new Vector3(0f, transform.position.y - startNode.WorldPosition.y, 0f);

        DisplayPath();

        // Check if agent is already on prize
        if(currentPath.Count == 1)
        {
            hasReachedDestination = true;
            return true;
        }

        currentPathIndex = 1;
        isMoving = true;

        return true;
    }

    public void StopNavigation()
    {
        isMoving = false;
        hasReachedDestination = false;
        currentPathIndex = 0;
        currentPath.Clear();

        if(pathLine != null)
            pathLine.enabled = false;
    }

    // Called by FSM when agent reaches prize
    public void ReportGoalReached(GridGenerator gridGenerator, string agentName)
    {
        if(gridGenerator != null)
            gridGenerator.AgentReachedPrize(agentName);
    }

    #endregion
    
    #region Private Methods

    private void MoveAlongPath()
    {
        if(currentPathIndex >= currentPath.Count)
        {
            isMoving = false;
            hasReachedDestination = true;
            return;
        }

        Vector3 targetPosition = currentPath[currentPathIndex].WorldPosition + movementOffset;

        transform.position = Vector3.MoveTowards(transform.position, targetPosition, moveSpeed * Time.deltaTime);

        if(Vector3.Distance(transform.position, targetPosition) < 0.01f)
            currentPathIndex++;
        
        if(currentPathIndex >= currentPath.Count)
        {
            isMoving = false;
            hasReachedDestination = true;
        }
    }

    private void DisplayPath()
    {
        if(pathLine == null)
            return;
        
        pathLine.positionCount = currentPath.Count;

        for(int i = 0; i < currentPath.Count; i++)
            pathLine.SetPosition(i, currentPath[i].WorldPosition + movementOffset);
        
        pathLine.enabled = true;
    }

    #endregion
}
