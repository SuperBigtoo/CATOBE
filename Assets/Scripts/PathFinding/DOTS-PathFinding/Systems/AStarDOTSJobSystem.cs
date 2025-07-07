using Assets.Scripts.PathFinding.DOTS_PathFinding;
using Unity.Burst;
using Unity.Collections;
using Unity.Entities;
using Unity.Jobs;
using Unity.Mathematics;
using Unity.Physics;
using UnityEngine;

namespace Assets.Scripts.PathFinding.DOTS_PathFinding
{
    public partial struct AStarDOTSJobSystem : ISystem
    {
        private BufferLookup<PathPositionBuffer> _pathPositionBufferLookup;
        private ComponentLookup<PathPositionIndex> _pathPositionIndexLookup;

        private const float _timeInterval = 0.2f; // 0.2f: 1 check per 12 frames at 60 FPS;
        private float _timer;

        [BurstCompile]
        void OnCreate(ref SystemState state)
        {
            _pathPositionBufferLookup = state.GetBufferLookup<PathPositionBuffer>();
            _pathPositionIndexLookup = state.GetComponentLookup<PathPositionIndex>();
        }

        [BurstCompile]
        void OnUpdate(ref SystemState state)
        {          
            _timer -= SystemAPI.Time.DeltaTime;
            if (_timer > 0f)
                return;

            _timer = _timeInterval;

            // Update the Lookups for the entity
            _pathPositionBufferLookup.Update(ref state);
            _pathPositionIndexLookup.Update(ref state);

            var intBlobArraySingleton = SystemAPI.GetSingleton<IntBlobArray2DSingleton>();
            ref IntBlobArray2D intBlobArray = ref intBlobArraySingleton.blobReference.Value;
            //int2 gridSize = new(GameGlobalsSystem.gridSize.x, GameGlobalsSystem.gridSize.y);

            foreach ( var(
                pathParams,
                entity)
                in SystemAPI.Query<
                    RefRW<PathfindingParams>>().WithEntityAccess().WithAny<EnemyUnitTag, FriendlyUnitTag>())
            {
                // Skip if not finding path
                if (!pathParams.ValueRO.isFindingPath)
                {
                    //Debug.Log("Skip finding path");
                    continue;
                }

                // Start and End are the same, no pathfinding needed
                var startNodeIndex = GetNearestNodeIndex(pathParams.ValueRO.startPosition, intBlobArray.size);
                var endNodeIndex = GetNearestNodeIndex(pathParams.ValueRO.endPosition, intBlobArray.size);
                //Debug.Log($"startNodeIndex: {startNodeIndex}");
                //Debug.Log($"endNodeIndex: {endNodeIndex}");
                if (startNodeIndex.Equals(endNodeIndex))
                {
                    //Debug.Log("Start and End are the same, no pathfinding needed.");
                    continue;
                }

                // Check if the entity has a PathPositionBuffer
                if (!_pathPositionBufferLookup.HasBuffer(entity))
                {
                    //Debug.Log("entity doesn't has a PathPositionBuffer");
                    continue;
                }

                //Debug.Log($"Find Path!");
                NativeArray<int> tileIndexArray = CalculateTileIndex(Allocator.TempJob, ref intBlobArray.array);
                DynamicBuffer<PathPositionBuffer> pathPositionBuffer = _pathPositionBufferLookup[entity];
                pathPositionBuffer.Clear();

                AStarDOTSJob aStarJob = new()
                {
                    gridSize = intBlobArray.size,
                    tileIndex = tileIndexArray,
                    startPos = pathParams.ValueRO.startPosition,
                    endPos = pathParams.ValueRO.endPosition,
                    entity = entity,
                    pathPositionBuffer = pathPositionBuffer,
                    pathPositionIndexLookup = _pathPositionIndexLookup
                };
                aStarJob.Run();
                tileIndexArray.Dispose();

                // set the component after processing
                pathParams.ValueRW.isFindingPath = false;
            }
        }

        public static int CalculateIndex(int x, int y, int gridWidth)
        {
            // Calculate the index in a 1D array from 2D coordinates
            return x + y * gridWidth;
        }

        public static int GetNearestNodeIndex(float2 currentPos, int2 gridSize)
        {
            float minDistance = float.MaxValue;

            int closestNodeIndex = GameGlobalsSystem.NODE_INVALID;
            for (int y = 0; y < gridSize.y; y++)
            {
                for (int x = 0; x < gridSize.x; x++)
                {
                    float2 nodePos = new(x + GameGlobalsSystem.NODE_TILE_OFFSET, y + GameGlobalsSystem.NODE_TILE_OFFSET);
                    float distance = math.distance(currentPos, nodePos);
                    if (distance < minDistance)
                    {
                        minDistance = distance;
                        closestNodeIndex = CalculateIndex(x, y, gridSize.x);
                    }
                }
            }

            return closestNodeIndex;
        }

        public static int GetNearestNodeIndex(NativeArray<Node> pathNodeArray, float2 currentPos, int2 gridSize)
        {
            float minDistance = float.MaxValue;

            int closestNodeIndex = CalculateIndex((int)currentPos.x, (int)currentPos.y, gridSize.x);
            for (int i = 0; i < pathNodeArray.Length; i++)
            {
                Node node = pathNodeArray[i];
                float2 nodePos = new(node.x, node.y);
                float distance = math.distance(currentPos, nodePos);
                if (distance < minDistance)
                {
                    minDistance = distance;
                    closestNodeIndex = node.index;
                }
            }

            return closestNodeIndex;
        }

        private readonly NativeArray<int> CalculateTileIndex(Allocator allocator, ref BlobArray<int> blobArray)
        {
            NativeArray<int> tileIndex = new(blobArray.Length, allocator);

            for (int i = 0; i < blobArray.Length; i++)
            {
                tileIndex[i] = blobArray[i];
            }

            return tileIndex;
        }
    }
}