using System.Collections.Generic;
using UnityEngine;

public class StateController : MonoBehaviour
{

    [SerializeField] private PlayerInputReader inputReader;
    
    [Header("Humanoid")]
    [SerializeField] private OnFootMovement onFootMovement;
    [SerializeField] private PlayerLook playerLook;
    [SerializeField] private GameObject humanoidCamera;

    [SerializeField] private GameObject playerVisual; // Reference player visual to hide player while in various states

    public PlayerInputReader InputReader => inputReader;

    public OnFootMovement OnFootMovement => onFootMovement;
    public PlayerLook PlayerLook => playerLook;
    public GameObject HumanoidCamera => humanoidCamera;

    public GameObject PlayerVisual => playerVisual;

    private BaseState _currentState;

    void Start()
    {
        TransitionToState(new HumanoidState(this));
    }

    void Update()
    {
        _currentState?.Update();
    }

    public void TransitionToState(BaseState newState)
    {
        _currentState?.Exit();
        _currentState = newState;
        _currentState.Enter();
    }

    // Exits current state
    public void ExitCurrentState()
    {
        _currentState?.Close();
    }
}