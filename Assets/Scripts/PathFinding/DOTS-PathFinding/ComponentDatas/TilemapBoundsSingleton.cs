using Unity.Entities;
using Unity.Mathematics;

namespace Assets.Scripts.PathFinding.DOTS_PathFinding
{
    public struct TilemapBoundsSingleton : ICleanupComponentData
    {
        public BlobAssetReference<FlatArray2D> blobReference;
    }

    public struct FlatArray2D
    {
        public int2 size;
        public BlobArray<int> array;
    }
}
