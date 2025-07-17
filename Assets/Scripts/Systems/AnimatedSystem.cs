using Unity.Collections;
using Unity.Entities;
using Unity.Transforms;
using UnityEngine;

namespace Assets.Scripts.Systems
{
    [UpdateInGroup(typeof(PresentationSystemGroup), OrderFirst = true)]
    public partial struct AnimatedSystem : ISystem
    {
        public void OnUpdate(ref SystemState state)
        {
            var ecb = new EntityCommandBuffer(Allocator.Temp);

            // Spawning the companion game object
            foreach (var (
                gameObjectPrefab,
                entity)
                in SystemAPI.Query<
                    GameObjectPrefab>().WithEntityAccess().WithNone<AnimatorReference>())
            {
                var newCompanionGameObject = Object.Instantiate(gameObjectPrefab.Value);
                newCompanionGameObject.name = $"{entity}";
                var newAnimatorReference = new AnimatorReference
                {
                    Value = newCompanionGameObject.GetComponent<Animator>()
                };
                ecb.AddComponent(entity, newAnimatorReference);
            }

            // Synchronizing the game object
            foreach (var (
                transform,
                animatorReference)
                in SystemAPI.Query<
                    LocalTransform,
                    AnimatorReference>())
            {
                animatorReference.Value.transform.SetPositionAndRotation(transform.Position, transform.Rotation);
            }

            // Cleaning up the game object
            foreach (var (
                animatorReference,
                entity)
                in SystemAPI.Query<
                    AnimatorReference>().WithEntityAccess().WithNone<GameObjectPrefab, LocalTransform>())
            {
                Object.Destroy(animatorReference.Value.gameObject);
                ecb.RemoveComponent<AnimatorReference>(entity);
            }

            ecb.Playback(state.EntityManager);
            ecb.Dispose();
        }
    }
}
