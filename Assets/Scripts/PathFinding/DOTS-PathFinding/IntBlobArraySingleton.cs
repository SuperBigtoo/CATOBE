using Unity.Entities;
using Unity.Mathematics;

namespace Assets.Scripts.PathFinding.DOTS_PathFinding
{
    public struct IntBlobArraySingleton : IComponentData
    {
        public BlobAssetReference<IntBlobArray> blobReference;
    }

    public struct IntBlobArray
    {
        public int2 gridSize;
        public BlobArray<int> array;
    }
}
