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

                // Copy path positions from the buffer to the managed array
                // Use ToNativeArray for an efficient, direct memory copy and dispose of the temporary array immediately after use
                using (var nativePath = pathBuffer.ToNativeArray(Allocator.Temp))
                {
                    pathData.PathPositions = nativePath.Reinterpret<float2>().ToArray();
                }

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
