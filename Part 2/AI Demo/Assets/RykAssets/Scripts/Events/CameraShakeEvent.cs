using System;
using UnityEngine;

[CreateAssetMenu(fileName = "New Camera Shake Event", menuName = "Modular Assets/Events/Camera Shake Event")]
public class CameraShakeEvent : ScriptableObject
{
    public event Action<float> Raised;

    public void Raise(float force)
    {
        Raised?.Invoke(force);
    }
}