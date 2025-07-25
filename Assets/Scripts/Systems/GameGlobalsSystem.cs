using Assets.Scripts.PathFinding.DOTS_PathFinding;
using Unity.Collections;
using Unity.Entities;
using Unity.Mathematics;
using UnityEngine;

namespace Assets.Scripts
{
    [UpdateInGroup(typeof(InitializationSystemGroup))]
    public partial class GameGlobalsSystem : SystemBase
    {
        // AStar Pathfinding Constants
        public const int NODE_OPEN = 1; // Represents an open node in the grid
        public const int NODE_BLOCK = 0; // Represents a block in the grid
        public const int NODE_INVALID = int.MaxValue; // Represents the start node in the grid
        public const float MOVE_STRAIGHT_COST = 10f; // Cost for horizontal movement
        public const float MOVE_DIAGONAL_COST = 14f; // Cost for vertical movement
        public const float NODE_TILE_OFFSET = 0.5f; // Move Tile Offset
        public const int PATH_POSITION_INDEX_OFFSET = 1; // Offset for Path Position Index
        public const int PATH_POSITION_INDEX_INVALID = -1; // Invalid Path Position Index

        protected override void OnCreate() { }

        protected override void OnStartRunning()
        {
            var tilemapSingleton = TilemapSingleton.Instance;
            var originPosition = tilemapSingleton.originPosition;
            var gridSize = tilemapSingleton.gridSize;
            var tileNodes = tilemapSingleton.tileNodes;         

            // Create initial blob
            var builder = new BlobBuilder(Allocator.Temp);
            ref var root = ref builder.ConstructRoot<TilemapCellBounds>();
            var arrayBuilder = builder.Allocate(ref root.tileArray, tileNodes.Length);

            // Fill the blob array with tile nodes
            root.originPosition = new int2(originPosition.x, originPosition.y);
            root.size = gridSize;
            for (int i = 0; i < tileNodes.Length; i++)
            {
                arrayBuilder[i] = tileNodes[i];
            }         

            var blobAssetReference = builder.CreateBlobAssetReference<TilemapCellBounds>(Allocator.Persistent);
            builder.Dispose();

            EntityManager.CreateSingleton(new TilemapBlobAssetReference
            {
                blobReference = blobAssetReference
            });

            //Entity singletonEntity = EntityManager.CreateEntity(typeof(IntBlobArraySingleton));
            //EntityManager.SetComponentData(singletonEntity, new IntBlobArraySingleton
            //{
            //    blobReference = blobAssetReference
            //});
        }

        protected override void OnUpdate() { }

        protected override void OnStopRunning()
        {
            SystemAPI.TryGetSingleton(out TilemapBlobAssetReference tilemapBounds);

            // Clean up the blob asset reference when the system is destroyed
            if (tilemapBounds.blobReference.IsCreated)
            {
                // Dispose of the blob asset reference and remove the singleton component
                tilemapBounds.blobReference.Dispose();
                EntityManager.RemoveComponent<TilemapBlobAssetReference>(SystemAPI.GetSingletonEntity<TilemapBlobAssetReference>());
                //Debug.Log("Blob asset reference disposed and singleton component removed.");
            }
        }

        protected override void OnDestroy() { }
    }
}