using System;
using Unity.Entities;
using Unity.Mathematics;

namespace Assets.Scripts.PathFinding.DOTS_PathFinding
{
    public struct TilemapBlobAssetReference : ICleanupComponentData, IDisposable
    {
        public BlobAssetReference<TilemapCellBounds> Value;

        public void Dispose()
        {
            Value.Dispose();
        }
    }

    public struct TilemapCellBounds
    {
        public int2 originPosition;
        public int2 size;
        public BlobArray<int> tileTypeArray;
        public BlobArray<Node> tileNodeArray;
    }
}
