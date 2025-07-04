using Assets.Scripts.PathFinding.DOTS_PathFinding;
using Unity.Burst;
using Unity.Collections;
using Unity.Entities;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine;

namespace Assets.Scripts.PathFinding.DOTSPathFinding
{
    public partial struct AStarDOTSJobSystem : ISystem
    {
        private BufferLookup<PathPositionBuffer> _pathPositionBufferLookup;
        private ComponentLookup<PathPositionIndex> _pathPositionIndexLookup;

        private const float _timeInterval = 0.2f; // 1 check per 12 frames at 60 FPS;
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

            var intBlobArraySingleton = SystemAPI.GetSingleton<IntBlobArraySingleton>();
            ref IntBlobArray intBlobArray = ref intBlobArraySingleton.blobReference.Value;
            //int2 gridSize = new(GameGlobalsSystem.gridSize.x, GameGlobalsSystem.gridSize.y);

            foreach ( var(
                pathParams,
                entity)
                in SystemAPI.Query<
                    RefRW<PathfindingParams>>()
                    .WithEntityAccess())
            {             
                // Skip if not finding path
                if (!pathParams.ValueRO.isFindingPath)
                {
                    //Debug.Log("Skip finding path");
                    continue;
                }

                // Start and End are the same, no pathfinding needed
                if (pathParams.ValueRO.startPosition.Equals(pathParams.ValueRO.endPosition))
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

                //Debug.Log($"{entity} Find Path!");
                NativeArray<int> tileIndexArray = CalculateTileIndex(Allocator.TempJob, ref intBlobArray.array);
                DynamicBuffer<PathPositionBuffer> pathPositionBuffer = _pathPositionBufferLookup[entity];

                AStarDOTSJob aStarJob = new()
                {
                    gridSize = intBlobArray.gridSize,
                    tileIndex = tileIndexArray,
                    start = pathParams.ValueRO.startPosition,
                    end = pathParams.ValueRO.endPosition,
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