using UnityEngine;
using UnityEngine.EventSystems;

public class DefaultSelection : MonoBehaviour
{
    [SerializeField] private GameObject firstSelection;

    private void OnEnable()
    {
        EventSystem.current.SetSelectedGameObject(null);
        EventSystem.current.SetSelectedGameObject(firstSelection);
    }
}
