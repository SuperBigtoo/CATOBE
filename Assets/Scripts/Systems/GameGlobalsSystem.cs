using Assets.Scripts.PathFinding.DOTS_PathFinding;
using Unity.Collections;
using Unity.Entities;
using Unity.Mathematics;

namespace Assets.Scripts
{
    [UpdateInGroup(typeof(InitializationSystemGroup))]
    public partial class GameGlobalsSystem : SystemBase, ISystemStartStop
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

            EntityManager.CreateSingleton(new TilemapBoundsSingleton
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

        protected override void OnDestroy()
        {
            var tilemapBounds = SystemAPI.GetSingleton<TilemapBoundsSingleton>();

            // Clean up the blob asset reference when the system is destroyed
            if (tilemapBounds.blobReference.IsCreated)
            {
                // Dispose of the blob asset reference and remove the singleton component
                tilemapBounds.blobReference.Dispose();
                EntityManager.RemoveComponent<TilemapBoundsSingleton>(SystemAPI.GetSingletonEntity<TilemapBoundsSingleton>());
                //Debug.Log("Blob asset reference disposed and singleton component removed.");
            }
        }

        public void OnStartRunning(ref SystemState state)
        {
            throw new System.NotImplementedException();
        }

        public void OnStopRunning(ref SystemState state)
        {
            throw new System.NotImplementedException();
        }
    }
}