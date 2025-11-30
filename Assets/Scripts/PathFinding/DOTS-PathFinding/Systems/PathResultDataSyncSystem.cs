using Unity.Collections;
using Unity.Entities;
using Unity.Mathematics;
using UnityEngine;

namespace Assets.Scripts.PathFinding.DOTS_PathFinding
{
    [UpdateAfter(typeof(AStarDOTSJobSystem))]
    public partial class PathResultDataSyncSystem : SystemBase
    {
        protected override void OnUpdate()
        {
            var pathResultDatas = PathResultDataBridge.Instance.PathResultDatas;
            var ecb = new EntityCommandBuffer(Allocator.Temp);

            foreach (var (
                pathResultId,
                pathIdex,
                pathParams,
                pathBuffer,
                entity)
                in SystemAPI.Query<
                    RefRO<PathResultDataId>,
                    RefRO<PathPositionIndex>,
                    RefRO<PathFindingParams>,
                    DynamicBuffer<PathPositionBuffer>>().WithAll<PathSyncRequestTag>().WithEntityAccess())
            {
                // Sync the path data back to the managed PathResultData array
                var pathData = pathResultDatas[pathResultId.ValueRO.Value];

                // If a previous path exists then disposed before allocating a new one.
                if (pathData.PathPositions.IsCreated)
                {
                    pathData.PathPositions.Dispose();
                }

                // Allocate and copy the path positions from the buffer
                pathData.PathPositions = pathBuffer.Reinterpret<float2>().ToNativeArray(Allocator.Persistent);
                pathData.PathIndex = pathIdex.ValueRO.Value;
                pathData.IsPathReady = pathParams.ValueRO.isPathReady;

                // Update the dictionary entry
                pathResultDatas[pathResultId.ValueRO.Value] = pathData;

                ecb.RemoveComponent<PathSyncRequestTag>(entity);
                //Debug.Log($"PathResultDataSyncSystem: Synced PathResultData ID {pathResultId.ValueRO.Value} with {pathData.PathPositions.Length} positions, Index {pathData.PathIndex}, IsReady {pathData.IsPathReady}");
            }

            ecb.Playback(EntityManager);
            ecb.Dispose();
        }
    }
}
