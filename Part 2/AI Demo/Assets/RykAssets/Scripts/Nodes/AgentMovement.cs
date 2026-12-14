using System.Collections.Generic;
using UnityEngine;

public class AgentMovement : MonoBehaviour
{
    #region Inspector Variables

    [Header("Pathfinding Settings")]
    [SerializeField] private PathGrid pathGrid;
    [SerializeField] private Transform prizeLocation;
    [SerializeField] private bool useTerrainCosts;

    [Header("Game Settings")]
    [SerializeField] private GridGenerator gridGenerator;
    [SerializeField] private string agentName;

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
    
    #region Public Methods

    // Respawn agents if there is a winner
    public void Respawn(Vector3 spawnPosition)
    {
        StopNavigation();
        transform.position = spawnPosition;

        currentPathIndex = 0;
    }

    public void BeginNavigation()
    {
        if(pathGrid == null || prizeLocation == null)
        {
            Debug.LogError($"{name} is missing pathfinding references.");
            return;
        }

        GridNode startNode = pathGrid.WorldToNode(transform.position);
        GridNode goalNode = pathGrid.WorldToNode(prizeLocation.position);

        if(startNode == null || goalNode == null)
        {
            Debug.LogWarning($"{name} could not find a valid starting or destination node.");
            return;
        }

        if(!startNode.IsWalkable || !goalNode.IsWalkable)
        {
            Debug.LogWarning($"{name} is an on inaccessible tile, or the prize is inaccessible.");
            return;
        }

        currentPath = pathGrid.RunSearch(startNode, goalNode, useTerrainCosts);

        if(currentPath.Count == 0)
        {
            Debug.LogWarning($"{name} could not find a valid path.");
            isMoving = false;
            
            if(pathLine != null)
                pathLine.enabled = false;
            
            return;
        }

        if(currentPath.Count == 1)
        {
            gridGenerator.AgentReachedPrize(agentName);
            return;
        }

        // Start agent at centre of tile so that movement and path positions line up better with the grid
        movementOffset = new Vector3(0f, transform.position.y - startNode.WorldPosition.y, 0f);

        currentPathIndex = 1;

        DisplayPath();

        isMoving = currentPathIndex < currentPath.Count;
    }

    public void StopNavigation()
    {
        isMoving = false;
        currentPath.Clear();

        if(pathLine != null)
            pathLine.enabled = false;
    }

    #endregion
    
    #region Private Methods

    private void MoveAlongPath()
    {
        if(currentPathIndex >= currentPath.Count)
        {
            isMoving = false;
            gridGenerator.AgentReachedPrize(agentName);
            return;
        }

        Vector3 targetPosition = currentPath[currentPathIndex].WorldPosition + movementOffset;

        transform.position = Vector3.MoveTowards(transform.position, targetPosition, moveSpeed * Time.deltaTime);

        if(Vector3.Distance(transform.position, targetPosition) < 0.01f)
            currentPathIndex++;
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
