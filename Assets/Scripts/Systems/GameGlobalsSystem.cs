using Assets.Scripts.ComponentDatas;
using Assets.Scripts.PathFinding.DOTS_PathFinding;
using System;
using Unity.Collections;
using Unity.Entities;
using Unity.Mathematics;
using UnityEngine;

namespace Assets.Scripts.Systems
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

        // Default EntityManager
        public static new EntityManager EntityManager { get => World.DefaultGameObjectInjectionWorld.EntityManager; }

        protected override void OnCreate()
        {
            // Create Player Move Direction Singleton
            CreatePlayerMoveDirectionSigleton();
        }

        protected override void OnStartRunning()
        {
            // Create Tilemap Blob Asset Reference Singleton
            CreatingTilemapBlobAssetReference();

            // Initialize Path Result Data Bridge after creating mobs
            PathResultDataBridge.Instance.Initialze();
        }

        protected override void OnUpdate() { }

        protected override void OnStopRunning() { }

        protected override void OnDestroy()
        {
            // Dispose of singleton entities and their resources
            DisposeSingletonEntity<TilemapBlobAssetReference>();
            DisposeSingletonEntity<PlayerMoveDirection>();
            PathResultDataBridge.Instance.Clear();
        }

        private void DisposeSingletonEntity<T>() where T : unmanaged, ICleanupComponentData, IDisposable
        {
            // Dispose of the singleton component's value and remove the singleton component entity
            if (SystemAPI.TryGetSingleton<T>(out T componentData))
            {
                componentData.Dispose();
                EntityManager.RemoveComponent<T>(SystemAPI.GetSingletonEntity<T>());
                //Debug.Log($"{componentData.GetType()} disposed and singleton component removed.");
            }
        }

        // Example of creating a entity with a blob asset reference
        //Entity singletonEntity = EntityManager.CreateEntity(typeof(IntBlobArraySingleton));
        //EntityManager.SetComponentData(singletonEntity, new IntBlobArraySingleton
        //{
        //    blobReference = blobAssetReference
        //});

        private void CreatingTilemapBlobAssetReference()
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

            var tilemapCellBounds = builder.CreateBlobAssetReference<TilemapCellBounds>(Allocator.Persistent);
            builder.Dispose();

            // Create singleton entity with the blob asset reference
            EntityManager.CreateSingleton(new TilemapBlobAssetReference
            {
                Value = tilemapCellBounds
            });

            //Debug.Log($"TilemapBlobAssetReference created. Origin: {root.originPosition}, Size: {root.size.x}x{root.size.y}, Total Nodes: {tileNodes.Length}");
        }

        // Create singleton entity with PlayerMoveDirection component
        private void CreatePlayerMoveDirectionSigleton()
        {
            EntityManager.CreateSingleton(new PlayerMoveDirection
            {
                Value = float2.zero
            });

            //Debug.Log("PlayerMoveDirection singleton created.");
        }
    }
}