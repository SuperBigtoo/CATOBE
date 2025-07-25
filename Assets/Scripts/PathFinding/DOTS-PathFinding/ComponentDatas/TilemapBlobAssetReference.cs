using Unity.Entities;
using Unity.Mathematics;

namespace Assets.Scripts.PathFinding.DOTS_PathFinding
{
    public struct TilemapBlobAssetReference : ICleanupComponentData
    {
        public BlobAssetReference<TilemapCellBounds> blobReference;
    }

    public struct TilemapCellBounds
    {
        public int2 originPosition;
        public int2 size;
        public BlobArray<int> tileArray;
    }
}
