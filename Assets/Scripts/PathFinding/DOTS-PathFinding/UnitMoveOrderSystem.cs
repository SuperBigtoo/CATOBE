using Unity.Burst;
using Unity.Entities;
using Unity.Mathematics;
using UnityEngine;

namespace Assets.Scripts.PathFinding.DOTSPathFinding
{
    partial struct UnitMoveOrderSystem : ISystem
    {
        [BurstCompile]
        public void OnUpdate(ref SystemState state)
        {
            if (Input.GetMouseButtonDown(0))
            {
                foreach (var entity in SystemAPI.Query<RefRW<PathfindingParams>>())
                {
                    entity.ValueRW.startPosition = new float2(0, 0);
                    entity.ValueRW.endPosition = new float2(4, 3);
                }
            }
        }
    }
}