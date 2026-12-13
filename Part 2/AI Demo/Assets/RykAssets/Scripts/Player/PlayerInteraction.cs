using System;
using UnityEngine;
using UnityEngine.Animations;

public class PlayerInteraction : MonoBehaviour
{
    [Header("Refereneces")]
    [SerializeField] private PlayerInputReader inputReader;
    [SerializeField] private StateController stateController;
    [SerializeField] private Transform rayOrigin;

    [Header("Sensor")]
    [SerializeField, Range(0.5f, 10f)] private float interactRange = 3f;
    [SerializeField] private LayerMask interactableLayers;

    [Header("Prompt")]
    [SerializeField] private BoolVariable canInteract;
    [SerializeField] private GameEvent interactTargetChanged;
    [SerializeField] private StringVariable _lookingAt;

    private bool _isQuitting;

    private void OnEnable()
    {
        inputReader.InteractEvent += HandleInteract;
    }

    private void Start()
    {
        canInteract.Value = false;
        interactTargetChanged.Raise();
    }

    private void Update()
    {
        SetCanInteract(FindInteractable(out _));

        bool hasTarget = FindInteractable(out IInteractable interactable);

        string targetName = hasTarget ? ((Component)interactable).gameObject.name : "";

        bool targetChanged = _lookingAt.Value != targetName;

        _lookingAt.Value = targetName;

        if(targetChanged && canInteract.Value == hasTarget)
            interactTargetChanged.Raise();
    }

    private void OnDisable()
    {
        inputReader.InteractEvent -= HandleInteract;

        if(!_isQuitting) SetCanInteract(false);
    }
    
    private void HandleInteract()
    {
        if(FindInteractable(out IInteractable interactable))
            interactable.Interact(stateController);
    }

    private bool FindInteractable(out IInteractable interactable)
    {
        interactable = null;
        
        // Debug.DrawRay();

        return Physics.Raycast(
            rayOrigin.position,
            rayOrigin.forward,
            out RaycastHit hit,
            interactRange,
            interactableLayers,
            QueryTriggerInteraction.Ignore
        ) && (interactable = hit.collider.GetComponentInParent<IInteractable>()) != null;
    }

    private void SetCanInteract(bool value)
    {
        if(canInteract.Value == value) return;
        canInteract.Value = value;

        interactTargetChanged.Raise();
    }

    private void OnApplicationQuit()
    {
        _isQuitting = true;
    }
}