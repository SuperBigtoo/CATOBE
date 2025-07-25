using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Tilemaps;

namespace Assets.Scripts.PathFinding.DOTS_PathFinding
{
    public class TilemapSingleton : MonoBehaviour
    {
        public Tilemap nodeGound;
        public Tile nodeTile;

        public static TilemapSingleton Instance { get; private set; }

        private const int NODE_OPEN = GameGlobalsSystem.NODE_OPEN;
        private const int NODE_BLOCK = GameGlobalsSystem.NODE_BLOCK;

        public Vector3Int originPosition = new(0, 0, 0);
        public int2 gridSize = new(5, 5);
        public int[] tileNodes = {
                NODE_OPEN, NODE_OPEN, NODE_BLOCK, NODE_OPEN, NODE_OPEN,
                NODE_OPEN, NODE_OPEN, NODE_BLOCK, NODE_OPEN, NODE_OPEN,
                NODE_OPEN, NODE_OPEN, NODE_BLOCK, NODE_OPEN, NODE_OPEN,
                NODE_OPEN, NODE_OPEN, NODE_BLOCK, NODE_OPEN, NODE_OPEN,
                NODE_OPEN, NODE_OPEN, NODE_OPEN, NODE_OPEN, NODE_OPEN,
            };

        private void Awake()
        {
            Instance = this;

            Debug.Log($"nodeGound.cellBounds.position: {nodeGound.cellBounds.position}");
            Debug.Log($"nodeGound.cellBounds.size: {nodeGound.cellBounds.size}");
            InitializeTileNodes();
        }

        private void InitializeTileNodes()
        {
            //originPosition = nodeGound.cellBounds.position;
            gridSize = new int2(nodeGound.cellBounds.size.x, nodeGound.cellBounds.size.y);
            tileNodes = new int[gridSize.x * gridSize.y];

            int index = 0;
            foreach (Vector3Int pos in nodeGound.cellBounds.allPositionsWithin)
            {
                TileBase curTile = nodeGound.GetTile(pos);

                if (curTile == nodeTile)
                {
                    tileNodes[index++] = NODE_OPEN; // Open node

                    // Get world position of the tile
                    //Vector3 worldPos = nodeGound.CellToWorld(pos);

                    // Offset by half a cell to center it
                    //Vector3 cellSize = nodeGound.layoutGrid.cellSize;
                    //Vector3 centeredPos = worldPos + new Vector3(cellSize.x / 2f, cellSize.y / 2f, 0f);

                    // Instantiate node at centered world position
                    //Node node = Instantiate(nodePrefab, centeredPos, Quaternion.identity);
                    //nodeList.Add(node);
                }
            }
        }
    }
}