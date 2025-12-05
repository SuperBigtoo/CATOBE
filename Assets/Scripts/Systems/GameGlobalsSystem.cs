using Assets.Scripts.ComponentDatas;
using Assets.Scripts.TaskSetupCleanup.TaskHandlers;
using System;
using Unity.Entities;
using Unity.Mathematics;
using UnityEngine;

namespace Assets.Scripts.Systems
{
    [UpdateInGroup(typeof(InitializationSystemGroup))]
    public partial class GameGlobalsSystem : SystemBase
    {   
        // Default EntityManager
        public static new EntityManager EntityManager { get => World.DefaultGameObjectInjectionWorld.EntityManager; }

        private TaskHandler _taskCleanupHandler;

        protected override void OnCreate()
        {
            // Setup Task Cleanup Handler
            _taskCleanupHandler = new();
        }

        protected override void OnStartRunning()
        {
            // Create Player Move Direction Singleton
            CreatePlayerMoveDirectionSigleton();
        }

        protected override void OnUpdate() { }

        protected override void OnStopRunning()
        {
            // Dispose of singleton entities and their resources
            DisposeSingletonEntity<PlayerMoveDirection>();

            // Dispose of Task Cleanup Handler
            _taskCleanupHandler.SetNext(new PathFindingCleanupHandler());
            _taskCleanupHandler.Handle();
        }

        protected override void OnDestroy() { }

        // Generic method to dispose of singleton entities, this one gonna be used only in GameGlobalsSystem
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
        private void CreatePlayerMoveDirectionSigleton()
        {
            EntityManager.CreateSingleton(new PlayerMoveDirection
            {
                Value = float2.zero
            });

            //Debug.Log("PlayerMoveDirection singleton created.");
        }
    }
}