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
    public class TilemapInitiator : MonoBehaviour
    {
        private const int NODE_BLOCK = AStarDOTSJobSystem.NODE_BLOCK;
        private const int NODE_OPEN = AStarDOTSJobSystem.NODE_OPEN;
        private const int NODE_ALLOWABLE = AStarDOTSJobSystem.NODE_ALLOWABLE;

        [SerializeField] private GridLayout _gridLayout;
        [SerializeField] private Tilemap _nodeGound;
        [SerializeField] private Tile _blockTile;
        [SerializeField] private Tile _openTile;
        [SerializeField] private Tile _allowableTile;

        public Vector3 OriginPosition { get; private set; } = new(0, 0, 0);
        public int2 GridSize { get; private set; } = new(5, 5);    // Default test data for a 5x5 grid (25 nodes)
        public int[] TileNodes { get; private set; } = {
                NODE_OPEN, NODE_OPEN, NODE_BLOCK, NODE_OPEN, NODE_OPEN,
                NODE_OPEN, NODE_OPEN, NODE_BLOCK, NODE_OPEN, NODE_OPEN,
                NODE_OPEN, NODE_OPEN, NODE_BLOCK, NODE_OPEN, NODE_OPEN,
                NODE_OPEN, NODE_OPEN, NODE_BLOCK, NODE_OPEN, NODE_OPEN,
                NODE_OPEN, NODE_OPEN, NODE_OPEN, NODE_OPEN, NODE_OPEN,
            };

        public static TilemapInitiator Instance { get; private set; }

        void Awake()
        {
            Instance = this;
        }

        public void Initialize(bool isInitializeTestTileNode)
        {
            _gridLayout = GameObject.FindWithTag("GridBase").GetComponent<GridLayout>();
            _nodeGound = GameObject.FindWithTag("TilemapNode").GetComponent<Tilemap>();

            if (_gridLayout == null)
            {
                Debug.LogError("GridLayout component not found on GameObject with tag 'GridBase'. Please ensure it is set up correctly.");
            }

            if (_nodeGound == null)
            {
                Debug.LogError("Tilemap component not found on GameObject with tag 'TilemapNode'. Please ensure it is set up correctly.");
            }

            if (_blockTile == null)
            {
                Debug.LogError("_blockTile is not assigned in the TilemapInitiator inspector.");
            }

            if (_openTile == null)
            {
                Debug.LogError("_openTile is not assigned in the TilemapInitiator inspector.");
            }

            if (_allowableTile == null)
            {
                Debug.LogError("_allowableTile is not assigned in the TilemapInitiator inspector.");
            }

            if (isInitializeTestTileNode)
                TestInitializeTileNodes();
            else
                InitializeTileNodes();

            LoggerManager.Instance.LoggerSystem.Log(
                $"TilemapSingleton Initialized. Origin: {OriginPosition}, Size: {GridSize.x}x{GridSize.y}, Total Nodes: {TileNodes.Length}", this);
        }

        private void InitializeTileNodes()
        {
            GridSize = new int2(_nodeGound.cellBounds.size.x, _nodeGound.cellBounds.size.y);
            TileNodes = new int[GridSize.x * GridSize.y];

            int index = 0;
            foreach (Vector3Int pos in _nodeGound.cellBounds.allPositionsWithin)
            {
                TileBase curTile = _nodeGound.GetTile(pos);

                if (curTile == _blockTile)
                {
                    TileNodes[index++] = NODE_BLOCK; // Open node
                }
                else if (curTile == _openTile)
                {
                    TileNodes[index++] = NODE_OPEN; // Blocked node
                }
                else if (curTile == _allowableTile)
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