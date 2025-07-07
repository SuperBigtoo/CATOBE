using Assets.Scripts.PathFinding.DOTS_PathFinding;
using Unity.Burst;
using Unity.Entities;
using Unity.Mathematics;
using Unity.Physics;
using UnityEngine;

namespace Assets.Scripts.PathFinding.DOTS_PathFinding
{
    [UpdateInGroup(typeof(InitializationSystemGroup))]
    public partial struct CharacterInitializationSystem : ISystem
    {
        [BurstCompile]
        public void OnUpdate(ref SystemState state)
        {
            foreach (var (
                mass,
                randomizer,
                initializeFlag)
                in SystemAPI.Query<
                    RefRW<PhysicsMass>,
                    RefRO<Randomizer>,
                    EnabledRefRW<InitializeCharacterFlag>>())
            {
                //Debug.Log($"Character mass initialized");
                mass.ValueRW.InverseInertia = float3.zero;
                mass.ValueRW.InverseMass = randomizer.ValueRO.random.NextFloat(0.1f, 1f);
                initializeFlag.ValueRW = false;
            }
        }
    }
}
