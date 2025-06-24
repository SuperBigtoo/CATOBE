using Assets.Scripts.PathFinding.DOTS_PathFinding;
using Unity.Entities;
using Unity.Mathematics;
using UnityEngine;

namespace Assets.Scripts.PathFinding.DOTSPathFinding
{
    public class UnitAuthoring : MonoBehaviour
    {
        public float2 startPosition;
        public float2 endPosition;

        public UnitType unitType = UnitType.Enemy; // Default to Enemy

        public class Baker : Baker<UnitAuthoring>
        {
            public override void Bake(UnitAuthoring authoring)
            {
                Entity entity = GetEntity(TransformUsageFlags.Dynamic);
                AddComponent(entity, new PathfindingParams() {
                    startPosition = authoring.startPosition,
                    endPosition = authoring.endPosition,
                    unitType = authoring.unitType
                });

                AddBuffer<PathPosition>(entity);
            }
        }
    }

    public enum UnitType
    {
        None = 0,
        Player = 1,
        Enemy = 2
    }

    public struct PathfindingParams : IComponentData
    {
        public float2 startPosition; // Start position in world space
        public float2 endPosition;

        public UnitType unitType; // Type of the unit (Player, Enemy, etc.)
    }
}