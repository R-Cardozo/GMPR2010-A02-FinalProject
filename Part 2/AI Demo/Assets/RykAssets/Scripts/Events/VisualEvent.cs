using System;
using UnityEngine;

[CreateAssetMenu(fileName = "New Visual Event", menuName = "Modular Assets/Events/Visual Event")]
public class VisualEvent : ScriptableObject
{
    public event Action<GameObject, Vector3, Quaternion> Raised;

    public void Raise(GameObject effect, Vector3 position, Quaternion rotation)
    {
        Raised?.Invoke(effect, position, rotation);
    }
}