using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class RelocatePrize : MonoBehaviour
{
    #region Inspector Variables

    [SerializeField] private float prizeYOffset = 0.5f;

    [Header("Raycast Settings")]
    [SerializeField] private LayerMask tileLayer;

    [Header("Grid References")]
    [SerializeField] private GridGenerator gridGenerator;
    [SerializeField] private PathGrid pathGrid;

    [Header("Agent References")]
    [SerializeField] private AgentController navigatorController;
    [SerializeField] private AgentController specialistController;
    [SerializeField] private SaboteurController saboteurController;

    [Header("References")]
    [SerializeField] private Transform prizeLocation;
    [SerializeField] private Camera gameCamera;

    #endregion
    
    #region Private Variables

    private bool isRelocating;

    #endregion
    
    #region Unity Methods

    private void Update()
    {
        if(!isRelocating)
            return;
        
        if(Mouse.current == null || !Mouse.current.leftButton.wasPressedThisFrame)
            return;
        
        // Get mouse position
        Vector2 mousePosition = Mouse.current.position.ReadValue();
        
        // Cast ray from the camera
        Ray ray = gameCamera.ScreenPointToRay(mousePosition);

        if(Physics.Raycast(ray, out RaycastHit hit, 100f, tileLayer))
        {
            Debug.Log($"Raycast Hit: {hit.collider.name}");

            GridNode selectedNode = hit.collider.GetComponentInParent<GridNode>();

            if(selectedNode == null)
            {
                Debug.LogWarning("No GridNode found on selected tile.");
                return;
            }
            
            MovePrize(selectedNode, hit.point.y);
        }
        else
        {
            Debug.Log("Raycase did not hit a tile.");
        }
    }

    #endregion
    
    #region Public Methods

    // Enable/disable prize relocation
    public void StartRelocation()
    {
        if(gridGenerator.GameOver)
            return;
        
        isRelocating = !isRelocating;

        if (isRelocating)
        {
            // Temporarily pause navigation agents and saboteur
            navigatorController.StopNavigation();
            specialistController.StopNavigation();
            saboteurController.SetPaused(true);

            Debug.Log("Select a new tile for the prize.");
        }
        else
        {
            // Resume navigation agents and saboteur
            navigatorController.StartNavigation();
            specialistController.StartNavigation();
            saboteurController.SetPaused(false);

            Debug.Log("Prize relocation cancelled.");
        }
    }

    #endregion
    
    #region Private Methods

    private void MovePrize(GridNode selectedNode, float surfaceY)
    {
        // Prevent placing prize on inaccessible/sabotaged tiles
        if (!selectedNode.IsWalkable)
        {
            Debug.Log("Cannot place the prize on an inaccessible tile.");
            return;
        }

        // Get nodes occupied by all navigation agents
        GridNode navigatorNode = pathGrid.WorldToNode(navigatorController.AgentPosition);
        GridNode specialistNode = pathGrid.WorldToNode(specialistController.AgentPosition);
        GridNode saboteurNode = pathGrid.WorldToNode(saboteurController.transform.position);

        // Prevent placing prize on agents
        if(navigatorNode == selectedNode || specialistNode == selectedNode || saboteurNode == selectedNode)
        {
            Debug.Log("Cannot place the prize on an agent.");
            return;
        }

        // Move prize
        prizeLocation.position = new Vector3(
            selectedNode.WorldPosition.x,
            surfaceY + prizeYOffset,
            selectedNode.WorldPosition.z
        );

        // Exit relocation mode
        isRelocating = false;

        // Resume navigation agents and saboteur
        navigatorController.StartNavigation();
        specialistController.StartNavigation();
        saboteurController.SetPaused(false);

        Debug.Log("Prize Relocated!");
    }

    #endregion
}
