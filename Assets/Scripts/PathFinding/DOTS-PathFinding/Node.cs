namespace Assets.Scripts.PathFinding.DOTS_PathFinding
{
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
