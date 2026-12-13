using UnityEngine;

public class PlayerLook : MonoBehaviour
{
    [SerializeField] private PlayerInputReader inputReader;
    [SerializeField] private Transform cameraPivot;
    
    [Header("Look Sensitivity")]
    [SerializeField] private float mouseSensitivity = 0.25f;
    [SerializeField] private float gamepadSensitivity = 2.5f;

    [Header("Pitch Limits")]
    [SerializeField] private float minPitch = -80f;
    [SerializeField] private float maxPitch = 80f;

    private float _pitch;

    // Cursor control is managed by the StateController & UI systems to prevent
    // conflicts between gameplay and UI cursor states
    void OnEnable()
    {
        // Cursor.lockState = CursorLockMode.Locked;
        // Cursor.visible = false;
    }

    // Cursor control is managed by the StateController & UI systems to prevent
    // conflicts between gameplay and UI cursor states
    void OnDisable()
    {
        // Cursor.lockState = CursorLockMode.None;
        // Cursor.visible = true;
    }

    void Update()
    {
        Vector2 look = (inputReader.MouseLookInput * mouseSensitivity) + (inputReader.GamepadLookInput * gamepadSensitivity);
        transform.Rotate(Vector3.up * look.x);
        _pitch = Mathf.Clamp(_pitch - look.y, minPitch, maxPitch);
        cameraPivot.localRotation = Quaternion.Euler(_pitch, 0f, 0f);
    }
}