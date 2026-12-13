using System.Collections.Generic;
using UnityEngine;

public class PathGrid : MonoBehaviour
{
    #region Inspector Variables

    [Header("Grid Settings")]
    [SerializeField] private int gridWidth = 8;
    [SerializeField] private int gridHeight = 8;

    [Header("Node Settings")]
    [SerializeField] float nodeSize = 1f;

    #endregion
}
