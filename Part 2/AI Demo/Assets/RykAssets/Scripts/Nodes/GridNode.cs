using UnityEngine;

public class GridNode : MonoBehaviour
{
    #region Inspector Variables

    [SerializeField] private Vector2Int coordinate;
    [SerializeField] private bool isWalkable = true;

    #endregion
}
