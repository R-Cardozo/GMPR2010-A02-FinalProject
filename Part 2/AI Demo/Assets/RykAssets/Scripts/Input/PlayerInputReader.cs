using UnityEngine;
using System;
using UnityEngine.InputSystem;

[CreateAssetMenu(fileName = "New Player Input Reader", menuName = "Modular Assets/Input/Player Input Reader")]
public class PlayerInputReader : ScriptableObject
{
    public event Action InteractEvent;
    public event Action FireEvent;
    public event Action SelectTileEvent;
    public Vector2 MoveInput { get; private set; }
    public Vector2 LookInput => _controls.Player.Look.ReadValue<Vector2>();

    private PlayerInput _controls;

    // Separate look sensitity into controller and mouse
    public Vector2 MouseLookInput { get; private set; }
    public Vector2 GamepadLookInput { get; private set; }

    private void OnEnable()
    {
        if(_controls == null)
        {
            _controls = new PlayerInput();
        }


        // Subscribe to look controls to adjust controller and mouse sensitivity
        _controls.Player.Look.performed += HandleLook;
        _controls.Player.Look.canceled += HandleLook;
        
        _controls.Player.Move.performed += HandleMove;
        _controls.Player.Move.canceled += HandleMove;
        _controls.Player.Interact.performed += HandleInteract;
        _controls.Player.Crouch.performed += HandleFire;
        _controls.Player.Attack.performed += HandleSelectTile;
        _controls.Player.Enable();
    }

    private void OnDisable()
    {
         // Unsubscribe from look controls
         _controls.Player.Look.performed -= HandleLook;
         _controls.Player.Look.canceled -= HandleLook;

        _controls.Player.Move.performed -= HandleMove;
        _controls.Player.Move.canceled -= HandleMove;
        _controls.Player.Interact.performed -= HandleInteract;
        _controls.Player.Crouch.performed -= HandleFire;
        _controls.Player.Attack.performed -= HandleSelectTile;
        _controls.Player.Disable();
    }

    private void HandleMove(InputAction.CallbackContext context)
    {
        MoveInput = context.ReadValue<Vector2>();
    }

    private void HandleInteract(InputAction.CallbackContext context)
    {
        Debug.Log("PlayerInputReader: Interact Button Pressed"); // Debug for issues with swapping between cameras
        InteractEvent?.Invoke();
    }

    private void HandleFire(InputAction.CallbackContext context)
    {
        FireEvent?.Invoke();
    }

    // Determine whether current input is using a mouse or gamepad
    private void HandleLook(InputAction.CallbackContext context)
    {
        if(context.control.device is Mouse)
            MouseLookInput = context.ReadValue<Vector2>();
        
        else if(context.control.device is Gamepad)
            GamepadLookInput = context.ReadValue<Vector2>();
    }

    // Allow player to select tiles
    private void HandleSelectTile(InputAction.CallbackContext context)
    {
        // Only allow mouse clicks to select tiles
        if(context.control.device is Mouse)
            SelectTileEvent?.Invoke();
    }
}