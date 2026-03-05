using Assets.Scripts.Services;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Tilemaps;

namespace Assets.Scripts.PathFinding.DOTS_PathFinding
{
    /// <summary>
    /// Provides initialization and configuration for a grid-based tilemap, including node states and grid dimensions,
    /// for use in pathfinding or tile-based systems.
    /// </summary>
    /// <remarks>This class manages the setup of tile nodes and grid size based on the associated Unity
    /// Tilemap and configuration. It exposes properties for accessing the origin position, grid size, and node states,
    /// and provides a singleton instance for global access. The tilemap is initialized either from the scene or with
    /// test data, depending on configuration. This class is intended to be attached to a Unity GameObject and used in
    /// conjunction with pathfinding or grid-based logic.</remarks>
    public class TilemapInitializer : MonoBehaviour
    {
        private const int NODE_BLOCK = AStarDOTSJobSystem.NODE_BLOCK;
        private const int NODE_OPEN = AStarDOTSJobSystem.NODE_OPEN;
        private const int NODE_ALLOWABLE = AStarDOTSJobSystem.NODE_ALLOWABLE;

        [SerializeField] private GridLayout gridLayout;
        [SerializeField] private Tilemap nodeGound;
        [SerializeField] private Tile blockTile;
        [SerializeField] private Tile openTile;
        [SerializeField] private Tile allowableTile;
        [SerializeField] private bool isTestInitialize = false;

        public Vector3 OriginPosition { get; private set; } = new(0, 0, 0);
        public int2 GridSize { get; private set; } = new(5, 5);
        public int[] TileNodes { get; private set; } = {
                NODE_OPEN, NODE_OPEN, NODE_BLOCK, NODE_OPEN, NODE_OPEN,
                NODE_OPEN, NODE_OPEN, NODE_BLOCK, NODE_OPEN, NODE_OPEN,
                NODE_OPEN, NODE_OPEN, NODE_BLOCK, NODE_OPEN, NODE_OPEN,
                NODE_OPEN, NODE_OPEN, NODE_BLOCK, NODE_OPEN, NODE_OPEN,
                NODE_OPEN, NODE_OPEN, NODE_OPEN, NODE_OPEN, NODE_OPEN,
            };

        public static TilemapInitializer Instance { get; private set; }

        void Awake()
        {
            Instance = this;

            if (isTestInitialize)
                TestInitializeTileNodes();
            else
                InitializeTileNodes();

            LoggerManager.Instance.LoggerSystem.Log($"TilemapSingleton Initialized. Origin: {OriginPosition}, Size: {GridSize.x}x{GridSize.y}, Total Nodes: {TileNodes.Length}", this);
        }

        private void InitializeTileNodes()
        {
            GridSize = new int2(nodeGound.cellBounds.size.x, nodeGound.cellBounds.size.y);
            TileNodes = new int[GridSize.x * GridSize.y];

            int index = 0;
            foreach (Vector3Int pos in nodeGound.cellBounds.allPositionsWithin)
            {
                TileBase curTile = nodeGound.GetTile(pos);

                if (curTile == blockTile)
                {
                    TileNodes[index++] = NODE_BLOCK; // Open node
                }
                else if (curTile == openTile)
                {
                    TileNodes[index++] = NODE_OPEN; // Blocked node
                }
                else if (curTile == allowableTile)
                {
                    TileNodes[index++] = NODE_ALLOWABLE; // Allowable node
                }
            }
        }

        private void TestInitializeTileNodes()
        {
            GridSize = new(300, 300);
            TileNodes = new int[GridSize.x * GridSize.y];

            for (int i = 0; i < TileNodes.Length; i++)
            {
                TileNodes[i] = NODE_OPEN; // Initialize all nodes as open
            }
        }
    }
}