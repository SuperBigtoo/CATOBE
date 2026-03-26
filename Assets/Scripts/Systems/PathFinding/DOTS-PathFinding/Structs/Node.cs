namespace Assets.Scripts.Systems.PathFinding.DOTS_PathFinding
{
    /// <summary>
    /// Represents a node used in pathfinding algorithms, containing position, cost metrics, and navigation metadata.
    /// </summary>
    /// <remarks>The Node struct stores the coordinates, cost values, and type information necessary for
    /// evaluating and traversing paths in grid-based pathfinding scenarios. It also tracks the index of the parent node
    /// to facilitate path reconstruction after a search is complete.</remarks>
    public struct Node
    {
        public float x;
        public float y;
        public int index;

        public float gCost;
        public float hCost;
        public readonly float FCost => gCost + hCost;

        public int type; // Type of tile (e.g., OPEN, BLOCK)
        public int cameFromNodeIndex; // Index of the parent node in the pathfinding algorithm
    }
}
