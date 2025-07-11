using Assets.Scripts.PathFinding.DOTS_PathFinding;
using Unity.Collections;
using Unity.Entities;
using Unity.Mathematics;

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

        public int[] tileNodes = {
                NODE_OPEN, NODE_OPEN, NODE_BLOCK, NODE_OPEN, NODE_OPEN,
                NODE_OPEN, NODE_OPEN, NODE_BLOCK, NODE_OPEN, NODE_OPEN,
                NODE_OPEN, NODE_OPEN, NODE_BLOCK, NODE_OPEN, NODE_OPEN,
                NODE_OPEN, NODE_OPEN, NODE_BLOCK, NODE_OPEN, NODE_OPEN,
                NODE_OPEN, NODE_OPEN, NODE_OPEN, NODE_OPEN, NODE_OPEN,
            };

        public int2 gridSize = new(5, 5); // Example grid size, can be adjusted as needed

        protected override void OnCreate()
        {
            RequireForUpdate<TilemapBoundsSingleton>();

            // Create initial blob
            var builder = new BlobBuilder(Allocator.Temp);
            ref var root = ref builder.ConstructRoot<FlatArray2D>();
            var arrayBuilder = builder.Allocate(ref root.array, tileNodes.Length);

            for (int i = 0; i < tileNodes.Length; i++)
            {
                arrayBuilder[i] = tileNodes[i];
            }
            root.size = gridSize;

            var blobAssetReference = builder.CreateBlobAssetReference<FlatArray2D>(Allocator.Persistent);
            builder.Dispose();

            var entity = EntityManager.CreateSingleton<TilemapBoundsSingleton>(new TilemapBoundsSingleton
            {
                blobReference = blobAssetReference
            });

            //Entity singletonEntity = EntityManager.CreateEntity(typeof(IntBlobArraySingleton));
            //EntityManager.SetComponentData(singletonEntity, new IntBlobArraySingleton
            //{
            //    blobReference = blobAssetReference
            //});
        }

        protected override void OnUpdate() {    }

        public void FlatingTileIndex()
        {
            for (int i = 0; i < tileNodes.Length; i++)
            {
                tileNodes[i] = 1;
            }
        }
    }
}