using Assets.Scripts.ComponentDatas;
using Assets.Scripts.Systems.TaskSetupCleanup.TaskHandlers;
using System;
using Unity.Entities;
using Unity.Mathematics;
using UnityEngine;

namespace Assets.Scripts.Systems
{
    /// <summary>
    /// System responsible for managing global game state singletons and their lifecycle such as
    /// - Task Cleanup Handlers: PathFindingCleanupHandler
    /// </summary>
    [UpdateInGroup(typeof(InitializationSystemGroup))]
    public partial class GameGlobalsSystem : SystemBase
    {
        // Instance of the GameGlobalsSystem
        public static GameGlobalsSystem Instance { get; private set; }

        // Default EntityManager
        public static new EntityManager EntityManager { get => World.DefaultGameObjectInjectionWorld.EntityManager; }

        private TaskHandler _taskCleanupHandler;

        protected override void OnCreate()
        {
            Debug.Log("GameGlobalsSystem created.");

            // Set the singleton instance
            Instance = this;

            // Setup Task Cleanup Handler
            _taskCleanupHandler = new();
        }

        protected override void OnStartRunning()
        {
            Debug.Log("GameGlobalsSystem started running.");
        }

        protected override void OnUpdate() { }

        /// <summary>
        /// OnStopRunning is called when the scene changes or domain reloads too
        /// </summary>
        protected override void OnStopRunning()
        {
            Debug.Log("GameGlobalsSystem stopping...");

            // Dispose of Task Cleanup Handler
            _taskCleanupHandler.SetNext(new PathfindingCleanupHandler());
            _taskCleanupHandler.Handle();
        }

        protected override void OnDestroy()
        {
            Debug.Log("GameGlobalsSystem destroyed.");
        }

        /// <summary>
        /// Disposes the singleton component of type <typeparamref name="T"/> and removes it from the entity manager.
        /// </summary>
        /// <remarks>This method is intended for use within the GameGlobalsSystem to clean up singleton
        /// entities that require explicit disposal. It first disposes the singleton component's resources and then
        /// removes the component from its entity. If the singleton does not exist, no action is taken.</remarks>
        /// <typeparam name="T">The type of the singleton component to dispose. Must be unmanaged, implement <see
        /// cref="ICleanupComponentData"/>, and <see cref="IDisposable"/>.</typeparam>
        private void DisposeSingletonEntity<T>() where T : unmanaged, ICleanupComponentData, IDisposable
        {
            // Dispose of the singleton component's value and remove the singleton component entity
            if (SystemAPI.TryGetSingleton<T>(out T componentData))
            {
                componentData.Dispose();
                EntityManager.RemoveComponent<T>(SystemAPI.GetSingletonEntity<T>());
                //Debug.Log($"{componentData.GetType()} disposed and singleton component removed.");
            }
        }

        // Example of creating a entity with a blob asset reference
        //Entity singletonEntity = EntityManager.CreateEntity(typeof(IntBlobArraySingleton));
        //EntityManager.SetComponentData(singletonEntity, new IntBlobArraySingleton
        //{
        //    blobReference = blobAssetReference
        //});

        // Create singleton entity with PlayerMoveDirection component
        //private void CreatePlayerMoveDirectionSigleton()
        //{
        //    EntityManager.CreateSingleton(new PlayerMoveDirection
        //    {
        //        Value = float2.zero
        //    });

        //    //Debug.Log("PlayerMoveDirection singleton created.");
        //}
    }
}