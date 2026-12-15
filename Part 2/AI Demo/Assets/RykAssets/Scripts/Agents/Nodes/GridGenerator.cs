using System.Collections;
using System.Collections.Generic;
using UnityEngine.UI;
using UnityEngine;
using TMPro;

// Generate 8x8 grid using available terrain
public class GridGenerator : MonoBehaviour
{
    #region Inspector Variables

    [Header("UI Settings")]
    [SerializeField] private TMP_Text winnerText;
    [SerializeField] private StringVariable winner;

    [Header("Grid Settings")]
    [SerializeField] private PathGrid pathGrid;
    [SerializeField] private Transform gridParent;

    [Header("Terrain")]
    [SerializeField] private GameObject[] availableTerrain;

    [Header("Terrain Accessibility")]
    [SerializeField] private List<TerrainAccessibilitySetting> terrainSettings;

    [Header("Agents")]
    [SerializeField] private AgentController navigatorController;
    [SerializeField] private AgentController specialistController;

    [Header("Game Positions")]
    [SerializeField] private Transform navigatorStart;
    [SerializeField] private Transform terrainSpecialistStart;
    [SerializeField] private Transform saboteurStart;
    [SerializeField] private Transform prizeLocation;

    [Header("Generation Settings")]
    [SerializeField] private int maxAttempts; // Max time paths can be recalculated

    #endregion

    #region Private Variables

    private bool hasGeneratedGrid;

    // Prevent multiple generations at once by checking bool value
    private bool isGenerating;

    // Check when game is over to display winner on UI
    private bool gameOver;

    #endregion

    #region Public Properties

    public bool GameOver => gameOver;

    #endregion
    
    #region Unity Methods

    private void Start()
    {
        GenerateGridButton();
    }

    #endregion
    
    #region Public Methods

    // Get accessibility of terrain
    public bool GetTerrainAccessibility(TerrainType terrainType)
    {
        TerrainAccessibilitySetting setting = terrainSettings.Find(item => item.terrainType == terrainType);

        if(setting == null)
            return true;
        
        return setting.alwaysAccessible || setting.isAccessible;
    }

    // Set accessibility of terrain
    public bool SetTerrainAccessibility(TerrainType terrainType, bool accessible)
    {
        if(gameOver || pathGrid == null || pathGrid.Nodes.Count == 0 || isGenerating)
            return false;
        
        TerrainAccessibilitySetting setting = terrainSettings.Find(item => item.terrainType == terrainType);

        if(setting == null || setting.alwaysAccessible)
            return false;
        
        // Remember previous setting
        bool previousAccessibility = setting.isAccessible;
        
        setting.isAccessible = accessible;
        
        ApplyTerrainAccessibility();

        // Ensure both agents can still reach the prize
        if (!HasValidRoutes())
        {
            setting.isAccessible = previousAccessibility;
            ApplyTerrainAccessibility();

            Debug.LogWarning("Terrain accessibility change would prevent a valid route.");
            return false;
        }

        navigatorController.NotifyEnvironmentChange();
        specialistController.NotifyEnvironmentChange();

        return true;
    }

    // Apply accessibility settings to generated grid
    public void ApplyTerrainAccessibility()
    {
        foreach (GridNode node in pathGrid.Nodes)
        {
            if(node == null)
                continue;
            
            TerrainAccessibilitySetting setting = terrainSettings.Find(item => item.terrainType == node.TerrainType);

            if(setting == null)
                continue;
            
            node.IsWalkable = setting.alwaysAccessible || setting.isAccessible;
        }
    }

    // Display winner when prize reached
    public void AgentReachedPrize(string winningAgent)
    {
        if(gameOver)
            return;
        
        gameOver = true;

        navigatorController.StopNavigation();
        specialistController.StopNavigation();

        if(winner != null)
            winner.Value = winningAgent;

        if(winnerText != null)
            winnerText.text = $"Winner: {winner.Value}";
    }

    // Regenerate grid via click of a button
    public void GenerateGridButton()
    {
        if(isGenerating)
            return;
        
        Debug.Log("Generating grid..");
        StartCoroutine(GenerateGrid());
    }

    public IEnumerator GenerateGrid()
    {
        if(isGenerating)
            yield break;
        
        isGenerating = true;

        // Remember if previous game was over
        bool wasGameOver = gameOver;

        // Reset agents to original position only when the game is over,
        // otherwise keeps agents where they are while regenerating grid
        if (wasGameOver)
        {
            // Regenerate agents at original starting positions
            navigatorController.Respawn(navigatorStart.position);
            specialistController.Respawn(terrainSpecialistStart.position);
        }

        gameOver = false;

        if(winner != null)
            winner.Value = "";

        if(winnerText != null)
            winnerText.text = "Winner: N/A";

        // Throw error if there are missing references
        if(pathGrid == null || availableTerrain.Length == 0)
        {
            Debug.LogError("GridGenerator is missing required references.");
            isGenerating = false;
            yield break;
        }

        // Generate grid while max allowed attempts haven't been reached
        for(int attempt = 0; attempt < maxAttempts; attempt++)
        {
            // Prevent agents from following references to tiles being destroyed during regeneration
            navigatorController.StopNavigation();
            specialistController.StopNavigation();
            
            // Clear grid before each grid generation attempt
            ClearGrid();

            // Wait for Unity to destroy previous grid before continuing with grid generation
            yield return null;

            List<GridNode> generatedNodes = new List<GridNode>();

            for(int y = 0; y < pathGrid.GridHeight; y++)
            {
                for(int x = 0; x < pathGrid.GridWidth; x++)
                {
                    GameObject selectedTerrain = availableTerrain[Random.Range(0, availableTerrain.Length)];

                    Vector3 spawnPosition = pathGrid.GridToWorld(x, y);

                    // Randomly rotate tiles for more variation during generation

                    int randomRotation = Random.Range(0, 4) * 90; // Multiplying by 90 ensures each tile will be spawned in 90 degree increments

                    Quaternion spawnRotation = Quaternion.Euler(0f, randomRotation, 0f);

                    // Generate tiles
                    GameObject tile = Instantiate(selectedTerrain, spawnPosition, spawnRotation, gridParent);

                    GridNode node = tile.GetComponent<GridNode>();

                    if(node == null)
                    {
                        Debug.LogError("Terrain prefab is missing its GridNode component.");
                        isGenerating = false;
                        yield break;
                    }

                    generatedNodes.Add(node);
                }
            }

            // Ensure starting positions of agents and prize are on walkable terrain
            Vector2Int navigatorCoordinate = pathGrid.WorldToCoordinate(navigatorController.AgentPosition);
            Vector2Int specialistCoordinate = pathGrid.WorldToCoordinate(specialistController.AgentPosition);
            Vector2Int saboteurCoordinate = pathGrid.WorldToCoordinate(saboteurStart.position);

            EnsureWalkableTile(navigatorCoordinate, generatedNodes);
            EnsureWalkableTile(specialistCoordinate, generatedNodes);
            EnsureWalkableTile(saboteurCoordinate, generatedNodes);

            pathGrid.InitializeNodes(generatedNodes);

            // Apply terrain accessibility settings
            ApplyTerrainAccessibility();

            // Generate new randomized prize location only when game is over
            if(wasGameOver || !hasGeneratedGrid)
                GenerateRandomPrizeLocation();

            if (HasValidRoutes())
            {
                Debug.Log("Grid returned successfully!");

                hasGeneratedGrid = true;

                navigatorController.StartNavigation();
                specialistController.StartNavigation();

                isGenerating = false;
                
                yield break;
            }
        }

        Debug.LogError("Could not generate a grid with valid routes.");
        isGenerating = false;
    }

    #endregion
    
    #region Private Methods

    // Generate a random prize location
    private void GenerateRandomPrizeLocation()
    {
        List<GridNode> availableNodes = new List<GridNode>();

        GridNode navigatorNode = pathGrid.WorldToNode(navigatorController.AgentPosition);
        GridNode specialistNode = pathGrid.WorldToNode(specialistController.AgentPosition);
        GridNode saboteurNode = pathGrid.WorldToNode(saboteurStart.position);

        foreach (GridNode node in pathGrid.Nodes)
        {
            if(node == null || !node.IsWalkable)
                continue;
            
            if(node == navigatorNode || node == specialistNode || node == saboteurNode)
                continue;
            
            availableNodes.Add(node);
        }

        if(availableNodes.Count == 0)
        {
            Debug.LogWarning("No available nodes for prize placement.");
            return;
        }

        GridNode selectedNode = availableNodes[Random.Range(0, availableNodes.Count)];
        prizeLocation.position = selectedNode.WorldPosition;
    }

    // Regenerate tile if not walkable
    private void EnsureWalkableTile(Vector2Int coordinate, List<GridNode> generatedNodes)
    {
        if(coordinate.x < 0 || coordinate.x >= pathGrid.GridWidth || coordinate.y < 0 || coordinate.y >= pathGrid.GridHeight)
        {
            Debug.LogWarning("An agent/prize is outside of the grid.");
            return;
        }

        int nodeIndex = coordinate.y * pathGrid.GridWidth + coordinate.x;

        GridNode currentNode = generatedNodes[nodeIndex];

        if(currentNode.IsWalkable)
            return;
        
        // Iterate through available walkable terrain
        List<GameObject> walkableTerrain = new List<GameObject>();

        foreach(GameObject terrain in availableTerrain)
        {
            GridNode terrainNode = terrain.GetComponent<GridNode>();

            if(terrainNode != null && terrainNode.IsWalkable)
                walkableTerrain.Add(terrain);
        }

        if(walkableTerrain.Count == 0)
        {
            Debug.LogError("No walkable terrain prefabs are available.");
            return;
        }

        // Replace inaccessible terrain with walkable terrain
        GameObject selectedTerrain = walkableTerrain[Random.Range(0, walkableTerrain.Count)];

        Vector3 spawnPosition = currentNode.WorldPosition;
        int randomRotation = Random.Range(0, 4) * 90;
        Quaternion spawnRotation = Quaternion.Euler(0f, randomRotation, 0f);

        GameObject newTile = Instantiate(selectedTerrain, spawnPosition, spawnRotation, gridParent);

        GridNode newNode = newTile.GetComponent<GridNode>();
        newNode.SetCoordinate(coordinate);

        generatedNodes[nodeIndex] = newNode;

        Destroy(currentNode.gameObject);
    }

    private bool HasValidRoutes()
    {
        GridNode navigatorNode = pathGrid.WorldToNode(navigatorController.AgentPosition);
        GridNode specialistNode = pathGrid.WorldToNode(specialistController.AgentPosition);
        GridNode saboteurNode = pathGrid.WorldToNode(saboteurStart.position);
        GridNode prizeNode = pathGrid.WorldToNode(prizeLocation.position);

        if(navigatorNode == null || specialistNode == null || saboteurNode == null || prizeNode == null)
        {
            Debug.LogWarning("An agent/prize is outside of the grid.");
            return false;
        }

        // Check if navigator is on a tile that is walkable
        if (!navigatorNode.IsWalkable)
        {
            Debug.LogWarning("Navigator is on an inaccessible tile.");
            return false;
        }

        // Check if terrain specialist is on a tile that is walkable
        if (!specialistNode.IsWalkable)
        {
            Debug.LogWarning("Terrain Specialist is on an inaccessible tile.");
            return false;
        }

        // Check if saboteur is on a tile that is walkable
        if (!saboteurNode.IsWalkable)
        {
            Debug.LogWarning("Saboteur is on an inaccessible tile.");
            return false;
        }

        // Check if prize is an a tile that is walkable
        if (!prizeNode.IsWalkable)
        {
            Debug.LogWarning("Prize is on an inaccessible tile.");
            return false;
        }
        
        List<GridNode> navigatorPath = pathGrid.RunSearch(navigatorNode, prizeNode);
        List<GridNode> specialistPath = pathGrid.RunSearch(specialistNode, prizeNode, true);

        if(navigatorPath.Count == 0)
            Debug.LogWarning("Navigator has no valid route. Try regenerating the grid.");
        
        if(specialistPath.Count == 0)
            Debug.LogWarning("Terrain Specialist has no valid route");
        
        Debug.Log($"Navigator Path: {navigatorPath.Count}");
        Debug.Log($"Specialist Path: {specialistPath.Count}");

        return navigatorPath.Count > 0 && specialistPath.Count > 0;
    }

    // Clears each tile in grid when called
    private void ClearGrid()
    {
        for(int i = gridParent.childCount - 1; i >= 0; i--)
            Destroy(gridParent.GetChild(i).gameObject);
    }

    #endregion
}
