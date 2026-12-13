using UnityEngine;
using System;

[Serializable]
public class SaveData
{
    // Initialize data
    // public string playerName = "Player";
    public bool fullscreen;
    public float masterVolume = 1.0f;
    public float sfxVolume = 0.65f;
    public float musicVolume = 0.5f;
    public float ambienceVolume = 0.2f;
    public bool muted;
}