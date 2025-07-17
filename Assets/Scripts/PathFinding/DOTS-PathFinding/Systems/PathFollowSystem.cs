using Assets.Scripts.ComponentDatas;
using Unity.Burst;
using Unity.Collections;
using Unity.Entities;
using Unity.Mathematics;
using Unity.Physics;
using Unity.Transforms;

namespace Assets.Scripts.PathFinding.DOTS_PathFinding
{
    [UpdateAfter(typeof(CharacterMoveOrderSystem))]
    [UpdateAfter(typeof(AStarDOTSJobSystem))]
    public partial struct PathFollowSystem : ISystem
    {    
        public void OnCreate(ref SystemState state)
        {
            // Initialize the system
            state.RequireForUpdate<PathFindingTag>();
        }

        [BurstCompile]
        public void OnUpdate(ref SystemState state)
        {
            //var ecb = new EntityCommandBuffer(Allocator.Temp);

            //// Follow the path
            //foreach ( var(
            //    localTransform,
            //    pathIndex,
            //    pathParams,
            //    moveDir,
            //    moveSpeed,
            //    velocity,
            //    pathPositionBuffer,
            //    entity)
            //    in SystemAPI.Query<
            //        RefRW<LocalTransform>,
            //        RefRW<PathPositionIndex>,
            //        RefRW<PathfindingParams>,
            //        RefRW<MoveDirection>,
            //        RefRW<MoveSpeed>,
            //        RefRW<PhysicsVelocity>,
            //        DynamicBuffer<PathPositionBuffer>>().WithEntityAccess().WithAll<PathFindingTag>())
            //{
            //    if (pathIndex.ValueRO.Value > GameGlobalsSystem.PATH_POSITION_INDEX_INVALID)
            //    {
            //        velocity.ValueRW.Linear = float3.zero;
            //        pathParams.ValueRW.startPosition = new float2(localTransform.ValueRO.Position.x, localTransform.ValueRO.Position.y);

            //        float2 pathPos = pathPositionBuffer[pathIndex.ValueRO.Value].Value;
            //        float3 targetPos = new(pathPos.x, pathPos.y, 0);
            //        float3 targetDir = targetPos - localTransform.ValueRO.Position;
            //        targetDir = math.normalize(targetDir);

            //        moveDir.ValueRW.Value = targetDir;

            //        if (math.distance(localTransform.ValueRO.Position, targetPos) <= 0.001f)
            //        {                                         
            //            pathIndex.ValueRW.Value--;

            //            if (pathIndex.ValueRO.Value <= GameGlobalsSystem.PATH_POSITION_INDEX_INVALID)
            //            {
            //                // If the path is finished, remove the PathFindingTag
            //                pathParams.ValueRW.isFollowPath = false;
            //                velocity.ValueRW.Linear = float3.zero;
            //                moveDir.ValueRW.Value = float3.zero;
            //                ecb.RemoveComponent<PathFindingTag>(entity);
            //                continue;
            //            }
            //        }
            //        else
            //        {
            //            velocity.ValueRW.Linear = moveDir.ValueRO.Value * moveSpeed.ValueRO.Value;
            //        }
            //    }              
            //}

            //ecb.Playback(state.EntityManager);
            //ecb.Dispose();

            var ecbSingleton = SystemAPI.GetSingleton<EndSimulationEntityCommandBufferSystem.Singleton>();
            var ecb = ecbSingleton.CreateCommandBuffer(state.WorldUnmanaged).AsParallelWriter();

            PathFollowMoverJob pathFollowMoverJob = new()
            {
                ecb = ecb
            };
            pathFollowMoverJob.ScheduleParallel();
        }
    }

    [BurstCompile]
    public partial struct PathFollowMoverJob : IJobEntity
    {
        public EntityCommandBuffer.ParallelWriter ecb;
       
        public void Execute(
            Entity entity,
            ref LocalTransform localTransform,
            ref PathPositionIndex pathIndex,
            ref PathfindingParams pathParams,
            ref MoveDirection moveDir,
            ref MoveSpeed moveSpeed,
            ref PhysicsVelocity velocity,
            DynamicBuffer<PathPositionBuffer> pathPositionBuffer,
            [EntityIndexInQuery] int entityInQueryIndex, in PathFindingTag tag)
        {
            if (pathIndex.Value > GameGlobalsSystem.PATH_POSITION_INDEX_INVALID)
            {
                velocity.Linear = float3.zero;
                pathParams.startPosition = new float2(localTransform.Position.x, localTransform.Position.y);

                float2 pathPos = pathPositionBuffer[pathIndex.Value].Value;
                float3 targetPos = new(pathPos.x, pathPos.y, 0);
                float3 targetDir = targetPos - localTransform.Position;
                targetDir = math.normalize(targetDir);

                moveDir.Value = targetDir;

                if (math.distance(localTransform.Position, targetPos) <= 0.001f)
                {
                    pathIndex.Value--;
                    if (pathIndex.Value <= GameGlobalsSystem.PATH_POSITION_INDEX_INVALID)
                    {
                        // If the path is finished, remove the PathFindingTag
                        pathParams.isFollowPath = false;
                        velocity.Linear = float3.zero;
                        moveDir.Value = float3.zero;
                        ecb.RemoveComponent<PathFindingTag>(entityInQueryIndex, entity);
                    }
                }
                else
                {
                    velocity.Linear = moveDir.Value * moveSpeed.Value;
                }
            }
        }
    }
}