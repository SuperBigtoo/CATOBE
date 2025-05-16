using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Assets.Scripts.PathFinding
{
    public class AStar : MonoBehaviour
    {
        public List<Node> GeneratePath(int reserverId, Node start, Node end)
        {
            List<Node> openSet = new();

            //foreach (Node n in FindObjectsByType<Node>(FindObjectsSortMode.None))
            //{
            //    //n.gCost = float.MaxValue;

            //    n.AddReservation(reserverId, new NodeCost() { gCost = float.MaxValue });
            //}

            start.AddReservation(reserverId, new NodeCost());
            end.AddReservation(reserverId, new NodeCost());

            var startCost = start.reservationList.FirstOrDefault(x => x.key == reserverId).nodeCost;
            startCost.gCost = 0;
            startCost.hCost = Vector2.Distance(start.transform.position, end.transform.position);

            openSet.Add(start);

            while (openSet.Count > 0)
            {
                int lowestF = default;

                for (int i = 1; i < openSet.Count; i++)
                {
                    var curCost = openSet[i].reservationList.FirstOrDefault(x => x.key == reserverId).nodeCost;
                    var lowestCost = openSet[lowestF].reservationList.FirstOrDefault(x => x.key == reserverId).nodeCost;

                    if (curCost.FCost < lowestCost.FCost)
                    {
                        lowestF = i;
                    }
                }

                Node curNode = openSet[lowestF];
                openSet.Remove(curNode);

                if (curNode == end)
                {
                    List<Node> path = new List<Node>();

                    path.Insert(0, end);

                    while (curNode != start)
                    {
                        curNode = curNode.cameFrom;
                        path.Add(curNode);
                    }

                    path.Reverse();
                    return path;
                }

                foreach (Node connectedNode in curNode.neighbors)
                {
                    var curCost = curNode.reservationList.FirstOrDefault(x => x.key == reserverId).nodeCost;                   

                    float heldgCost = curCost.gCost + Vector2.Distance(curNode.transform.position, connectedNode.transform.position);

                    if (!connectedNode.reservationList.Any(x => x.key == reserverId))
                        connectedNode.AddReservation(reserverId, new NodeCost());             

                    var connectedNodeCost = connectedNode.reservationList.FirstOrDefault(x => x.key == reserverId).nodeCost;

                    if (heldgCost < connectedNodeCost.gCost)
                    {
                        connectedNode.cameFrom = curNode;
                        connectedNodeCost.gCost = heldgCost;
                        connectedNodeCost.hCost = Vector2.Distance(connectedNode.transform.position, end.transform.position);

                        if (!openSet.Contains(connectedNode))
                        {
                            openSet.Add(connectedNode);
                        }
                    }
                }
            }

            return null;
        }

        public Node FindNearestNode(Vector2 pos)
        {
            Node foundNode = null;
            float minDistance = float.MaxValue;

            foreach (Node node in FindObjectsByType<Node>(FindObjectsSortMode.None))
            {
                float currentDistance = Vector2.Distance(pos, node.transform.position);

                if (currentDistance < minDistance)
                {
                    minDistance = currentDistance;
                    foundNode = node;
                }
            }

            return foundNode;
        }

        public Node FindFurthestNode(Vector2 pos)
        {
            Node foundNode = null;
            float maxDistance = default;

            foreach (Node node in FindObjectsByType<Node>(FindObjectsSortMode.None))
            {
                float currentDistance = Vector2.Distance(pos, node.transform.position);
                if (currentDistance > maxDistance)
                {
                    maxDistance = currentDistance;
                    foundNode = node;
                }
            }

            return foundNode;
        }

        public Node[] AllNodes()
        {
            return FindObjectsByType<Node>(FindObjectsSortMode.None);
        }

        public void ClearReserveredPath(int reserverId)
        {
            foreach (Node node in AllNodes())
            {
                node.reservationList.RemoveAll(x => x.key == reserverId);
            }
        }
    }
}
