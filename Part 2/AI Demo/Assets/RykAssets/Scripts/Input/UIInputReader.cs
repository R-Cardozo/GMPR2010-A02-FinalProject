using UnityEngine;
using UnityEngine.InputSystem;
using System;

// Used for UI Navigation
[CreateAssetMenu(fileName = "New UI Input Reader", menuName = "Modular Assets/Input/UI Input Reader")]
public class UIInputReader : ScriptableObject
{
    // Generic action for input events
    public event Action<Vector2> NavigateEvent;
    public event Action SubmitEvent;
    public event Action PauseEvent;
    public event Action TabEvent; // Refocuses keyboard with [tab] button

    // Create reference to GameInput.cs
    private UIInput _input;

    private void OnEnable()
    {
        if(_input == null)
        {
            _input = new UIInput();

            // Subscribe to input system's events
            _input.UI.Navigate.performed += HandleNavigate;
            _input.UI.Submit.performed += HandleSubmit;
            _input.UI.Pause.performed += HandlePause;
            _input.UI.Tab.performed += HandleTab;
        }

        // Turn on action map
        _input.UI.Enable();
    }

    public void OnDisable()
    {
        if(_input == null)
            return;

        // Unsubscribe from events when disabled to prevent memory leaks
        _input.UI.Navigate.performed -= HandleNavigate;
        _input.UI.Submit.performed -= HandleSubmit;
        _input.UI.Pause.performed -= HandlePause;
        _input.UI.Tab.performed -= HandleTab;

        _input.UI.Disable();
    }

    // Called when input system hears Navigate event
    private void HandleNavigate(InputAction.CallbackContext context)
    {
        // ?.Invoke checks to see if any scripts are actually listening before shouting
        NavigateEvent?.Invoke(context.ReadValue<Vector2>());
    }

    // Called when input system hears Submit event
    private void HandleSubmit(InputAction.CallbackContext context)
    {
        SubmitEvent?.Invoke();
    }

    // Called when input system hears Submit event
    private void HandlePause(InputAction.CallbackContext context)
    {
        PauseEvent?.Invoke();
    }

    // Called when input system hears Submit event
    private void HandleTab(InputAction.CallbackContext context)
    {
        TabEvent?.Invoke();
    }
}