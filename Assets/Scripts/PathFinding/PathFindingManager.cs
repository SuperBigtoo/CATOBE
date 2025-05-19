using System.Collections.Generic;
using UnityEngine;

namespace Assets.Scripts.PathFinding
{
    [System.Serializable]
    public class PathFindingManager
    {
        public Node curNode;
        public Node targetNode;      
        public AStar aStarPathFinding;
        public List<NodeData> curPath = new();

        public Node centerNode;
        public List<NodeData> nearbyCenterNodes = new();

        public PathFindingManager(Vector3 position)
        {
            curNode = GetCurrentNode(position);
            aStarPathFinding = new AStar();
        }

        // Recommend to use BoxCollider2D.bounds.center or whatever ya use to get the center of the base collider.
        // As it should be more accurate to get the closest node to the foot of the entity.
        public static Node GetCurrentNode(Vector3 position)
        {
            foreach (Node node in NodeGenerator.Instance.nodeList)
            {
                if (Vector2.Distance(node.transform.position, position) <= 0.48f)
                    return node;
            }
            return null;
        }

        public void GeneratePath()
        {
            curPath ??= new();

            nearbyCenterNodes = CloneNearbyNodes();

            curPath = aStarPathFinding.GeneratePath(
                nearbyCenterNodes,
                curNode,
                aStarPathFinding.FindNearestNode(nearbyCenterNodes, targetNode.transform.position));          
        }

        public Node[] AllNodes()
        {
            return Object.FindObjectsByType<Node>(FindObjectsSortMode.None);
        }

        public List<NodeData> CloneNearbyNodes()
        {
            List<NodeData> clonedNodes = new();

            if (curNode == null || targetNode == null)
                return clonedNodes;

            float radius = Vector2.Distance(curNode.transform.position, targetNode.transform.position);
            Vector2 centerOfRadius = (curNode.transform.position + targetNode.transform.position) / 2f;
            centerNode = GetCurrentNode(centerOfRadius);

            // Checking nodes from center node
            Queue<Node> open = new();
            HashSet<Node> visited = new();;

            open.Enqueue(centerNode);
            visited.Add(centerNode);

            while (open.Count > 0)
            {
                Node current = open.Dequeue();
                float dist = Vector2.Distance(current.transform.position, centerOfRadius);

                if (dist <= (radius / 2f) + 1f)
                {
                    NodeData clone = new()
                    {
                        instanceID = current.GetInstanceID(),
                        position = current.transform.position,
                    };

                    clonedNodes.Add(clone);

                    foreach (var neighbor in current.neighbors)
                    {
                        if (!visited.Contains(neighbor))
                        {
                            visited.Add(neighbor);
                            open.Enqueue(neighbor);
                        }
                    }
                }
            }

            CreateConnections(clonedNodes);

            return clonedNodes;
        }

        void CreateConnections(List<NodeData> nodes)
        {
            for (int i = 0; i < nodes.Count; i++)
            {
                for (int j = i + 1; j < nodes.Count; j++)
                {
                    if (Vector2.Distance(nodes[i].position, nodes[j].position) <= 1.0f)
                    {
                        ConnectNodes(nodes[i], nodes[j]);
                        ConnectNodes(nodes[j], nodes[i]);
                    }
                }
            }
        }

        void ConnectNodes(NodeData from, NodeData to)
        {
            if (from == to)
                return;

            from.neighbors.Add(to);
        }
    }
}
