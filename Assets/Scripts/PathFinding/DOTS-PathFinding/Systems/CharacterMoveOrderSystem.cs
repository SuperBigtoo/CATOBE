using Assets.Scripts.PathFinding.DOTS_PathFinding;
using Unity.Burst;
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
        void OnUpdate(ref SystemState state)
        {
            //_timer -= SystemAPI.Time.DeltaTime;
            //if (_timer > 0f)
            //    return;

            //_timer = _timeInterval;

            //foreach (var (
            //        localTransform,
            //        pathParams)
            //        in SystemAPI.Query<
            //            RefRO<LocalTransform>,
            //            RefRW<PathfindingParams>>())
            //{
            //    pathParams.ValueRW.startPosition = new float2(localTransform.ValueRO.Position.x, localTransform.ValueRO.Position.y);
            //    pathParams.ValueRW.endPosition = new float2(4.5f, 0.5f);
            //    pathParams.ValueRW.isFindingPath = true;
            //    pathParams.ValueRW.isReachedEnd = false;
            //}

            if (Input.GetMouseButtonDown(0))
            {
                foreach (var (
                    localTransform,
                    pathParams)
                    in SystemAPI.Query<
                        RefRO<LocalTransform>,
                        RefRW<PathfindingParams>>().WithAny<EnemyUnitTag, FriendlyUnitTag>())
                {
                    pathParams.ValueRW.startPosition = new float2(localTransform.ValueRO.Position.x, localTransform.ValueRO.Position.y);
                    pathParams.ValueRW.endPosition = new float2(4.5f, 0.5f);
                    pathParams.ValueRW.isFindingPath = true;
                    pathParams.ValueRW.isReachedEnd = false;
                }
            }
        }
    }
}