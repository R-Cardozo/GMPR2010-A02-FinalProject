using System.Collections.Generic;
using UnityEngine;

public class StateController : MonoBehaviour
{

    [SerializeField] private PlayerInputReader inputReader;

    public PlayerInputReader InputReader => inputReader;

    private BaseState _currentState;

    void Start()
    {
        TransitionToState(new GameState(this));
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