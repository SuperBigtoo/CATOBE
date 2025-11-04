using Unity.Collections;
using Unity.Entities;
using Unity.Transforms;
using UnityEngine;

//namespace Assets.Scripts.Entities
//{
//    public class GameObjectPrefab : IComponentData
//    {
//        public GameObject Value;
//    }

//    public class AnimatorReference : ICleanupComponentData
//    {
//        public Animator Value;
//    }

//    public class AnimatorAuthoring : MonoBehaviour
//    {
//        public GameObject gameObjectPrefab;

//        private void Awake()
//        {
//            var spriteRenderer = GetComponent<SpriteRenderer>();
//            spriteRenderer.enabled = false;
//        }

//        private class Baker : Baker<AnimatorAuthoring>
//        {
//            public override void Bake(AnimatorAuthoring authoring)
//            {
//                Entity entity = GetEntity(TransformUsageFlags.Dynamic);

//                // Add managed component to the entity.
//                AddComponentObject(entity, new GameObjectPrefab
//                {
//                    Value = authoring.gameObjectPrefab
//                });

//                var spriteRenderer = authoring.GetComponent<SpriteRenderer>();
//                spriteRenderer.enabled = false;
//            }
//        }
//    }

//    [UpdateInGroup(typeof(PresentationSystemGroup), OrderFirst = true)]
//    public partial struct AnimatedSystem : ISystem
//    {
//        public void OnCreate(ref SystemState state)
//        {
//            // Ensure the system is created only once
//            state.RequireForUpdate<GameObjectPrefab>();
//        }

//        public void OnUpdate(ref SystemState state)
//        {
//            var ecb = new EntityCommandBuffer(Allocator.Temp);

//            // Spawning the companion game object
//            foreach (var (
//                gameObjectPrefab,
//                entity)
//                in SystemAPI.Query<GameObjectPrefab>().WithEntityAccess().WithNone<AnimatorReference>())
//            {
//                var newCompanionGameObject = Object.Instantiate(gameObjectPrefab.Value);
//                newCompanionGameObject.name = $"{entity}";
//                var newAnimatorReference = new AnimatorReference
//                {
//                    Value = newCompanionGameObject.GetComponent<Animator>()
//                };
//                ecb.AddComponent(entity, newAnimatorReference);
//            }

//            // Synchronizing the game object
//            foreach (var (
//                transform,
//                animatorReference)
//                in SystemAPI.Query<
//                    RefRO<LocalTransform>,
//                    AnimatorReference>())
//            {
//                animatorReference.Value.transform.SetPositionAndRotation(transform.ValueRO.Position, transform.ValueRO.Rotation);
//            }

//            // Cleaning up the game object
//            foreach (var (
//                animatorReference,
//                entity)
//                in SystemAPI.Query<AnimatorReference>().WithEntityAccess().WithNone<GameObjectPrefab, LocalTransform>())
//            {
//                Object.Destroy(animatorReference.Value.gameObject);
//                ecb.RemoveComponent<AnimatorReference>(entity);
//            }

//            ecb.Playback(state.EntityManager);
//            ecb.Dispose();
//        }
//    }
//}
