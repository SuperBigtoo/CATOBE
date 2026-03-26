using Assets.Scripts.Entities;
using Assets.Scripts.Systems.PathFinding.DOTS_PathFinding;
using System;
using Unity.Collections;
using Unity.Entities;
using Unity.Mathematics;
using UnityEngine;

namespace Assets.Scripts.Services
{
    public static class UtilsClass
    {
        public const int sortingOrderDefault = 5000;
        public static EntityManager EntityManager { get => World.DefaultGameObjectInjectionWorld.EntityManager; }

        #region Logging Text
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
        #endregion

        #region Mouse Position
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
        #endregion

        #region Entity Component Data Helper Methods
        /// <summary>
        /// Retrieves the component data of the specified type for a given entity.
        /// </summary>
        /// <typeparam name="T">The type of component data to retrieve. Must be an unmanaged type that implements IComponentData.</typeparam>
        /// <param name="entity">The entity from which to retrieve the component data.</param>
        /// <returns>The component data of type T associated with the specified entity.</returns>
        public static T GetComponentDataByEntity<T>(Entity entity) where T : unmanaged, IComponentData
        {
            return EntityManager.GetComponentData<T>(entity);
        }

        /// <summary>
        /// Sets the value of a component of type T for the specified entity.
        /// </summary>
        /// <remarks>If the entity does not have a component of type T, this method may throw an
        /// exception. Ensure that the entity has the required component before calling this method.</remarks>
        /// <typeparam name="T">The type of component data to set. Must be an unmanaged type that implements IComponentData.</typeparam>
        /// <param name="entity">The entity for which to set the component data.</param>
        /// <param name="componentData">The new value to assign to the component of type T on the specified entity.</param>
        public static void SetComponentDataByEntity<T>(Entity entity, T componentData) where T : unmanaged, IComponentData
        {
            EntityManager.SetComponentData<T>(entity, componentData);
        }

        /// <summary>
        /// Determines whether the specified component type is enabled on the given entity.
        /// </summary>
        /// <typeparam name="T">The type of component to check. Must be an unmanaged type that implements IEnableableComponent.</typeparam>
        /// <param name="entity">The entity for which to check if the component is enabled.</param>
        /// <returns>true if the component of type T is enabled on the specified entity; otherwise, false.</returns>
        public static bool IsComponentEnabledByEntity<T>(Entity entity) where T : unmanaged, IEnableableComponent
        {
            return EntityManager.IsComponentEnabled<T>(entity);
        }

        /// <summary>
        /// Enables or disables the specified component type for the given entity.
        /// </summary>
        /// <typeparam name="T">The type of component to enable or disable. Must be an unmanaged type that implements IEnableableComponent.</typeparam>
        /// <param name="entity">The entity for which to set the enabled state of the component.</param>
        /// <param name="isEnabled">true to enable the component; false to disable it.</param>
        public static void SetComponentEnabledByEntity<T>(Entity entity, bool isEnabled) where T : unmanaged, IEnableableComponent
        {
            EntityManager.SetComponentEnabled<T>(entity, isEnabled);
        }

        /// <summary>
        /// Creates a native array containing the component data of type T for all entities matching the query.
        /// </summary>
        /// <typeparam name="T">The type of component data to retrieve. Must be an unmanaged type that implements IComponentData.</typeparam>
        /// <param name="allocator">The allocator to use for the returned native array.</param>
        /// <returns>A NativeArray containing the component data of type T for all matching entities. The array will be empty if
        /// no entities match the query.</returns>
        public static NativeArray<T> GetComponentDataArray<T>(AllocatorManager.AllocatorHandle allocator) where T : unmanaged, IComponentData
        {
            EntityQuery entityQuery = new EntityQueryBuilder(allocator)
                .WithAll<T>()
                .Build(EntityManager);

            return entityQuery.ToComponentDataArray<T>(allocator);
        }

        // Dispose Singleton Entity
        /// <summary>
        /// Disposes and destroys the singleton entity containing a component of type T, if it exists.
        /// </summary>
        /// <remarks>This method should be used to clean up singleton entities that hold disposable
        /// resources. If no singleton entity of type T exists, the method performs no action.</remarks>
        /// <typeparam name="T">The type of the singleton component to dispose and remove. Must be unmanaged, implement
        /// ICleanupComponentData, and IDisposable.</typeparam>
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

        // Create Pathfinding Entity
        /// <summary>
        /// Creates a new entity configured for pathfinding operations and associates it with the specified game object
        /// and path synchronization data.
        /// </summary>
        /// <remarks>The created entity includes components for pathfinding requests, path
        /// synchronization, and position tracking. The pathfinding and synchronization request tags are initially
        /// disabled. Callers are responsible for enabling these components when appropriate to trigger pathfinding or
        /// synchronization operations.</remarks>
        /// <param name="gameObject">The game object to associate with the created entity. This object is used as a reference for instantiating
        /// or tracking the entity in the game world.</param>
        /// <param name="pathSyncDataId">The identifier for the path synchronization data to be assigned to the entity. This value is used to link
        /// the entity with its corresponding pathfinding result data.</param>
        /// <param name="initPos">The initial position of the entity in world coordinates. This position is used to initialize the entity's
        /// pathfinding parameters.</param>
        /// <returns>An entity configured with the necessary components for pathfinding and path synchronization. The entity is
        /// ready to be processed by the pathfinding system.</returns> 
        public static Entity CreatePathfindingEntity(GameObject gameObject, int pathSyncDataId, Vector3 initPos)
        {
            Entity entity = EntityManager.CreateEntity();
            EntityManager.AddComponent<PathfindingRequestTag>(entity);
            EntityManager.SetComponentEnabled<PathfindingRequestTag>(entity, false);
            EntityManager.AddComponent<PathSyncRequestTag>(entity);
            EntityManager.SetComponentEnabled<PathSyncRequestTag>(entity, false);
            EntityManager.AddComponentData(entity, new PathSyncDataId()
            {
                Value = pathSyncDataId
            });
            EntityManager.AddComponentData(entity, new PathfindingParams()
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
        #endregion

        #region Resource Loading
        /// <summary>
        /// Loads a resource of the specified type from the Resources folder at the given path.
        /// </summary>
        /// <remarks>If the resource cannot be loaded, an error message is logged to the Unity console.
        /// The path is case-sensitive and should not include the file extension.</remarks>
        /// <typeparam name="T">The type of the resource to load. Must derive from UnityEngine.Object.</typeparam>
        /// <param name="path">The relative path to the resource within the Resources folder, excluding the file extension.</param>
        /// <returns>The loaded resource of type T if found; otherwise, null.</returns>
        public static T LoadResource<T>(string path) where T : UnityEngine.Object
        {
            T resource = Resources.Load<T>(path);
            if (resource == null)
            {
                Debug.LogError($"Failed to load resource at path: {path}");
            }
            return resource;
        }
        #endregion

        #region Entity Base Object Helper Methods
        /// <summary>
        /// Sets the active state of the specified entity base object's associated game object.
        /// </summary>
        /// <remarks>This method directly modifies the active state of the game object linked to the
        /// provided entity base. Ensure that the entity base is properly initialized before calling this
        /// method.</remarks>
        /// <param name="entityBase">The entity base object whose active state is to be changed. Cannot be null.</param>
        /// <param name="value">A value indicating whether to activate (<see langword="true"/>) or deactivate (<see langword="false"/>) the
        /// entity base object.</param>
        public static void SetActiveEntityBase(EntityBase entityBase, bool value)
        {
            entityBase.gameObject.SetActive(value);
        }
        #endregion
    }
}
