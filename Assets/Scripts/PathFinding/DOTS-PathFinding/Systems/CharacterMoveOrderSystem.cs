using Assets.Scripts.ComponentDatas;
using Unity.Burst;
using Unity.Collections;
using Unity.Entities;
using Unity.Mathematics;
using Unity.Transforms;
using UnityEngine;

namespace Assets.Scripts.PathFinding.DOTS_PathFinding
{
    public partial struct CharacterMoveOrderSystem : ISystem
    {
        private const float _timeInterval = 0.2f; // 0.2f: 1 check per 12 frames at 60 FPS;
        private float _timer;

        [BurstCompile]
        public void OnUpdate(ref SystemState state)
        {
            //_timer -= SystemAPI.Time.DeltaTime;
            //if (_timer > 0f)
            //    return;

            //_timer = _timeInterval;

            if (Input.GetMouseButtonDown(0))
            {
                var ecb = new EntityCommandBuffer(Allocator.Temp);

                foreach (var (
                    localTransform,
                    pathParams,
                    entity)
                    in SystemAPI.Query<
                        LocalTransform,
                        RefRW<PathfindingParams>>().WithEntityAccess().WithAny<HostileUnitTag, FriendlyUnitTag>())
                {
                    if (!SystemAPI.HasComponent<PathFindingTag>(entity))
                    {
                        ecb.AddComponent<PathFindingTag>(entity);
                    }
                    
                    pathParams.ValueRW.startPosition = new float2(localTransform.Position.x, localTransform.Position.y);
                    pathParams.ValueRW.endPosition = new float2(4.5f, 0.5f);
                    pathParams.ValueRW.isFindPath = true;
                    pathParams.ValueRW.isFollowPath = true;
                }

                ecb.Playback(state.EntityManager);
                ecb.Dispose();
            }

            if (Input.GetMouseButtonDown(1))
            {
                var ecb = new EntityCommandBuffer(Allocator.Temp);

                foreach (var (
                    localTransform,
                    pathParams,
                    entity)
                    in SystemAPI.Query<
                        LocalTransform,
                        RefRW<PathfindingParams>>().WithEntityAccess().WithAny<HostileUnitTag, FriendlyUnitTag>())
                {
                    if (!SystemAPI.HasComponent<PathFindingTag>(entity))
                    {
                        ecb.AddComponent<PathFindingTag>(entity);
                    }

                    pathParams.ValueRW.startPosition = new float2(localTransform.Position.x, localTransform.Position.y);
                    pathParams.ValueRW.endPosition = new float2(0, 0);
                    pathParams.ValueRW.isFindPath = true;
                    pathParams.ValueRW.isFollowPath = true;
                }

                ecb.Playback(state.EntityManager);
                ecb.Dispose();
            }
        }
    }
}