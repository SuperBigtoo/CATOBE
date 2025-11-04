using Unity.Entities;
using Unity.Mathematics;
using UnityEngine;

namespace Assets.Scripts.PathFinding.DOTS_PathFinding
{
    // Path finding components
    public struct PathFindingTag : IComponentData
    {
        // This tag is used to identify entities that are involved in pathfinding.
    }

    public struct PathfindingParams : IComponentData
    {
        public float2 startPosition;
        public float2 endPosition;

        public bool isFindPath;
        public bool isFollowPath;
    }

    public struct PathPositionIndex : IComponentData
    {
        public int Value;
    }

    [InternalBufferCapacity(20)]
    public struct PathPositionBuffer : IBufferElementData
    {
        public float2 Value;
    }

    public class GameObjectPrefab : IComponentData
    {
        public GameObject Value;
    }
}
