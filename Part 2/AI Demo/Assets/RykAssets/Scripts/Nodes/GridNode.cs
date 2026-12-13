using UnityEngine;

public class GridNode : MonoBehaviour
{
    #region Inspector Variables

    [SerializeField] private Vector2Int coordinate;
    [SerializeField] private bool isWalkable = true;

    #endregion

    #region Public Variables

    public int GCost;
    public int HCost;
    public int FCost;
    public bool IsOpen;
    public bool IsClosed;
    public GridNode Parent;

    #endregion
}
