using Unity.Entities;
using Unity.Mathematics;
using UnityEngine;

namespace Assets.Scripts.PathFinding.DOTS_PathFinding
{
    public class PathFindingAuthoring : MonoBehaviour
    {
        private class Baker : Baker<PathFindingAuthoring>
        {
            public override void Bake(PathFindingAuthoring authoring)
            {               
                Entity entity = GetEntity(TransformUsageFlags.Dynamic);

                // Pathfinding components
                AddComponent(entity, new PathfindingParams()
                {
                    startPosition = new float2(authoring.transform.position.x, authoring.transform.position.y),
                    endPosition = new float2(authoring.transform.position.x, authoring.transform.position.y),
                    isPathReady = false,
                    //isFollowPath = false,
                });
                AddComponent(entity, new PathPositionIndex()
                {
                    Value = GameGlobalsSystem.PATH_POSITION_INDEX_INVALID
                });
                AddBuffer<PathPositionBuffer>(entity);
            }
        }
    }
}