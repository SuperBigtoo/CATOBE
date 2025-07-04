using Unity.Burst;
using Unity.Entities;
using Unity.Mathematics;
using Unity.Transforms;
using UnityEngine;

namespace Assets.Scripts.PathFinding.DOTSPathFinding
{
    public partial struct UnitMoveOrderSystem : ISystem
    {
        [BurstCompile]
        void OnUpdate(ref SystemState state)
        {
            if (Input.GetMouseButtonDown(0))
            {
                foreach (var (
                    localTransform,
                    pathParams)
                    in SystemAPI.Query<
                        RefRO<LocalTransform>,
                        RefRW<PathfindingParams>>())
                {                   
                    pathParams.ValueRW.startPosition = new float2(localTransform.ValueRO.Position.x, localTransform.ValueRO.Position.y);
                    pathParams.ValueRW.endPosition = new float2(4, 0);
                    pathParams.ValueRW.isFindingPath = true;
                    pathParams.ValueRW.isReachedEnd = false;
                }
            }
        }
    }
}