using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

namespace Assets.Scripts.PathFinding.ObjectPathFinding
{
    public class NodeGenerator : MonoBehaviour
    {
        public Tilemap nodeGound;
        public Tile nodeTile;

        public Node nodePrefab;
        public List<Node> nodeList;

        public bool canDrawGizmos = true;

        public static NodeGenerator Instance { private set; get; }

        private void Awake()
        {
            Instance = this;
            Initialize();
        }

        private void Initialize()
        {
            nodeList = new List<Node>();
            CreateNodes();
            CreateConnections();
        }

        void CreateNodes()
        {
            int i = 0;

            foreach (Vector3Int pos in nodeGound.cellBounds.allPositionsWithin)
            {
                i++;

                TileBase curTile = nodeGound.GetTile(pos);

                if (curTile == nodeTile)
                {
                    // Get world position of the tile
                    Vector3 worldPos = nodeGound.CellToWorld(pos);

                    // Offset by half a cell to center it
                    Vector3 cellSize = nodeGound.layoutGrid.cellSize;
                    Vector3 centeredPos = worldPos + new Vector3(cellSize.x / 2f, cellSize.y / 2f, 0f);

                    // Instantiate node at centered world position
                    Node node = Instantiate(nodePrefab, centeredPos, Quaternion.identity);
                    nodeList.Add(node);
                }
            }

            //Debug.Log($"NodeGenerator: {nodeList.Count} nodes created.");
        }

        void CreateConnections()
        {
            for (int i = 0; i < nodeList.Count; i++)
            {
                for (int j = i + 1; j < nodeList.Count; j++)
                {
                    if (Vector2.Distance(nodeList[i].transform.position, nodeList[j].transform.position) <= 1.64f)
                    {
                        ConnectNodes(nodeList[i], nodeList[j]);
                        ConnectNodes(nodeList[j], nodeList[i]);
                    }
                }
            }
        }

        void ConnectNodes(Node from, Node to)
        {
            if (from == to)
                return;

            from.neighbors.Add(to);
        }
    }
}
