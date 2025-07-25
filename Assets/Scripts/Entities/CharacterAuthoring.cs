using Assets.Scripts.ComponentDatas;
using Unity.Entities;
using Unity.Physics;
using UnityEngine;

namespace Assets.Scripts.Entities
{
    public class CharacterAuthoring : MonoBehaviour
    {
        // Movement
        public float moveSpeed = 1f;

        private class Baker : Baker<CharacterAuthoring>
        {
            public override void Bake(CharacterAuthoring authoring)
            {
                Entity entity = GetEntity(TransformUsageFlags.Dynamic);

                // Initialize character components
                AddComponent<InitializeCharacterFlag>(entity);
                AddComponent(entity, new Randomizer()
                {
                    randomizer = new Unity.Mathematics.Random((uint)Random.Range(1, int.MaxValue))
                });
                AddComponent<MoveDirection>(entity);
                AddComponent(entity, new MoveSpeed()
                {
                    Value = authoring.moveSpeed
                });
            }
        }
    }
}
