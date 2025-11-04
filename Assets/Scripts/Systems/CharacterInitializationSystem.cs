using Assets.Scripts.ComponentDatas;
using Unity.Burst;
using Unity.Entities;
using Unity.Mathematics;
using Unity.Physics;

//namespace Assets.Scripts.PathFinding.DOTS_PathFinding
//{
//    [BurstCompile]
//    [UpdateInGroup(typeof(InitializationSystemGroup))]
//    public partial struct CharacterInitializationSystem : ISystem
//    {
//        [BurstCompile]
//        public void OnUpdate(ref SystemState state)
//        {
//            foreach (var (
//                mass,
//                randomizer,
//                initializeFlag)
//                in SystemAPI.Query<
//                    RefRW<PhysicsMass>,
//                    RefRO<Randomizer>,
//                    EnabledRefRW<InitializeCharacterFlag>>())
//            {
//                // Set the InverseInertia for the character, so that the character won't rotate when colliding with other entities
//                mass.ValueRW.InverseInertia = float3.zero;

//                // Random InverseMass for the character
//                mass.ValueRW.InverseMass = randomizer.ValueRO.randomizer.NextFloat(0.1f, 10f);

//                // Disable the initialization flag
//                initializeFlag.ValueRW = false;
//            }
//        }
//    }
//}
