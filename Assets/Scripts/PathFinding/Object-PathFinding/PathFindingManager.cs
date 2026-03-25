using System.Collections.Generic;
using UnityEngine;

namespace Assets.Scripts.PathFinding.ObjectPathFinding
{
    [System.Serializable]
    public class PathFindingManager
    {
        public Node curNode;
        public Node targetNode;
        public AStarObjectPathFinding aStarPathFinding;
        public List<NodeData> curPath = new();

        public Node centerNode;
        public List<NodeData> nearbyCenterNodes = new();

        public PathFindingManager(Vector3 position)
        {
            curNode = GetCurrentNode(position);
            aStarPathFinding = new AStarObjectPathFinding();
        }

        // Recommend to use BoxCollider2D.bounds.center or whatever ya use to get the center of the base collider.
        // As it should be more accurate to get the closest node to the foot of the entity.
        public static Node GetCurrentNode(Vector3 position)
        {
            //foreach (Node node in NodeGenerator.Instance.nodeList)
            //{
            //    if (Vector2.Distance(position, node.transform.position) < 0.32f)
            //        return node;
            //}
            //return null;

            Node nearestNode = null;
            float minDistance = float.MaxValue;

            foreach (Node node in AllNodes())
            {
                float distance = Vector2.Distance(position, node.transform.position);
                if (distance < minDistance)
                {
                    minDistance = distance;
                    nearestNode = node;
                }
            }

            return nearestNode;
        }

        public void GeneratePath()
        {
            curPath ??= new();

            //nearbyCenterNodes = CloneNearbyNodes();
            //nearbyCenterNodes = CloneAllNode();
            nearbyCenterNodes = CloneNearbyNodesAtStart();

            if (nearbyCenterNodes.Count == 0)
                return;

            curPath = aStarPathFinding.GeneratePath(
                nearbyCenterNodes,
                curNode,
                aStarPathFinding.FindNearestNode(nearbyCenterNodes, targetNode.transform.position));
        }

        public static Node[] AllNodes()
        {
            return Object.FindObjectsByType<Node>();
        }

        public List<NodeData> CloneAllNode()
        {
            List<NodeData> clonedNodes = new();
            foreach (Node node in AllNodes())
            {
                NodeData clone = new()
                {
                    entityId = node.GetEntityId(),//node.GetInstanceID(),
                    position = node.transform.position,
                };
                clonedNodes.Add(clone);
            }

            CreateConnections(clonedNodes);
            return clonedNodes;
        }

        public List<NodeData> CloneNearbyNodesAtStart()
        {
            List<NodeData> clonedNodes = new();

            if (curNode == null || targetNode == null)
                return clonedNodes;

            float radius = Vector2.Distance(curNode.transform.position, targetNode.transform.position);
            Vector2 centerOfRadius = (curNode.transform.position + targetNode.transform.position) / 2f;

            Queue<Node> open = new();
            HashSet<Node> visited = new();

            open.Enqueue(curNode);
            visited.Add(curNode);

            while (open.Count > 0)
            {
                Node current = open.Dequeue();
                float dist = Vector2.Distance(current.transform.position, centerOfRadius);

                if (dist <= (radius / 2f) + 0.64f)
                {
                    NodeData clone = new()
                    {
                        entityId = current.GetEntityId(),//current.GetInstanceID(),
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

        public List<NodeData> CloneNearbyNodesBetweenCenter()
        {
            List<NodeData> clonedNodes = new();

            if (curNode == null || targetNode == null)
                return clonedNodes;

            float radius = Vector2.Distance(curNode.transform.position, targetNode.transform.position);
            Vector2 centerOfRadius = (curNode.transform.position + targetNode.transform.position) / 2f;
            centerNode = GetCurrentNode(centerOfRadius);

            if (centerNode == null)
                return clonedNodes;

            Queue<Node> open = new();
            HashSet<Node> visited = new();

            open.Enqueue(centerNode);
            visited.Add(centerNode);

            // Checking nodes from center node
            while (open.Count > 0)
            {
                Node current = open.Dequeue();
                float dist = Vector2.Distance(current.transform.position, centerOfRadius);

                if (dist <= (radius / 2f) + 0.64f)
                {
                    NodeData clone = new()
                    {
                        entityId = current.GetEntityId(),//current.GetInstanceID(),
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
                    if (Vector2.Distance(nodes[i].position, nodes[j].position) <= 1.64f)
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
