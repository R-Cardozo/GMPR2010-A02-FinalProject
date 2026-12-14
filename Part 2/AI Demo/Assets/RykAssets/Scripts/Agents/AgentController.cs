using UnityEngine;

public class AgentController : MonoBehaviour
{
    #region Inspector Variables

    [Header("Agent Settings")]
    [SerializeField] private AgentMovement agentMovement;
    [SerializeField] private GridGenerator gridGenerator;
    [SerializeField] private string agentName;

    #endregion
    
    #region Private Variables

    private AgentState currentState = AgentState.Idle;
    private bool actionPerformed;
    private bool routeChanged;

    #endregion
    
    #region Properties

    public AgentState CurrentState => currentState;
    public Vector3 AgentPosition => transform.position;

    #endregion
}
