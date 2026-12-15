using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class RelocatePrize : MonoBehaviour
{
    #region Inspector Variables

    [Header("Raycast Settings")]
    [SerializeField] private LayerMask tileLayer;

    [Header("References")]
    [SerializeField] private PlayerInputReader inputReader;
    [SerializeField] private GridGenerator gridGenerator;
    [SerializeField] private PathGrid pathGrid;
    [SerializeField] private AgentController navigatorController;
    [SerializeField] private AgentController specialistController;
    [SerializeField] private Transform prizeLocation;
    [SerializeField] private Camera gameCamera;

    #endregion
    
    #region Private Variables

    private bool isRelocating;
    private bool tileSelectionPending;
    private Vector2 selectionPosition;

    #endregion
    
    #region Unity Methods

    private void OnEnable()
    {
        inputReader.SelectTileEvent += HandleTileSelection;
    }

    private void OnDisable()
    {
        inputReader.SelectTileEvent -= HandleTileSelection;
    }

    private void Update()
    {
        if(!tileSelectionPending)
            return;
        
        tileSelectionPending = false;

        if(!isRelocating)
            return;
        
        // Ignore clicks on UI
        if(EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
            return;
        
        // Cast ray from the camera
        Ray ray = gameCamera.ScreenPointToRay(selectionPosition);

        if(Physics.Raycast(ray, out RaycastHit hit, 100f, tileLayer))
        {
            Debug.Log($"Raycast Hit: {hit.collider.name}");

            GridNode selectedNode = hit.collider.GetComponentInParent<GridNode>();

            if(selectedNode == null)
            {
                Debug.LogWarning("No GridNode found on selected tile.");
                return;
            }
            
            MovePrize(selectedNode);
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
            // Temporarily pause navigation agents
            navigatorController.StopNavigation();
            specialistController.StopNavigation();

            Debug.Log("Select a new tile for the prize.");
        }
        else
        {
            // Resume navigation agents
            navigatorController.StartNavigation();
            specialistController.StartNavigation();

            Debug.Log("Prize relocation cancelled.");
        }
    }

    #endregion
    
    #region Private Methods

    private void HandleTileSelection()
    {
        if(!isRelocating)
            return;
        
        // Store mouse position for processing in Update
        selectionPosition = Mouse.current.position.ReadValue();
        tileSelectionPending = true;
    }

    private void MovePrize(GridNode selectedNode)
    {
        // Prevent placing prize on inaccessible/sabotaged tiles
        if (!selectedNode.IsWalkable)
        {
            Debug.Log("Cannot place the prize on an inaccessible tile.");
            return;
        }

        // Get nodes occupied by both navigation agents
        GridNode navigatorNode = pathGrid.WorldToNode(navigatorController.AgentPosition);
        GridNode specialistNode = pathGrid.WorldToNode(specialistController.AgentPosition);

        // Prevent placing prize on navigation agents
        if(navigatorNode == selectedNode || specialistNode == selectedNode)
        {
            Debug.Log("Cannot place the prize on an agent.");
            return;
        }

        // Move prize
        prizeLocation.position = selectedNode.WorldPosition;

        // Notify navigation agents of environment change
        navigatorController.NotifyEnvironmentChange();
        specialistController.NotifyEnvironmentChange();

        // Exit relocation mode
        isRelocating = false;

        Debug.Log("Prize Relocated!");
    }

    #endregion
}
