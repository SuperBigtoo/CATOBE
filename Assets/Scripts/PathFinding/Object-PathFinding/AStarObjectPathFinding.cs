using System.Collections.Generic;
using UnityEngine;

namespace Assets.Scripts.PathFinding.ObjectPathFinding
{
    public class AStarObjectPathFinding
    {
        public List<NodeData> GeneratePath(List<NodeData> nodes, Node start, Node end)
        {
            if (start == end)
                return nodes;

            NodeData newStart = null, newEnd = null;

            foreach (NodeData node in nodes)
            {
                node.gCost = float.MaxValue;

                if (node.instanceID.Equals(start.GetInstanceID()))
                {
                    newStart = node;
                }
                else if (node.instanceID.Equals(end.GetInstanceID()))
                {
                    newEnd = node;
                }
            }

            // If start or end NodeData wasn't found, return !!
            if (newStart == null || newEnd == null)
                return nodes;

            List<NodeData> openSet = new();

            newStart.gCost = 0;
            newStart.hCost = Vector2.Distance(newStart.position, newEnd.position);
            openSet.Add(newStart);

            while (openSet.Count > 0)
            {
                int lowestF = default;

                for (int i = 1; i < openSet.Count; i++)
                {
                    if (openSet[i].FCost < openSet[lowestF].FCost)
                        lowestF = i;
                }

                NodeData curNode = openSet[lowestF];
                openSet.Remove(curNode);

                if (curNode == newEnd)
                {
                    List<NodeData> path = new();

                    path.Insert(0, newEnd);

                    while (curNode != newStart)
                    {
                        curNode = curNode.cameFrom;
                        path.Add(curNode);
                    }

                    path.Reverse();
                    return path;
                }

                foreach (NodeData connectedNode in curNode.neighbors)
                {                  
                    float heldgCost = curNode.gCost + Vector2.Distance(curNode.position, connectedNode.position);

                    if (heldgCost < connectedNode.gCost)
                    {
                        connectedNode.cameFrom = curNode;
                        connectedNode.gCost = heldgCost;
                        connectedNode.hCost = Vector2.Distance(connectedNode.position, newEnd.position);

                        if (!openSet.Contains(connectedNode))
                            openSet.Add(connectedNode);
                    }
                }
            }

            return null;
        }

        public Node FindNearestNode(List<NodeData> nodes, Vector2 pos)
        {
            Node foundNode = null;
            float minDistance = float.MaxValue;

            foreach (NodeData node in nodes)
            {
                float currentDistance = Vector2.Distance(pos, node.position);

                if (currentDistance < minDistance)
                {
                    minDistance = currentDistance;
                    foundNode = PathFindingManager.GetCurrentNode(node.position);
                }
            }

            return foundNode;
        }

        public Node FindFurthestNode(List<NodeData> nodes, Vector2 pos)
        {
            Node foundNode = null;
            float maxDistance = default;

            foreach (NodeData node in nodes )
            {
                float currentDistance = Vector2.Distance(pos, node.position);
                if (currentDistance > maxDistance)
                {
                    maxDistance = currentDistance;
                    foundNode = PathFindingManager.GetCurrentNode(node.position);
                }
            }

            return foundNode;
        }      
    }
}
