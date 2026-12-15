using UnityEngine;

public class GridNode : MonoBehaviour
{
    #region Inspector Variables

    [Header("Node Settings")]
    [SerializeField] private Vector2Int coordinate;
    [SerializeField] private bool isWalkable = true;
    [SerializeField] private int movementCost = 1;

    [Header("Sabotage Settings")]
    [SerializeField] private TerrainType terrainType;
    [SerializeField] private bool isSabotaged;

    #endregion

    #region Public Variables

    public int GCost;
    public int HCost;
    public int FCost;
    public bool IsOpen;
    public bool IsClosed;
    public GridNode Parent;

    #endregion

    #region Public Properties

    public Vector2Int Coordinate
    {
        get
        {
            return coordinate;
        }
    }

    public Vector3 WorldPosition
    {
        get
        {
            return transform.position;
        }
    }

    public bool IsWalkable
    {
        get
        {
            return isWalkable && !isSabotaged;
        }
        set
        {
            isWalkable = value;
        }
    }

    public int MovementCost
    {
        get
        {
            return movementCost;
        }
        set
        {
            movementCost = Mathf.Max(1, value);
        }
    }

    public TerrainType TerrainType => terrainType;

    public bool IsSabotaged
    {
        get
        {
            return isSabotaged;
        }
        set
        {
            isSabotaged = value;
        }
    }

    #endregion

    #region Public Methods

    // Assigns grid coordinate calculated by PathGrid
    public void SetCoordinate(Vector2Int newCoordinate)
    {
        coordinate = newCoordinate;
    }

    // Updates the total estimate path cost
    public void CalculateFCost()
    {
        FCost = GCost + HCost;
    }

    // Restores the node to an unused search state
    public void ResetSearch()
    {
        GCost = int.MaxValue;
        HCost = 0;
        FCost = int.MaxValue;
        IsOpen = false;
        IsClosed = false;
        Parent = null;
    }

    #endregion
}
