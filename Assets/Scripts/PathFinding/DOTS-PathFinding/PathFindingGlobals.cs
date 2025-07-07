using Unity.Mathematics;
using UnityEngine;

namespace Assets.Scripts.PathFinding.DOTS_PathFinding
{
    public class PathFindingGlobals : MonoBehaviour
    {
        public static PathFindingGlobals Instance { get; private set; }

        private const int NODE_OPEN = GameGlobalsSystem.NODE_OPEN;
        private const int NODE_BLOCK = GameGlobalsSystem.NODE_BLOCK;

        public int[] tileNodes = {
                NODE_OPEN, NODE_OPEN, NODE_BLOCK, NODE_OPEN, NODE_OPEN,
                NODE_OPEN, NODE_OPEN, NODE_BLOCK, NODE_OPEN, NODE_OPEN,
                NODE_OPEN, NODE_OPEN, NODE_BLOCK, NODE_OPEN, NODE_OPEN,
                NODE_OPEN, NODE_OPEN, NODE_BLOCK, NODE_OPEN, NODE_OPEN,
                NODE_OPEN, NODE_OPEN, NODE_OPEN, NODE_OPEN, NODE_OPEN,
            };

        public int2 gridSize = new(5, 5); // Example grid size, can be adjusted as needed

        private void Awake()
        {
            Instance = this;

        }
    }
}