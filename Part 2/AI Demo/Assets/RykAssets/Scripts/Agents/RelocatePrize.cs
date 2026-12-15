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

    #endregion
}
