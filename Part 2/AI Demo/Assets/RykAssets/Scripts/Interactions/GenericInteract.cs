using UnityEngine;

public class GenericInteract : MonoBehaviour, IInteractable
{
    // Used as a generic interaction (mainly for debugging purposes)
    public void Interact(StateController controller)
    {
        Debug.Log("Interacted With: " + name);
    }
}