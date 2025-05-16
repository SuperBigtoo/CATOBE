using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

namespace Assets.Scripts.PathFinding
{
    public class NodeGenerator : MonoBehaviour
    {
        public Tilemap nodeGound;
        public Tile nodeTile;

        public Node nodePrefab;
        public List<Node> NodeList { private set; get; }

        public bool canDrawGizmos = true;

        public static NodeGenerator Instance { private set; get; }

        private void Awake()
        {
            Instance = this;
            Initialize();
        }

        private void Initialize()
        {
            NodeList = new List<Node>();
            CreateNodes();
            CreateConnections();
        }

        void CreateNodes()
        {
            foreach (Vector3Int pos in nodeGound.cellBounds.allPositionsWithin)
            {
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
                    NodeList.Add(node);
                }
            }         
        }

        void CreateConnections()
        {
            for (int i = 0; i < NodeList.Count; i++)
            {
                for (int j = i + 1; j < NodeList.Count; j++)
                {
                    if (Vector2.Distance(NodeList[i].transform.position, NodeList[j].transform.position) <= 1.0f)
                    {
                        ConnectNodes(NodeList[i], NodeList[j]);
                        ConnectNodes(NodeList[j], NodeList[i]);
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

        public Node GetCurrentNode(Vector3 position)
        {
            foreach (Node node in NodeList)
            {
                if (Vector2.Distance(node.transform.position, position) < 0.32f)
                    return node;
            }
            return null;
        }
    }
}
