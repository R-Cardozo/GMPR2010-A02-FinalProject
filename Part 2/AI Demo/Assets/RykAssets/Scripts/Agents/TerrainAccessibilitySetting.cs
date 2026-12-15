using System;
using UnityEngine;
using UnityEngine.UI;

[Serializable]
public class TerrainAccessibilitySetting
{
    public TerrainType terrainType;
    public bool alwaysAccessible;
    public bool isAccessible = true;
}
