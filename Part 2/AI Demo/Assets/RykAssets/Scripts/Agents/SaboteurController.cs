using System.Collections.Generic;
using UnityEngine;

public class SaboteurController : MonoBehaviour
{
    #region Inspector Variables

    [Header("Agent Settings")]
    [SerializeField] private string agentName;

    [Header("Grid Settings")]
    [SerializeField] private PathGrid pathGrid;
    [SerializeField] private GridGenerator gridGenerator;
    [SerializeField] private AgentController navigatorController;
    [SerializeField] private AgentController specialistController;
    [SerializeField] private Transform prizeLocation;

    [Header("Sabotage Settings")]
    [SerializeField] private float sabotageCooldown = 5f;
    [SerializeField] private float blockedTileDuration = 3f;
    [SerializeField] private float retryInterval = 1f;

    #endregion
    
    #region Private Variables

    private SaboteurState currentState = SaboteurState.EvaluateGrid;

    private List<GridNode> eligibleTiles = new List<GridNode>();

    private GridNode selectedTile;
    private GridNode blockedTile;

    private float cooldownTimer;
    private float blockedTileTimer;
    private float nextEvaluationTime;

    private bool actionPerformed;
    private bool isPaused;

    #endregion
    
    #region Properties

    public SaboteurState CurrentState => currentState;
    public string AgentName => agentName;

    #endregion
    
    #region Unity Methods

    private void Update()
    {
        if(gridGenerator != null && gridGenerator.GameOver)
        {
            if(blockedTile != null)
            {
                blockedTile.IsSabotaged = false;
                blockedTile = null;
            }
            
            return;
        }

        if(isPaused)
            return;

        switch (currentState)
        {
            case SaboteurState.EvaluateGrid:
                EvaluateGrid();
                break;
            
            case SaboteurState.SelectTile:
                SelectTile();
                break;
            
            case SaboteurState.SabotageTile:
                SabotageTile();
                break;
            
            case SaboteurState.Cooldown:
                Cooldown();
                break;
        }
    }

    #endregion

    #region Public Methods

    // Pause saboteur when called, and if applicable, restore temporarily blocked tile
    public void SetPaused(bool paused)
    {
        isPaused = paused;

        if(isPaused && blockedTile != null)
        {
            blockedTile.IsSabotaged = false;

            Debug.Log($"Saboteur Restored Tile: {blockedTile.Coordinate}");

            blockedTile = null;

            navigatorController.NotifyEnvironmentChange();
            specialistController.NotifyEnvironmentChange();
        }
    }

    #endregion
    
    #region FSM Methods

    private void EnterState(SaboteurState newState)
    {
        currentState = newState;
        actionPerformed = false;

        Debug.Log($"Saboteur Entered State: {currentState}");
    }

    // Evaluate eligible tiles to block off/sabotage
    private void EvaluateGrid()
    {
        if(Time.time < nextEvaluationTime)
            return;
        
        eligibleTiles.Clear();

        if(pathGrid == null || navigatorController == null || specialistController == null || prizeLocation == null)
            return;
        
        GridNode navigatorNode = pathGrid.WorldToNode(navigatorController.AgentPosition);
        GridNode specialistNode = pathGrid.WorldToNode(specialistController.AgentPosition);
        GridNode saboteurNode = pathGrid.WorldToNode(transform.position);
        GridNode prizeNode = pathGrid.WorldToNode(prizeLocation.position);

        if(navigatorNode == null || specialistNode == null || saboteurNode == null || prizeNode == null)
            return;
        
        foreach(GridNode node in pathGrid.Nodes)
        {
            if(node == null || !node.IsWalkable)
                continue;
            
            // Prevents saboteur from blocking the prize or occupied tiles
            if(node == navigatorNode || node == specialistNode || node == saboteurNode || node == prizeNode)
                continue;
            
            // Select tiles that preserve both agents' routes
            if(PreservesValidRoutes(node, navigatorNode, specialistNode, prizeNode))
                eligibleTiles.Add(node);
        }

        if(eligibleTiles.Count > 0)
            EnterState(SaboteurState.SelectTile);
        else
            nextEvaluationTime = Time.time + retryInterval;
    }

    private void SelectTile()
    {
        if(actionPerformed)
            return;
        
        actionPerformed = true;

        if(eligibleTiles.Count == 0)
        {
            EnterState(SaboteurState.EvaluateGrid);
            return;
        }

        int randomIndex = Random.Range(0, eligibleTiles.Count);
        selectedTile = eligibleTiles[randomIndex];

        EnterState(SaboteurState.SabotageTile);
    }

    private void SabotageTile()
    {
        if(actionPerformed)
            return;
        
        actionPerformed = true;

        if(selectedTile == null || !selectedTile.IsWalkable)
        {
            EnterState(SaboteurState.EvaluateGrid);
            return;
        }

        blockedTile = selectedTile;
        blockedTile.IsSabotaged = true;

        Debug.Log($"Saboteur Blocked Tile: {blockedTile.Coordinate}");

        // Notify both navigation agents that their paths may have changed
        navigatorController.NotifyEnvironmentChange();
        specialistController.NotifyEnvironmentChange();

        cooldownTimer = 0f;
        blockedTileTimer = 0f;

        EnterState(SaboteurState.Cooldown);
    }

    private void Cooldown()
    {
        cooldownTimer += Time.deltaTime;
        blockedTileTimer += Time.deltaTime;

        // Restore temporarily blocked tile
        if(blockedTile != null && blockedTileTimer >= blockedTileDuration)
        {
            blockedTile.IsSabotaged = false;

            Debug.Log($"Saboteur Restored Tile: {blockedTile.Coordinate}");

            blockedTile = null;

            // Notify both navigation agents that the tile is accessible again,
            // and they can recalculate their routes
            navigatorController.NotifyEnvironmentChange();
            specialistController.NotifyEnvironmentChange();
        }

        // Wait until sabotage cooldown has expired
        if(cooldownTimer >= sabotageCooldown && blockedTile == null)
        {
            selectedTile = null;
            EnterState(SaboteurState.EvaluateGrid);
        }
    }

    #endregion
    
    #region Private Methods

    private bool PreservesValidRoutes(GridNode candidate, GridNode navigatorNode, GridNode specialistNode, GridNode prizeNode)
    {
        // Preserve current visualization path
        List<GridNode> previousPath = new List<GridNode>(pathGrid.CurrentPath);

        // Temporarily block candidate tile
        candidate.IsSabotaged = true;

        List<GridNode> navigatorPath = pathGrid.RunSearch(navigatorNode, prizeNode);
        List<GridNode> specialistPath = pathGrid.RunSearch(specialistNode, prizeNode, true);

        // Restore candidate tile
        candidate.IsSabotaged = false;

        // Restore previous visualization path
        pathGrid.SetPath(previousPath);

        return navigatorPath.Count > 0 && specialistPath.Count > 0;
    }

    #endregion
}
