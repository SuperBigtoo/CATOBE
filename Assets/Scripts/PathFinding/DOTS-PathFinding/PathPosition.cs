using Unity.Entities;
using Unity.Mathematics;

namespace Assets.Scripts.PathFinding.DOTS_PathFinding
{
    [InternalBufferCapacity(20)]
    public struct PathPosition : IBufferElementData
    {
        public float2 position;
    }
}
