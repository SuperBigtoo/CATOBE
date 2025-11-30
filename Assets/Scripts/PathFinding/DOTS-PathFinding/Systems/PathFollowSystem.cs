using Assets.Scripts.ComponentDatas;
using Unity.Burst;
using Unity.Entities;
using Unity.Mathematics;
using Unity.Physics;
using Unity.Transforms;

namespace Assets.Scripts.PathFinding.DOTS_PathFinding
{
    //[BurstCompile]
    //[UpdateAfter(typeof(AStarDOTSJobSystem))]
    //public partial struct PathFollowSystem : ISystem
    //{    
    //    public readonly void OnCreate(ref SystemState state)
    //    {
    //        state.RequireForUpdate<PathFindingTag>();
    //    }

    //    [BurstCompile]
    //    public void OnUpdate(ref SystemState state)
    //    {
    //        var ecbSingleton = SystemAPI.GetSingleton<EndSimulationEntityCommandBufferSystem.Singleton>();
    //        var ecb = ecbSingleton.CreateCommandBuffer(state.WorldUnmanaged).AsParallelWriter();

    //        PathFollowMoverJob pathFollowMoverJob = new()
    //        {
    //            ecb = ecb
    //        };
    //        state.Dependency = pathFollowMoverJob.ScheduleParallel(state.Dependency);
    //        //pathFollowMoverJob.ScheduleParallel();            
    //    }
    //}

    [BurstCompile]
    public partial struct PathFollowMoverJob : IJobEntity
    {
        public EntityCommandBuffer.ParallelWriter ecb;

        public void Execute(
            Entity entity,
            ref LocalTransform localTransform,
            ref PathPositionIndex pathIndex,
            ref PathFindingParams pathParams,
            ref MoveDirection moveDir,
            in MoveSpeed moveSpeed,
            ref PhysicsVelocity velocity,
            ref DynamicBuffer<PathPositionBuffer> pathPositionBuffer,
            [EntityIndexInQuery] int entityInQueryIndex,
            in PathFindingRequestTag tag)
        {
            if (pathIndex.Value >= GameGlobalsSystem.PATH_POSITION_INDEX_INVALID)
            {
                velocity.Linear = float3.zero;
                moveDir.Value = float3.zero;
                pathParams.startPosition = new float2(localTransform.Position.x, localTransform.Position.y);

                int index = pathIndex.Value > GameGlobalsSystem.PATH_POSITION_INDEX_INVALID ? pathIndex.Value : 0;
                if (index >= pathPositionBuffer.Length || pathPositionBuffer.Length == 0)
                {
                    //Debug.Log($"index >= pathPositionBuffer.Length || pathPositionBuffer.Length == 0");
                    return;
                }

                float2 pathPos = pathPositionBuffer[index].Value;
                float3 targetPos = new(pathPos.x, pathPos.y, 0);
                float3 targetDir = targetPos - localTransform.Position;
                // better to use normalize than normalizesafe. ortherwise it might not reach the condition to remove the PathFindingTag, still dunno why
                targetDir = math.normalize(targetDir);

                moveDir.Value = targetDir;

                if (math.distance(localTransform.Position, targetPos) <= 0.01f)
                {
                    if (pathIndex.Value > GameGlobalsSystem.PATH_POSITION_INDEX_INVALID)
                        pathIndex.Value--;

                    if (pathIndex.Value == GameGlobalsSystem.PATH_POSITION_INDEX_INVALID)
                    {
                        // If the path is finished, remove the PathFindingTag
                        pathPositionBuffer.Clear();
                        //pathParams.isFollowPath = false;
                        velocity.Linear = float3.zero;
                        moveDir.Value = float3.zero;
                        ecb.RemoveComponent<PathFindingRequestTag>(entityInQueryIndex, entity);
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