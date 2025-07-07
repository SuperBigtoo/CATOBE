using Unity.Entities;
using Unity.Mathematics;

namespace Assets.Scripts.PathFinding.DOTS_PathFinding
{
    public struct IntBlobArray2DSingleton : IComponentData
    {
        public BlobAssetReference<IntBlobArray2D> blobReference;
    }

    public struct IntBlobArray2D
    {
        public int2 size;
        public BlobArray<int> array;
    }
}
