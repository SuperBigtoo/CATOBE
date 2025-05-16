using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Assets.Scripts.PathFinding
{
    public class Node : MonoBehaviour
    {
        public Node cameFrom;
        public List<Node> neighbors;

        //public float gCost;
        //public float hCost;
        //public float FCost
        //{
        //    get { return gCost + hCost; }
        //}

        // Inspector-visible list version of the dictionary
        public List<ReservationEntry> reservationList = new();

        // Runtime dictionary (optional, you can generate this from the list)
        //[HideInInspector]
        //public Dictionary<int, NodeCost> reservations = new();

        public void AddReservation(int reserverId, NodeCost nodeCost)
        {
            //reservations.Add(reserverId, nodeCost);
            reservationList.Add(new ReservationEntry { key = reserverId, nodeCost = nodeCost });
        }

        private void OnDrawGizmos()
        {
            if (neighbors.Count > 0)
            {
                Gizmos.color = Color.blue;

                foreach (Node neighbor in neighbors)
                {
                    Gizmos.DrawLine(transform.position, neighbor.transform.position);
                }
            }
        }
    }

    [System.Serializable]
    public class ReservationEntry
    {
        public int key;
        public NodeCost nodeCost;
    }

    [System.Serializable]
    public class NodeCost
    {
        public float gCost = float.MaxValue;
        public float hCost;
        public float FCost
        {
            get { return gCost + hCost; }
        }
    }
}
