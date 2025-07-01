using Unity.Entities;
using Unity.Mathematics;
using UnityEngine;

namespace Assets.Scripts.PathFinding.DOTSPathFinding
{
    public class UnitAuthoring : MonoBehaviour
    {
        // UnitTag
        public UnitTag unitTag;

        // PathfindingParams
        public float2 startPosition;
        public float2 endPosition;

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
                    startPosition = authoring.startPosition,
                    endPosition = authoring.endPosition
                });

                AddBuffer<PathPosition>(entity);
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
        public float2 startPosition; // Start position in world space
        public float2 endPosition;
    }

    [InternalBufferCapacity(20)]
    public struct PathPosition : IBufferElementData
    {
        public float2 position;
    }
}