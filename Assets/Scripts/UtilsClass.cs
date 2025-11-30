using Assets.Scripts.PathFinding.DOTS_PathFinding;
using Assets.Scripts.Systems;
using Unity.Collections;
using Unity.Entities;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Assets.Scripts
{
    public static class UtilsClass
    {
        public const int sortingOrderDefault = 5000;

        // Create Text in the World
        public static TextMesh CreateWorldText(string text, Transform parent = null, Vector3 localPosition = default(Vector3), int fontSize = 40, float scale = 1f, Color? color = null, TextAnchor textAnchor = TextAnchor.UpperLeft, TextAlignment textAlignment = TextAlignment.Left, int sortingOrder = sortingOrderDefault)
        {
            if (color == null) color = Color.white;
            return CreateWorldText(parent, text, localPosition, fontSize, scale, (Color)color, textAnchor, textAlignment, sortingOrder);
        }

        // Create Text in the World
        public static TextMesh CreateWorldText(Transform parent, string text, Vector3 localPosition, int fontSize, float scale, Color color, TextAnchor textAnchor, TextAlignment textAlignment, int sortingOrder)
        {
            GameObject gameObject = new("World_Text", typeof(TextMesh));
            Transform transform = gameObject.transform;
            transform.SetParent(parent, false);
            transform.localPosition = localPosition;
            transform.localScale = new Vector3(scale, scale, scale);
            TextMesh textMesh = gameObject.GetComponent<TextMesh>();
            textMesh.anchor = textAnchor;
            textMesh.alignment = textAlignment;
            textMesh.text = text;
            textMesh.fontSize = fontSize;
            textMesh.color = color;
            textMesh.GetComponent<MeshRenderer>().sortingOrder = sortingOrder;
            return textMesh;
        }

        // Get Mouse Position in World with Z = 0f
        public static Vector3 GetMouseWorldPosition()
        {
            Vector3 vec3 = GetMouseWorldPositionWithZ(Input.mousePosition, Camera.main);
            vec3.z = 0f;
            return vec3;
        }

        public static Vector3 GetMouseWorldPositionWithZ()
        {
            return GetMouseWorldPositionWithZ(Input.mousePosition, Camera.main);
        }

        public static Vector3 GetMouseWorldPositionWithZ(Camera worldCamera)
        {
            return GetMouseWorldPositionWithZ(Input.mousePosition, worldCamera);
        }

        public static Vector3 GetMouseWorldPositionWithZ(Vector3 screenPosition, Camera worldCamera)
        {
            Vector3 worldPosition = worldCamera.ScreenToWorldPoint(screenPosition);
            return worldPosition;
        }

        // Entity Manager Helper
        public static NativeArray<T> GetComponentDataArray<T>(AllocatorManager.AllocatorHandle allocator) where T : unmanaged, IComponentData
        {
            EntityManager entityManager = World.DefaultGameObjectInjectionWorld.EntityManager;
            EntityQuery entityQuery = new EntityQueryBuilder(allocator)
                .WithAll<T>()
                .Build(entityManager);

            return entityQuery.ToComponentDataArray<T>(allocator);
        }

        public static Entity CreatePathFindingEntity(GameObject gameObject, int pathFindingEntityId, Vector3 initPos)
        {
            EntityManager entityManager = World.DefaultGameObjectInjectionWorld.EntityManager;
            Entity entity = entityManager.CreateEntity();

            entityManager.AddComponent<PathFindingRequestTag>(entity);
            entityManager.SetComponentEnabled<PathFindingRequestTag>(entity, false);

            entityManager.AddComponentData(entity, new PathResultDataId()
            {
                Value = pathFindingEntityId
            });
            
            entityManager.AddComponentData(entity, new PathFindingParams()
            {
                startPosition = new float2(initPos.x, initPos.y),
                endPosition = new float2(initPos.x, initPos.y),
                isPathReady = false,
            });
            
            entityManager.AddComponentData(entity, new PathPositionIndex()
            {
                Value = GameGlobalsSystem.PATH_POSITION_INDEX_INVALID
            });
            
            entityManager.AddBuffer<PathPositionBuffer>(entity);
            
            entityManager.AddComponentData(entity, new GameObjectPrefab()
            {
                Value = gameObject
            });

            //Debug.Log($"Slime PathFing Entity Created: {entity.Index}");
            return entity;
        }
    }
}
