using Unity.Entities;
using Unity.Mathematics;
using UnityEngine;

namespace Assets.Scripts.PathFinding.DOTSPathFinding
{
    public class UnitAuthoring : MonoBehaviour
    {
        // UnitTag
        public UnitTag unitTag;

        public class Baker : Baker<UnitAuthoring>
        {
            public override void Bake(UnitAuthoring authoring)
            {               
                Entity entity = GetEntity(TransformUsageFlags.Dynamic);

                switch (authoring.unitTag)
                {
                    case UnitTag.MobFriendly:
                        AddComponent(entity, new EntityMobFriendlyTag { unitTag = authoring.unitTag });
                        break;
                    case UnitTag.MobEnemy:
                        AddComponent(entity, new EntityMobEnemyTag { unitTag = authoring.unitTag });
                        break;
                    default:
                        Debug.LogWarning("Unit tag not recognized: " + authoring.unitTag);
                        break;
                }

                AddComponent(entity, new PathfindingParams() {
                    startPosition = new float2(authoring.transform.position.x, authoring.transform.position.y),
                    endPosition = new float2(authoring.transform.position.x, authoring.transform.position.y),
                    isFindingPath = false,
                    isReachedEnd = true,
                });

                AddComponent(entity, new PathPositionIndex() {
                    pathIndex = -1  // Initialize with an invalid index
                });

                AddBuffer<PathPositionBuffer>(entity);
            }
        }
    }

    public enum UnitTag
    {
        Player = 0, MobFriendly = 1, MobEnemy = 2, Companion = 3
    }

    public interface IUnitTag { }

    public struct EntityMobFriendlyTag : IComponentData, IUnitTag
    {
        public UnitTag unitTag;
    }

    public struct EntityMobEnemyTag : IComponentData, IUnitTag
    {
        public UnitTag unitTag;
    }

    public struct PathfindingParams : IComponentData
    {
        public float2 startPosition;
        public float2 endPosition;

        public bool isFindingPath;
        public bool isReachedEnd;
    }

    public struct PathPositionIndex : IComponentData
    {
        public int pathIndex;
    }

    [InternalBufferCapacity(20)]
    public struct PathPositionBuffer : IBufferElementData
    {
        public float2 position;
    }
}