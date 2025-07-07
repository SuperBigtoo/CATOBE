using Assets.Scripts.PathFinding.DOTS_PathFinding;
using Unity.Entities;
using Unity.Mathematics;
using UnityEditor.PackageManager;
using UnityEngine;
using static UnityEngine.EventSystems.EventTrigger;

namespace Assets.Scripts.PathFinding.DOTS_PathFinding
{
    public class CharacterAuthoring : MonoBehaviour
    {
        // Character Tag
        public CharacterTag characterTag;

        // Movement
        public float moveSpeed = 1f;

        public class Baker : Baker<CharacterAuthoring>
        {
            public override void Bake(CharacterAuthoring authoring)
            {               
                Entity entity = GetEntity(TransformUsageFlags.Dynamic);

                AddCharacterTag(entity, authoring.characterTag);
                AddComponent<InitializeCharacterFlag>(entity);
                AddComponent(entity, new Randomizer()
                {
                    random = new Unity.Mathematics.Random((uint)UnityEngine.Random.Range(1, int.MaxValue))
                });
                AddComponent<CharacterMoveDirection>(entity);
                AddComponent(entity, new CharacterMoveSpeed()
                {
                    Value = authoring.moveSpeed
                });
                AddComponent(entity, new PathfindingParams()
                {
                    startPosition = new float2(authoring.transform.position.x, authoring.transform.position.y),
                    endPosition = new float2(authoring.transform.position.x, authoring.transform.position.y),
                    isFindingPath = false,
                    isReachedEnd = true,
                });
                AddComponent(entity, new PathPositionIndex()
                {
                    Value = GameGlobalsSystem.PATH_POSITION_INDEX_INVALID
                });
                AddBuffer<PathPositionBuffer>(entity);
            }

            private void AddCharacterTag(Entity entity, CharacterTag characterTag)
            {
                switch (characterTag)
                {
                    case CharacterTag.Player:
                        AddComponent<PlayerUnitTag>(entity);
                        break;
                    case CharacterTag.Friendly:
                        AddComponent<FriendlyUnitTag>(entity);
                        break;
                    case CharacterTag.Enemy:
                        AddComponent<EnemyUnitTag>(entity);
                        break;
                    case CharacterTag.Companion:
                        AddComponent<CompanionUnitTag>(entity);
                        break;
                    default:
                        Debug.LogWarning("Unit tag not recognized: " + characterTag);
                        break;
                }
            }
        }
    }

    public struct InitializeCharacterFlag : IComponentData, IEnableableComponent { }

    public struct Randomizer : IComponentData
    {
        public Unity.Mathematics.Random random;
    }
}