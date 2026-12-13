using UnityEngine;

public interface IInteractable // I is placed before interface scripts so it is easier to determine what is an interface script
{
    void Interact(StateController controller);
}
