using System;
using UnityEngine;

[CreateAssetMenu(fileName = "New Camera Switch Event", menuName = "Modular Assets/Events/Camera Switch Event")]
public class CameraSwitchEvent : ScriptableObject
{
    public event Action<GameObject> Raised;

    public void Raise(GameObject camera)
    {
        Raised?.Invoke(camera);
    }
}