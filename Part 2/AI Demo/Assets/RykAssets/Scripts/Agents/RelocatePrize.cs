using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class RelocatePrize : MonoBehaviour
{
    #region Inspector Variables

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

        if(Physics.Raycast(ray, out RaycastHit hit, 100f))
        {
            GridNode selectedNode = hit.collider.GetComponentInParent<GridNode>();

            if(selectedNode == null)
                return;
            
            MovePrize(selectedNode);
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

        Debug.Log(isRelocating ? "Select a tile for the prize." : "Prize relocation cancelled.");
    }

    #endregion
    
    #region Private Methods

    private void HandleTileSelection()
    {
        if(!isRelocating)
            return;
        
        // Only allow mouse selection
        if(Mouse.current == null || !Mouse.current.leftButton.isPressed)
            return;
        
        // Ignore clicks on UI
        if(EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
            return;
        
        // Get mouse position
        Vector2 mousePosition = Mouse.current.position.ReadValue();

        // Cast ray from the camera
        Ray ray = gameCamera.ScreenPointToRay(mousePosition);

        if(Physics.Raycast(ray, out RaycastHit hit, 100f))
        {
            GridNode selectedNode = hit.collider.GetComponentInParent<GridNode>();

            if(selectedNode == null)
                return;
            
            MovePrize(selectedNode);
        }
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
