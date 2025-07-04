using Unity.Entities;
using Unity.Burst;
using Unity.Transforms;
using Assets.Scripts.PathFinding.DOTSPathFinding;
using Unity.Mathematics;
using UnityEngine;

namespace Assets.Scripts.PathFinding.DOTS_PathFinding
{
    public partial struct PathFollowSystem : ISystem
    {
        private BufferLookup<PathPositionBuffer> _pathPositionBufferLookUp;      

        [BurstCompile]
        void OnCreate(ref SystemState state)
        {
            _pathPositionBufferLookUp = state.GetBufferLookup<PathPositionBuffer>(true);          
        }

        [BurstCompile]
        void OnUpdate(ref SystemState state)
        {
            // Update the PathPositionBuffer for the entity
            _pathPositionBufferLookUp.Update(ref state);

            foreach ( var(
                pathPositionIndex,
                pathParams,
                localTransform,
                entity)
                in SystemAPI.Query<
                    RefRW<PathPositionIndex>,
                    RefRW<PathfindingParams>,
                    RefRW<LocalTransform>>()
                    .WithEntityAccess())
            {
                if (pathPositionIndex.ValueRO.pathIndex >= 0)
                {
                    DynamicBuffer<PathPositionBuffer> pathPositionBuffer = _pathPositionBufferLookUp[entity];
                    float2 pathPos = pathPositionBuffer[pathPositionIndex.ValueRO.pathIndex].position;
                    float3 targetPos = new(pathPos.x + GameGlobalsSystem.MOVE_TILE_OFFSET, pathPos.y + GameGlobalsSystem.MOVE_TILE_OFFSET, 0);

                    float3 dirVector = targetPos - localTransform.ValueRO.Position;
                    float distance = math.length(dirVector);
                    float3 moveDir = distance > 0.001f ? dirVector / distance : float3.zero;

                    float moveSpeed = 1f;
                    float moveDistance = moveSpeed * SystemAPI.Time.DeltaTime;

                    if (distance <= moveDistance || distance <= 0.001f)
                    {
                        localTransform.ValueRW.Position = targetPos;
                        pathPositionIndex.ValueRW.pathIndex--;

                        if (pathPositionIndex.ValueRO.pathIndex == 0)
                        {
                            pathParams.ValueRW.isReachedEnd = true;
                        }
                    }
                    else
                    {
                        localTransform.ValueRW.Position += moveDir * moveDistance;
                    }                   
                }
            }
        }
    }
}