using Unity.Entities;
using Unity.Burst;
using Unity.Transforms;
using Unity.Physics;
using Unity.Mathematics;
using Assets.Scripts.ComponentDatas;

namespace Assets.Scripts.PathFinding.DOTS_PathFinding
{
    [UpdateInGroup(typeof(LateSimulationSystemGroup))]
    public partial struct PathFollowSystem : ISystem
    {
        private BufferLookup<PathPositionBuffer> _pathPositionBufferLookUp;      

        [BurstCompile]
        public void OnCreate(ref SystemState state)
        {
            _pathPositionBufferLookUp = state.GetBufferLookup<PathPositionBuffer>(true);          
        }

        [BurstCompile]
        public void OnUpdate(ref SystemState state)
        {
            // Update the PathPositionBuffer for the entity
            _pathPositionBufferLookUp.Update(ref state);

            //// Pre-check if there are any entities would like to using PathFollowSystem
            //bool shouldContinue = false;
            //foreach (var
            //    pathParams
            //    in SystemAPI.Query<
            //        RefRW<PathfindingParams>>().WithAny<HostileUnitTag, FriendlyUnitTag>())
            //{
            //    if (pathParams.ValueRO.isFollowPath)
            //    {
            //        shouldContinue = true;
            //        break;
            //    }
            //}

            //if (!shouldContinue) return; // No entities are finding paths, skip the update

            // Follow the path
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
                    RefRW<MoveDirection>,
                    RefRW<MoveSpeed>,
                    RefRW<PhysicsVelocity>>().WithEntityAccess().WithAny<HostileUnitTag, FriendlyUnitTag>())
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
                    pathParams.ValueRW.isFollowPath = false;
                    velocity.ValueRW.Linear = float3.zero;
                    moveDir.ValueRW.Value = float3.zero;
                }
            }
        }
    }
}