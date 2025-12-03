using Assets.Scripts.Systems;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Tilemaps;

namespace Assets.Scripts.PathFinding.DOTS_PathFinding
{
    public class TilemapSingleton : MonoBehaviour
    {
        private const int NODE_OPEN = AStarDOTSJobSystem.NODE_OPEN;
        private const int NODE_BLOCK = AStarDOTSJobSystem.NODE_BLOCK;

        [SerializeField] private GridLayout gridLayout;
        [SerializeField] private Tilemap nodeGound;
        [SerializeField] private Tile openTile;
        [SerializeField] private Tile blockTile;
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

        public static TilemapSingleton Instance { get; private set; }

        void Awake()
        {
            Instance = this;

            if (isTestInitialize)
            {
                TestInitializeTileNodes();
            }
            else
            {
                InitializeTileNodes();
            }

            //Debug.Log($"TilemapSingleton Initialized. Origin: {OriginPosition}, Size: {GridSize.x}x{GridSize.y}, Total Nodes: {TileNodes.Length}");
        }

        private void InitializeTileNodes()
        {
            GridSize = new int2(nodeGound.cellBounds.size.x, nodeGound.cellBounds.size.y);
            TileNodes = new int[GridSize.x * GridSize.y];

            int index = 0;
            foreach (Vector3Int pos in nodeGound.cellBounds.allPositionsWithin)
            {
                TileBase curTile = nodeGound.GetTile(pos);

                if (curTile == openTile)
                {
                    TileNodes[index++] = NODE_OPEN; // Open node

                    // Get world position of the tile
                    //Vector3 worldPos = nodeGound.CellToWorld(pos);

                    // Offset by half a cell to center it
                    //Vector3 cellSize = nodeGound.layoutGrid.cellSize;
                    //Vector3 centeredPos = worldPos + new Vector3(cellSize.x / 2f, cellSize.y / 2f, 0f);

                    // Instantiate node at centered world position
                    //Node node = Instantiate(nodePrefab, centeredPos, Quaternion.identity);
                    //nodeList.Add(node);
                }
                else if (curTile == blockTile)
                {
                    TileNodes[index++] = NODE_BLOCK; // Blocked node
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