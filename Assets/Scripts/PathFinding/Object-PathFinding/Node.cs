using System.Collections.Generic;
using UnityEngine;

namespace Assets.Scripts.PathFinding.ObjectPathFinding
{
    public class Node : MonoBehaviour
    {
        public Node cameFrom;
        public List<Node> neighbors;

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
    public class NodeData
    {        
        public int instanceID;
        public Vector3 position;
        public NodeData cameFrom;

        [System.NonSerialized]
        public List<NodeData> neighbors = new();

        public float gCost;
        public float hCost;
        public float FCost
        {
            get { return gCost + hCost; }
        }
    }
}
