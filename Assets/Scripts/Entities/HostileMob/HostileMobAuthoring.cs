using Assets.Scripts.ComponentDatas;
using Unity.Entities;
using UnityEngine;

namespace Assets.Scripts.Entities.HostileMob
{
    public class HostileMobAuthoring : MonoBehaviour
    {
        private class Baker : Baker<HostileMobAuthoring>
        {
            public override void Bake(HostileMobAuthoring authoring)
            {
                Entity entity = GetEntity(TransformUsageFlags.Dynamic);

                AddComponent<HostileUnitTag>(entity);
            }
        }
    }
}
