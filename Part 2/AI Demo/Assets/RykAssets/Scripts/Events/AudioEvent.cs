using System;
using UnityEngine;

[CreateAssetMenu(fileName = "New Audio Event", menuName = "Modular Assets/Events/Audio Event")]
public class AudioEvent : ScriptableObject
{
    public event Action<AudioClip, Vector3> Raised;

    public void Raise(AudioClip clip, Vector3 position)
    {
        Raised?.Invoke(clip, position);
    }
}