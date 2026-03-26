using Unity.Collections;
using Unity.Entities;

namespace Assets.Scripts.Systems.PathFinding.DOTS_PathFinding.Systems
{
    /// <summary>
    /// Reads pending pathfinding requests from <see cref="PathSyncDataBridge"/> and
    /// writes them into the corresponding ECS entities so <see cref="AStarDOTSJobSystem"/> can process them.
    /// This is the reverse counterpart of <see cref="PathSyncDataSystem"/>.
    /// </summary>
    [UpdateBefore(typeof(AStarDOTSJobSystem))]
    public partial class PathRequestSystem : SystemBase
    {
        protected override void OnUpdate()
        {
            var pathRequestDataList = PathSyncDataBridge.Instance.PathRequestDataList;
            var ecb = new EntityCommandBuffer(Allocator.Temp);

            // Only iterate entities whose PathfindingRequestTag is disabled (idle, not already processing)
            foreach (var (
                pathSyncId,
                pathParams,
                entity)
                in SystemAPI.Query<
                    RefRO<PathSyncDataId>,
                    RefRW<PathfindingParams>>()
                    .WithDisabled<PathfindingRequestTag>()
                    .WithEntityAccess())
            {
                int id = pathSyncId.ValueRO.Value;
                var request = pathRequestDataList[id];

                if (!request.HasPendingRequest)
                    continue;

                // Write pathfinding params from the bridge request
                pathParams.ValueRW.startPosition = request.StartPosition;
                pathParams.ValueRW.endPosition = request.EndPosition;
                pathParams.ValueRW.isPathReady = false;

                // Enable the PathfindingRequestTag to mark this entity as having an active pathfinding request
                ecb.SetComponentEnabled<PathfindingRequestTag>(entity, true);

                // Clear the pending request flag in the bridge
                request.HasPendingRequest = false;
                pathRequestDataList[id] = request;
            }

            ecb.Playback(EntityManager);
            ecb.Dispose();

            //Debug.Log("PathRequestSystem: Updated pathfinding requests from bridge to ECS entities.");
        }
    }
}
