using Unity.Entities;
using UnityEngine;

namespace Assets.Scripts
{
    public class GameObjectPrefab : IComponentData
    {
        public GameObject Value;
    }

    public class AnimatorReference : ICleanupComponentData
    {
        public Animator Value;
    }

    public class AnimatorAuthoring : MonoBehaviour
    {
        public GameObject gameObjectPrefab;

        private void Awake()
        {
            var spriteRenderer = GetComponent<SpriteRenderer>();
            spriteRenderer.enabled = false;
        }

        private class Baker : Baker<AnimatorAuthoring>
        {
            public override void Bake(AnimatorAuthoring authoring)
            {
                Entity entity = GetEntity(TransformUsageFlags.Dynamic);

                // Add managed component to the entity.
                AddComponentObject(entity, new GameObjectPrefab
                {
                    Value = authoring.gameObjectPrefab
                });

                var spriteRenderer = authoring.GetComponent<SpriteRenderer>();
                spriteRenderer.enabled = false;
            }
        }
    }
}
