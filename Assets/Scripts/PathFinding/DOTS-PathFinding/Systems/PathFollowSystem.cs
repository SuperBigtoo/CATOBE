using Assets.Scripts.PathFinding.DOTS_PathFinding;
using Unity.Entities;
using Unity.Burst;
using Unity.Transforms;
using Unity.Physics;
using Unity.Mathematics;
using UnityEngine;

namespace Assets.Scripts.PathFinding.DOTS_PathFinding
{
    [UpdateInGroup(typeof(LateSimulationSystemGroup))]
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
                localTransform,
                pathIndex,
                pathParams,
                moveDir,
                moveSpeed,
                velocity,
                entity)
                in SystemAPI.Query<
                    RefRW<LocalTransform>,
                    RefRW<PathPositionIndex>,
                    RefRW<PathfindingParams>,
                    RefRW<CharacterMoveDirection>,
                    RefRW<CharacterMoveSpeed>,
                    RefRW<PhysicsVelocity>>().WithEntityAccess().WithAny<EnemyUnitTag, FriendlyUnitTag>())
            {
                if (pathIndex.ValueRO.Value >= 0)
                {
                    velocity.ValueRW.Linear = float3.zero;
                    pathParams.ValueRW.startPosition = new float2(localTransform.ValueRO.Position.x, localTransform.ValueRO.Position.y);

                    DynamicBuffer<PathPositionBuffer> pathPositionBuffer = _pathPositionBufferLookUp[entity];
                    float2 pathPos = pathPositionBuffer[pathIndex.ValueRO.Value].Value;
                    float3 targetPos = new(pathPos.x, pathPos.y, 0);
                    float3 targetDir = targetPos - localTransform.ValueRO.Position;
                    targetDir = math.normalizesafe(targetDir);

                    moveDir.ValueRW.Value = targetDir;

                    if (math.distance(localTransform.ValueRO.Position, targetPos) <= 0.1f)
                    {                                         
                        pathIndex.ValueRW.Value--;
                    }
                    else
                    {
                        velocity.ValueRW.Linear = moveDir.ValueRO.Value * moveSpeed.ValueRO.Value;
                    }
                }
                else
                {
                    pathParams.ValueRW.isReachedEnd = true;
                    velocity.ValueRW.Linear = float3.zero;
                }
            }
        }
    }
}