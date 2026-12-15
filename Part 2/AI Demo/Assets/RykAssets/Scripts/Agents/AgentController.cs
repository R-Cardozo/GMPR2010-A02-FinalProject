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
    private bool navigationEnabled;
    private bool actionPerformed;
    private bool routeChanged;

    #endregion
    
    #region Properties

    public AgentState CurrentState => currentState;
    public Vector3 AgentPosition => transform.position;
    public string AgentName => agentName;

    #endregion
    
    #region Unity Methods

    private void Update()
    {
        switch (currentState)
        {
            case AgentState.Idle:
                Idle();
                break;
            
            case AgentState.CalculatePath:
                CalculatePath();
                break;
            
            case AgentState.FollowingPath:
                FollowingPath();
                break;
            
            case AgentState.RecalculatePath:
                RecalculatePath();
                break;
            
            case AgentState.GoalReached:
                GoalReached();
                break;
        }
    }

    #endregion
    
    #region Public Methods

    // Begin navigation after grid has been generated
    public void StartNavigation()
    {
        navigationEnabled = true;
        routeChanged = false;
        EnterState(AgentState.CalculatePath);
    }

    // Stop movement before regenerating grid
    public void StopNavigation()
    {
        navigationEnabled = false;
        agentMovement.StopNavigation();
        routeChanged = false;
        EnterState(AgentState.Idle);
    }

    // Upon game over, return agent to its original position
    public void Respawn(Vector3 spawnPosition)
    {
        agentMovement.Respawn(spawnPosition);
        EnterState(AgentState.Idle);
    }

    // Notify FSM that current route may no longer be valid
    public void NotifyEnvironmentChange()
    {
        if(!navigationEnabled)
            return;

        routeChanged = true;

        if(currentState == AgentState.FollowingPath)
            EnterState(AgentState.RecalculatePath);
        else if(currentState == AgentState.Idle)
            EnterState(AgentState.CalculatePath);
    }

    #endregion
    
    #region FSM Methods

    private void EnterState(AgentState newState)
    {
        currentState = newState;
        actionPerformed = false;

        Debug.Log($"{agentName} Entered State: {currentState}");
    }

    private void Idle()
    {
        // Wait for environment changes/navigation to begin
        if (routeChanged)
        {
            routeChanged = false;
            EnterState(AgentState.CalculatePath);
        }
    }

    private void CalculatePath()
    {
        if(actionPerformed)
            return;
        
        actionPerformed = true;
        bool pathFound = agentMovement.BeginNavigation();

        if(!pathFound){
            EnterState(AgentState.Idle);
            return;
        }

        if (agentMovement.HasReachedDestination)
        {
            EnterState(AgentState.GoalReached);
            return;
        }

        EnterState(AgentState.FollowingPath);
    }

    private void FollowingPath()
    {
        if (routeChanged)
        {
            routeChanged = false;
            EnterState(AgentState.RecalculatePath);
            return;
        }

        if(agentMovement.HasReachedDestination)
            EnterState(AgentState.GoalReached);
    }

    private void RecalculatePath()
    {
        if(actionPerformed)
            return;
        
        actionPerformed = true;
        bool pathFound = agentMovement.BeginNavigation();

        if(!pathFound){
            EnterState(AgentState.Idle);
            return;
        }

        if(agentMovement.HasReachedDestination)
        {
            EnterState(AgentState.GoalReached);
            return;
        }

        EnterState(AgentState.FollowingPath);
    }

    private void GoalReached()
    {
        if(actionPerformed)
            return;
        
        actionPerformed = true;
        agentMovement.ReportGoalReached(gridGenerator, agentName);
    }

    #endregion
}
