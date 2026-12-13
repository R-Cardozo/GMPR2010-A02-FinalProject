using System;
using UnityEngine;

[CreateAssetMenu(fileName = "New Animation Event", menuName = "Modular Assets/Events/Animation Event")]
public class AnimationEvent : ScriptableObject
{
    public event Action<Animator> Raised;

    public void Raise(Animator animator)
    {
        Raised?.Invoke(animator);
    }
}