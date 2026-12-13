using UnityEngine;
using UnityEngine.Events;

public class GameEventListener : MonoBehaviour
{
    [Tooltip("The game event being listened to")]
    public GameEvent Event;

    [Tooltip("Reponse to invoke when event is raised")]
    public UnityEvent Response;

    public void OnEnable()
    {
        if(Event != null)
        {
            Event.RegisterListener(this);
        }
    }

    public void OnDisable()
    {
        if(Event != null)
        {
            Event.UnregisterListener(this);
        }
    }

    public void OnEventRaised()
    {
        Response?.Invoke();
    }
}
