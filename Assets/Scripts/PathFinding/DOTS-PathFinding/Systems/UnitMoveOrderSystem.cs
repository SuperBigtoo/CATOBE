using Assets.Scripts.ComponentDatas;
using Unity.Burst;
using Unity.Collections;
using Unity.Entities;
using Unity.Mathematics;
using Unity.Transforms;
using UnityEngine;

//namespace Assets.Scripts.PathFinding.DOTS_PathFinding
//{
//    [BurstCompile]
//    public partial struct UnitMoveOrderSystem : ISystem
//    {
//        private const float _timeInterval = 0.2f; // 0.2f: 1 check per 12 frames at 60 FPS;
//        private float _timer;

//        [BurstCompile]
//        public void OnUpdate(ref SystemState state)
//        {
//            _timer -= SystemAPI.Time.DeltaTime;
//            if (_timer > 0f)
//                return;

//            _timer = _timeInterval;

//            //if (Input.GetMouseButtonDown(0))
//            {
//                var playerQuery = SystemAPI.QueryBuilder().WithAll<LocalTransform, PlayerUnitTag>().Build();
//                var playerTransform = playerQuery.ToComponentDataArray<LocalTransform>(Allocator.Temp)[0];
//                //Debug.Log($"Player Position: {playerTransform.Position}");

//                var ecb = new EntityCommandBuffer(Allocator.Temp);
//                var tilemapBlobRef = SystemAPI.GetSingleton<TilemapBlobAssetReference>().tilemapCellBounds;
//                var gridSize = tilemapBlobRef.Value.size;

//                foreach (var (
//                    localTransform,
//                    pathParams,
//                    entity)
//                    in SystemAPI.Query<
//                        LocalTransform,
//                        RefRW<PathfindingParams>>().WithEntityAccess().WithAny<HostileUnitTag, FriendlyUnitTag>())
//                {
//                    var newStartPosition = new float2(localTransform.Position.x, localTransform.Position.y);
//                    var newEndPosition = new float2(playerTransform.Position.x, playerTransform.Position.y);

//                    // Initialize flags to find and follow path
//                    pathParams.ValueRW.isFindPath = true;
//                    pathParams.ValueRW.isFollowPath = true;
//                    pathParams.ValueRW.startPosition = newStartPosition;
//                    pathParams.ValueRW.endPosition = newEndPosition;

//                    // Check if start position is inside the grid
//                    if (!AStarDOTSJobSystem.IsPositionInsideGrid(pathParams.ValueRO.endPosition, gridSize))
//                    {
//                        pathParams.ValueRW.isFindPath = false;
//                        pathParams.ValueRW.isFollowPath = false;
//                        continue;
//                    }

//                    // If the unit is already at the target position, do nothing
//                    var startNodeIndex = AStarDOTSJobSystem.GetNearestNodeIndex(newStartPosition, gridSize);
//                    var endNodeIndex = AStarDOTSJobSystem.GetNearestNodeIndex(newEndPosition, gridSize);
//                    if (startNodeIndex.Equals(endNodeIndex))
//                    {
//                        pathParams.ValueRW.isFindPath = false;
//                        pathParams.ValueRW.isFollowPath = false;
//                        continue;
//                    }

//                    // Check if start or end positions are on blocked nodes
//                    var startPos = pathParams.ValueRO.startPosition;
//                    var endPos = pathParams.ValueRO.endPosition;
//                    ref BlobArray<Node> tileNodeArray = ref tilemapBlobRef.Value.tileNodeArray;
//                    if (tileNodeArray[AStarDOTSJobSystem.CalculateIndex((int)startPos.x, (int)startPos.y, gridSize.x)].type == GameGlobalsSystem.NODE_BLOCK
//                        || tileNodeArray[AStarDOTSJobSystem.CalculateIndex((int)endPos.x, (int)endPos.y, gridSize.x)].type == GameGlobalsSystem.NODE_BLOCK)
//                    {
//                        pathParams.ValueRW.isFindPath = false;
//                        pathParams.ValueRW.isFollowPath = true;
//                        continue;
//                    }

//                    // If the entity doesn't have a PathFindingTag, add it
//                    if (!SystemAPI.HasComponent<PathFindingTag>(entity))
//                    {
//                        ecb.AddComponent<PathFindingTag>(entity);
//                    }
//                }

//                ecb.Playback(state.EntityManager);
//                ecb.Dispose();
//            }

//            //if (Input.GetMouseButtonDown(1))
//            //{
//            //    var ecb = new EntityCommandBuffer(Allocator.Temp);
//            //    var intBlobArraySingleton = SystemAPI.GetSingleton<TilemapBlobAssetReference>();
//            //    ref TilemapCellBounds intBlobArray = ref intBlobArraySingleton.tilemapCellBounds.Value;

//            //    foreach (var (
//            //        localTransform,
//            //        pathParams,
//            //        entity)
//            //        in SystemAPI.Query<
//            //            LocalTransform,
//            //            RefRW<PathfindingParams>>().WithEntityAccess().WithAny<HostileUnitTag, FriendlyUnitTag>())
//            //    {
//            //        var newStartPosition = new float2(localTransform.Position.x, localTransform.Position.y);
//            //        var newEndPosition = new float2(0, 0);

//            //        var startNodeIndex = AStarDOTSJobSystem.GetNearestNodeIndex(newStartPosition, intBlobArray.size);
//            //        var endNodeIndex = AStarDOTSJobSystem.GetNearestNodeIndex(newEndPosition, intBlobArray.size);
//            //        if (startNodeIndex.Equals(endNodeIndex))
//            //        {
//            //            pathParams.ValueRW.isFindPath = false;
//            //            pathParams.ValueRW.isFollowPath = false;
//            //            continue;
//            //        }

//            //        if (!SystemAPI.HasComponent<PathFindingTag>(entity))
//            //        {
//            //            ecb.AddComponent<PathFindingTag>(entity);
//            //        }
//            //        pathParams.ValueRW.startPosition = newStartPosition;
//            //        pathParams.ValueRW.endPosition = newEndPosition;
//            //        pathParams.ValueRW.isFindPath = true;
//            //        pathParams.ValueRW.isFollowPath = true;
//            //    }

//            //    ecb.Playback(state.EntityManager);
//            //    ecb.Dispose();
//            //}
//        }
//    }
//}