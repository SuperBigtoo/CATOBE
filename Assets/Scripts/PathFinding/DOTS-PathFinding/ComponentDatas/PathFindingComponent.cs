using Unity.Entities;
using Unity.Mathematics;

namespace Assets.Scripts.PathFinding.DOTS_PathFinding
{
    // Path finding components
    public struct PathfindingParams : IComponentData
    {
        public float2 startPosition;
        public float2 endPosition;

        public bool isFindingPath;
        public bool isReachedEnd;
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
}
