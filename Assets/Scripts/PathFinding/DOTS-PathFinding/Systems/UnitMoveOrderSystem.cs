using Assets.Scripts.ComponentDatas;
using Unity.Burst;
using Unity.Collections;
using Unity.Entities;
using Unity.Mathematics;
using Unity.Transforms;
using UnityEngine;

namespace Assets.Scripts.PathFinding.DOTS_PathFinding
{
    [BurstCompile]
    public partial struct UnitMoveOrderSystem : ISystem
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
                var playerQuery = SystemAPI.QueryBuilder().WithAll<LocalTransform, PlayerUnitTag>().Build();
                var playerTransform = playerQuery.ToComponentDataArray<LocalTransform>(Allocator.Temp)[0];
                //Debug.Log($"Player Position: {playerTransform.Position}");

                var ecb = new EntityCommandBuffer(Allocator.Temp);
                var tilemapBlobRef = SystemAPI.GetSingleton<TilemapBlobAssetReference>().tilemapCellBounds;
                var tilemapSize = tilemapBlobRef.Value.size;

                foreach (var (
                    localTransform,
                    pathParams,
                    entity)
                    in SystemAPI.Query<
                        LocalTransform,
                        RefRW<PathfindingParams>>().WithEntityAccess().WithAny<HostileUnitTag, FriendlyUnitTag>())
                {
                    var newStartPosition = new float2(localTransform.Position.x, localTransform.Position.y);
                    var newEndPosition = new float2(playerTransform.Position.x, playerTransform.Position.y);

                    var startNodeIndex = AStarDOTSJobSystem.GetNearestNodeIndex(newStartPosition, tilemapSize);
                    var endNodeIndex = AStarDOTSJobSystem.GetNearestNodeIndex(newEndPosition, tilemapSize);
                    if (startNodeIndex.Equals(endNodeIndex))
                    {
                        pathParams.ValueRW.isFindPath = false;
                        pathParams.ValueRW.isFollowPath = false;
                        continue;
                    }

                    if (!SystemAPI.HasComponent<PathFindingTag>(entity))
                    {
                        ecb.AddComponent<PathFindingTag>(entity);
                    }
                    pathParams.ValueRW.startPosition = newStartPosition;
                    pathParams.ValueRW.endPosition = newEndPosition;
                    pathParams.ValueRW.isFindPath = true;
                    pathParams.ValueRW.isFollowPath = true;
                }

                ecb.Playback(state.EntityManager);
                ecb.Dispose();
            }

            //if (Input.GetMouseButtonDown(1))
            //{
            //    var ecb = new EntityCommandBuffer(Allocator.Temp);
            //    var intBlobArraySingleton = SystemAPI.GetSingleton<TilemapBlobAssetReference>();
            //    ref TilemapCellBounds intBlobArray = ref intBlobArraySingleton.tilemapCellBounds.Value;

            //    foreach (var (
            //        localTransform,
            //        pathParams,
            //        entity)
            //        in SystemAPI.Query<
            //            LocalTransform,
            //            RefRW<PathfindingParams>>().WithEntityAccess().WithAny<HostileUnitTag, FriendlyUnitTag>())
            //    {
            //        var newStartPosition = new float2(localTransform.Position.x, localTransform.Position.y);
            //        var newEndPosition = new float2(0, 0);

            //        var startNodeIndex = AStarDOTSJobSystem.GetNearestNodeIndex(newStartPosition, intBlobArray.size);
            //        var endNodeIndex = AStarDOTSJobSystem.GetNearestNodeIndex(newEndPosition, intBlobArray.size);
            //        if (startNodeIndex.Equals(endNodeIndex))
            //        {
            //            pathParams.ValueRW.isFindPath = false;
            //            pathParams.ValueRW.isFollowPath = false;
            //            continue;
            //        }

            //        if (!SystemAPI.HasComponent<PathFindingTag>(entity))
            //        {
            //            ecb.AddComponent<PathFindingTag>(entity);
            //        }
            //        pathParams.ValueRW.startPosition = newStartPosition;
            //        pathParams.ValueRW.endPosition = newEndPosition;
            //        pathParams.ValueRW.isFindPath = true;
            //        pathParams.ValueRW.isFollowPath = true;
            //    }

            //    ecb.Playback(state.EntityManager);
            //    ecb.Dispose();
            //}
        }
    }
}