using System.Collections.Generic;
using UnityEngine;

public class PathGrid : MonoBehaviour
{
    #region Inspector Variables

    [Header("Grid Settings")]
    [SerializeField] private int gridWidth = 8;
    [SerializeField] private int gridHeight = 8;
    [SerializeField] private Transform gridOrigin;

    [Header("Node Settings")]
    [SerializeField] float nodeSize = 1f;
    [SerializeField] float gizmoHeight = 0.3f;
    [SerializeField] private List<GridNode> nodes = new List<GridNode>();

    [Header("Pathfinding Settings")]
    [SerializeField] private LayerMask obstacleMask;
    [SerializeField] private AStarPathfinder pathfinder;

    #endregion

    #region Private Variables

    private List<GridNode> currentPath = new List<GridNode>();

    #endregion

    #region Public Properties

    public List<GridNode> CurrentPath
    {
        get
        {
            return currentPath;
        }
    }

    public int GridWidth
    {
        get
        {
            return gridWidth;
        }
    }

    public int GridHeight
    {
        get
        {
            return gridHeight;
        }
    }

    public float NodeSize
    {
        get
        {
            return nodeSize;
        }
    }

    #endregion

    #region Unity Methods

    // Configure node coordinates and refresh walkability on Awake
    private void Awake()
    {
        ConfigureNodeCoordinates();
        RefreshWalkability();
    }

    #endregion

    #region Public Methods

    // Convert grid coordinate into it's world-space position
    public Vector3 GridToWorld(int gridX, int gridY)
    {
        Vector3 gridOffset = new Vector3(
            (gridX + 0.5f) * nodeSize,
            0f,
            (gridY + 0.5f) * nodeSize
        );

        return gridOrigin.position + gridOffset;
    }

    // Convert world-position into a grid coordinate
    public Vector2Int WorldToCoordinate(Vector3 worldPosition)
    {
        Vector3 relativePosition = worldPosition - gridOrigin.position;

        int gridX = Mathf.FloorToInt(relativePosition.x / nodeSize);
        int gridY = Mathf.FloorToInt(relativePosition.z / nodeSize);

        return new Vector2Int(gridX, gridY);
    }

    // Convert world-position into a node, and return null if position is outside of the grid
    public GridNode WorldToNode(Vector3 worldPosition)
    {
        Vector2Int coordinate = WorldToCoordinate(worldPosition);

        if(coordinate.x < 0 || coordinate.x >= gridWidth || coordinate.y < 0 || coordinate.y >= gridHeight)
            return null;
        
        return GetNode(coordinate.x, coordinate.y);
    }

    // Update walkability using current obstacle geometry
    [ContextMenu("Refresh Walkability")]
    public void RefreshWalkability()
    {
        Vector3 halfExtents = new Vector3(
            nodeSize * 0.45f,
            0.5f,
            nodeSize * 0.45f
        );

        foreach(GridNode node in nodes)
        {
            if(node == null)
                continue;
            
            bool isBlocked = Physics.CheckBox(
                node.WorldPosition,
                halfExtents,
                Quaternion.identity,
                obstacleMask,
                QueryTriggerInteraction.Ignore
            );

            node.IsWalkable = !isBlocked;
        }
    }

    // Return walkable cardinal neighbours of a node
    public List<GridNode> GetNeighbours(GridNode node)
    {
        List<GridNode> neighbours = new List<GridNode>();

        Vector2Int coordinate = node.Coordinate;

        AddNeighbourIfWalkable(neighbours, coordinate.x, coordinate.y + 1);
        AddNeighbourIfWalkable(neighbours, coordinate.x + 1, coordinate.y);
        AddNeighbourIfWalkable(neighbours, coordinate.x, coordinate.y - 1);
        AddNeighbourIfWalkable(neighbours, coordinate.x - 1, coordinate.y);

        return neighbours;
    }

    // Clears A* search information from every node
    public void ResetSearch()
    {
        foreach(GridNode node in nodes)
        {
            if(node == null)
                continue;
            
            node.ResetSearch();
        }

        currentPath.Clear();
    }

    // Runs A* using supplied starting and destination nodes
    public List<GridNode> RunSearch(GridNode startNode, GridNode goalNode, bool useTerrainCosts = false)
    {
        if(pathfinder == null || startNode == null || goalNode == null)
        {
            CurrentPath.Clear();
            return currentPath;
        }

        currentPath = pathfinder.FindPath(this, startNode, goalNode, useTerrainCosts);
        return currentPath;
    }

    // Store path for visualization
    public void SetPath(List<GridNode> path)
    {
        currentPath = path;
    }

    #endregion

    #region Private Methods

    // Assigns coordinates to nodes using their world positions
    private void ConfigureNodeCoordinates()
    {
        foreach(GridNode node in nodes)
        {
            if(node == null)
                continue;
            
            node.SetCoordinate(WorldToCoordinate(node.WorldPosition));
        }
    }

    // Returns node at a grid coordinate
    private GridNode GetNode(int gridX, int gridY)
    {
        if(gridX < 0 || gridX >= gridWidth || gridY < 0 || gridY >= gridHeight)
            return null;
        
        int nodeIndex = gridY * gridWidth + gridX;

        if(nodeIndex < 0 || nodeIndex >= nodes.Count)
            return null;
        
        return nodes[nodeIndex];
    }

    // Adds a node to the neighbour collection if it exists and is walkable
    private void AddNeighbourIfWalkable(List<GridNode> neighbours, int gridX, int gridY)
    {
        GridNode neighbourNode = GetNode(gridX, gridY);

        if(neighbourNode == null || !neighbourNode.IsWalkable)
            return;
        
        neighbours.Add(neighbourNode);
    }

    // Draws grid and current path in scene view
    private void OnDrawGizmos()
    {
        if(nodes == null)
            return;
        
        foreach(GridNode node in nodes)
        {
            if(node == null)
                continue;
            
            Color nodeColour = node.IsWalkable ? new Color(1f, 1f, 1f, 0.12f) : new Color(0f, 0f, 0f, 0.45f);

            if(currentPath != null && currentPath.Contains(node))
                nodeColour = new Color(0f, 1f, 1f, 0.45f);
            else if(node.IsClosed)
                nodeColour = new Color(1f, 0.55f, 0f, 0.20f);
            else if(node.IsOpen)
                nodeColour = new Color(1f, 1f, 0f, 0.20f);
            
            Gizmos.color = nodeColour;

            Vector3 gizmoPosition = node.WorldPosition + Vector3.up * gizmoHeight;

            Gizmos.DrawCube(
                gizmoPosition,
                new Vector3(nodeSize * 0.9f, 0.05f, nodeSize * 0.9f)
            );
        }
    }

    #endregion
}
