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
        public const int NODE_INDEX_INVALID = int.MaxValue; // Represents the start node in the grid
        public const float MOVE_STRAIGHT_COST = 10f; // Cost for horizontal movement
        public const float MOVE_DIAGONAL_COST = 14f; // Cost for vertical movement
        public const float NODE_TILE_OFFSET = 0.5f; // Move Tile Offset
        public const int PATH_POSITION_INDEX_OFFSET = 1; // Offset for Path Position Index
        public const int PATH_POSITION_INDEX_INVALID = -1; // Invalid Path Position Index

        protected override void OnCreate() { }

        protected override void OnStartRunning()
        {
            var tilemapSingleton = TilemapSingleton.Instance;
            var originPosition = tilemapSingleton.OriginPosition;
            var gridSize = tilemapSingleton.GridSize;
            var tileNodes = tilemapSingleton.TileNodes;         

            // Create initial blob
            var builder = new BlobBuilder(Allocator.Temp);
            ref var root = ref builder.ConstructRoot<TilemapCellBounds>();
            var tileTypeArrayBuilder = builder.Allocate(ref root.tileTypeArray, tileNodes.Length);
            var tileNodeArrayBuilder = builder.Allocate(ref root.tileNodeArray, tileNodes.Length);

            root.originPosition = new int2((int)originPosition.x, (int)originPosition.y);
            root.size = gridSize;

            // Fill the blob arrays with tile data
            for (int i = 0; i < tileNodes.Length; i++)
            {
                tileTypeArrayBuilder[i] = tileNodes[i];
            }

            // Initialize the tileNodeArrayBuilder with Node data
            InitializeTileNodes(tileNodeArrayBuilder, tileTypeArrayBuilder, gridSize);

            var tilemapCellBounds = builder.CreateBlobAssetReference<TilemapCellBounds>(Allocator.Persistent);
            builder.Dispose();

            EntityManager.CreateSingleton(new TilemapBlobAssetReference
            {
                tilemapCellBounds = tilemapCellBounds
            });

            //Entity singletonEntity = EntityManager.CreateEntity(typeof(IntBlobArraySingleton));
            //EntityManager.SetComponentData(singletonEntity, new IntBlobArraySingleton
            //{
            //    blobReference = blobAssetReference
            //});

            Debug.Log($"TilemapBlobAssetReference created. Origin: {root.originPosition}, Size: {root.size.x}x{root.size.y}, Total Nodes: {tileNodes.Length}");
        }

        private void InitializeTileNodes(BlobBuilderArray<Node> tileNodeArrayBuilder, BlobBuilderArray<int> tileTypeArrayBuilder, int2 gridSize)
        {
            for (int y = 0; y < gridSize.y; y++)
            {
                for (int x = 0; x < gridSize.x; x++)
                {
                    Node pathNode = new()
                    {
                        x = x + NODE_TILE_OFFSET,
                        y = y + NODE_TILE_OFFSET,
                        cameFromNodeIndex = NODE_INDEX_INVALID,
                        index = AStarDOTSJobSystem.CalculateIndex(x, y, gridSize.x)
                    };
                    pathNode.type = tileTypeArrayBuilder[pathNode.index];
                    pathNode.gCost = float.MaxValue;

                    tileNodeArrayBuilder[pathNode.index] = pathNode;
                }
            }
        }

        protected override void OnUpdate() { }

        protected override void OnStopRunning()
        {
            SystemAPI.TryGetSingleton(out TilemapBlobAssetReference tilemapBounds);

            // Clean up the blob asset reference when the system is destroyed
            if (tilemapBounds.tilemapCellBounds.IsCreated)
            {
                // Dispose of the blob asset reference and remove the singleton component
                tilemapBounds.tilemapCellBounds.Dispose();
                EntityManager.RemoveComponent<TilemapBlobAssetReference>(SystemAPI.GetSingletonEntity<TilemapBlobAssetReference>());
                //Debug.Log("Blob asset reference disposed and singleton component removed.");
            }
        }

        protected override void OnDestroy() { }
    }
}