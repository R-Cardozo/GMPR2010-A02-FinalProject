using System;
using UnityEngine;
using UnityEngine.UI;

[Serializable]
public class TerrainAccessibilitySetting
{
    public TerrainType terrainType;
    public Toggle accessibilityToggle;
    public bool alwaysAccessible;
}
