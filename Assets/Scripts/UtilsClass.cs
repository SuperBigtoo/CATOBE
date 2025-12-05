using Assets.Scripts.PathFinding.DOTS_PathFinding;
using System;
using Unity.Collections;
using Unity.Entities;
using Unity.Mathematics;
using UnityEngine;

namespace Assets.Scripts
{
    public static class UtilsClass
    {
        public const int sortingOrderDefault = 5000;
        public static EntityManager EntityManager { get => World.DefaultGameObjectInjectionWorld.EntityManager; }

        // Create Text in the World
        public static TextMesh CreateWorldText(string text, Transform parent = null, Vector3 localPosition = default, int fontSize = 40, float scale = 1f, Color? color = null, TextAnchor textAnchor = TextAnchor.UpperLeft, TextAlignment textAlignment = TextAlignment.Left, int sortingOrder = sortingOrderDefault)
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
        public static T GetComponentDataByEntity<T>(Entity entity) where T : unmanaged, IComponentData
        {
            return EntityManager.GetComponentData<T>(entity);
        }

        public static void SetComponentDataByEntity<T>(Entity entity, T componentData) where T : unmanaged, IComponentData
        {
            EntityManager.SetComponentData<T>(entity, componentData);
        }

        public static bool IsComponentEnabledByEntity<T>(Entity entity) where T : unmanaged, IEnableableComponent
        {
            return EntityManager.IsComponentEnabled<T>(entity);
        }

        public static void SetComponentEnabledByEntity<T>(Entity entity, bool isEnabled) where T : unmanaged, IEnableableComponent
        {
            EntityManager.SetComponentEnabled<T>(entity, isEnabled);
        }

        public static NativeArray<T> GetComponentDataArray<T>(AllocatorManager.AllocatorHandle allocator) where T : unmanaged, IComponentData
        {
            EntityQuery entityQuery = new EntityQueryBuilder(allocator)
                .WithAll<T>()
                .Build(EntityManager);

            return entityQuery.ToComponentDataArray<T>(allocator);
        }

        // Dispose Singleton Entity
        public static void DisposeSingletonEntity<T>() where T : unmanaged, ICleanupComponentData, IDisposable
        {
            var query = EntityManager.CreateEntityQuery(typeof(T));
            if (query.HasSingleton<T>())
            {
                var componentData = query.GetSingleton<T>();
                componentData.Dispose();
                EntityManager.DestroyEntity(query.GetSingletonEntity());
            }

            //Debug.Log($"Disposed Singleton Entity of type {typeof(T)}");
        }

        // Create PathFinding Entity
        public static Entity CreatePathFindingEntity(GameObject gameObject, int pathSyncDataId, Vector3 initPos)
        {
            Entity entity = EntityManager.CreateEntity();
            EntityManager.AddComponent<PathFindingRequestTag>(entity);
            EntityManager.SetComponentEnabled<PathFindingRequestTag>(entity, false);
            EntityManager.AddComponent<PathSyncRequestTag>(entity);
            EntityManager.SetComponentEnabled<PathSyncRequestTag>(entity, false);
            EntityManager.AddComponentData(entity, new PathResultDataId()
            {
                Value = pathSyncDataId
            });          
            EntityManager.AddComponentData(entity, new PathFindingParams()
            {
                startPosition = new float2(initPos.x, initPos.y),
                endPosition = new float2(initPos.x, initPos.y),
                isPathReady = false,
            });       
            EntityManager.AddComponentData(entity, new PathPositionIndex()
            {
                Value = AStarDOTSJobSystem.PATH_POSITION_INDEX_INVALID
            });        
            EntityManager.AddBuffer<PathPositionBuffer>(entity);        
            EntityManager.AddComponentData(entity, new GameObjectPrefab()
            {
                Value = gameObject
            });

            //Debug.Log($"Slime PathFing Entity Created: {entity.Index}");
            return entity;
        }
    }
}
