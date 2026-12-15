using System.Collections.Generic;
using UnityEngine;

public class SaboteurController : MonoBehaviour
{
    #region Inspector Variables

    [Header("Grid Settings")]
    [SerializeField] private PathGrid pathGrid;
    [SerializeField] private AgentController navigatorController;
    [SerializeField] private AgentController specialistController;
    [SerializeField] private Transform location;

    [Header("Sabotage Settings")]
    [SerializeField] private float sabotageCooldown = 5f;
    [SerializeField] private float blockedTileDuration = 3f;
    [SerializeField] private float retryInterval = 1f;

    #endregion
}
