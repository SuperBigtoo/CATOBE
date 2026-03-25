using Assets.Scripts.CameraScripts;
using Assets.Scripts.Entities.Player;
using Assets.Scripts.PathFinding.DOTS_PathFinding;
using Assets.Scripts.ScriptableObjects;
using Assets.Scripts.Services;
using Assets.Scripts.Systems.Spawners;
using Assets.Scripts.Systems.TaskSetupCleanup.TaskHandlers;
using Cysharp.Threading.Tasks;
using System;
using System.Linq;
using System.Threading;
using Unity.Cinemachine;
using UnityEngine.SceneManagement;
using VContainer;
using VContainer.Unity;

namespace Assets.Scripts.Systems
{
    /// <summary>
    /// Provides a single entry point for initializing the game, loading required scenes, and setting up core systems
    /// and managers.
    /// </summary>
    /// <remarks>GameInitiator coordinates the startup sequence for the game, including scene loading, camera
    /// setup, tilemap and pathfinding initialization, and player and spawner management. This class should be attached
    /// to a GameObject in the initial scene to ensure all core systems are properly configured before gameplay
    /// begins.</remarks>
    public class GameInitiator : IAsyncStartable, IDisposable
    {
        // Game Configuration reference
        private readonly GameConfigSO _gameConfig;
        private readonly LoggerServiceConfigSO _loggerConfig;

        // Logger reference for logging initialization steps and potential issues
        private readonly ILoggerService _logger;

        // Camera and Cinemachine references for initialization
        private readonly CinemachineCamera _cinemachineCamera;
        private readonly CameraTargetSingleton _cameraTargetSingleton;

        // Pathfinding and tilemap initiators for setup
        private readonly TilemapInitiator _tilemapInitiator;
        private readonly PathfindingInitiator _pathFindingInitiator;

        // Managers for spawners, players
        private readonly SpawnerManager _spawnerManager;
        private readonly PlayerManager _playerManager;

        // Use the DI container to recursively inject into existing GameObjects
        private readonly IObjectResolver _objectResolver;

        [Inject]
        // Dependencies are injected automatically by VContainer via the constructor
        public GameInitiator(
            GameConfigSO gameConfig,
            LoggerServiceConfigSO loggerConfig,
            ILoggerService logger,
            CinemachineCamera cinemachineCamera,
            CameraTargetSingleton cameraTargetSingleton,
            TilemapInitiator tilemapInitiator,
            PathfindingInitiator pathFindingInitiator,
            SpawnerManager spawnerManager,
            PlayerManager playerManager,
            IObjectResolver objectResolver
            )
        {
            _gameConfig = gameConfig;
            _loggerConfig = loggerConfig;
            _logger = logger;
            _cinemachineCamera = cinemachineCamera;
            _cameraTargetSingleton = cameraTargetSingleton;
            _tilemapInitiator = tilemapInitiator;
            _pathFindingInitiator = pathFindingInitiator;
            _spawnerManager = spawnerManager;
            _playerManager = playerManager;
            _objectResolver = objectResolver;

            // Ensure the camera target is inactive at the start to prevent any unintended tracking before initialization is complete
            _cameraTargetSingleton.gameObject.SetActive(false);
        }

        // The CancellationToken provided by VContainer for async operations
        // and automatically cancelled when the scope is disposed
        public async UniTask StartAsync(CancellationToken cancellation)
        {
            await SceneManager.LoadSceneAsync("Battleground_Level", LoadSceneMode.Additive).WithCancellation(cancellation);
            _logger.Log(LoggerType.Environment, "Scene loaded successfully. Starting game initialization.", ToString());

            await InitializeObjects(cancellation);

            await CreateObjects(cancellation);

            await PrepareGame(cancellation);

            await BeginGame(cancellation);
        }

        public void Dispose()
        {
            // Clean up any resources or handlers when the GameInitiator is disposed, such as when the game is closed or restarted
            TaskHandler taskCleanupHandler = new();
            taskCleanupHandler.SetNext(new PathfindingCleanupHandler());
            taskCleanupHandler.Handle();
        }

        private async UniTask InitializeObjects(CancellationToken cancellation)
        {
            await UniTask.Yield(PlayerLoopTiming.PreUpdate, cancellation);

            _tilemapInitiator.Initialize(_gameConfig.IsInitializeTestTileNode);
            _pathFindingInitiator.Initialize();
            _playerManager.EnableGameInputReader();

            _logger.Log(LoggerType.Environment, "Objects initialized successfully. Creating game objects.", ToString());
        }

        private async UniTask CreateObjects(CancellationToken cancellation)
        {
            await UniTask.Yield(PlayerLoopTiming.PreUpdate, cancellation);

            _playerManager.InitializePlayer();
            _spawnerManager.InitializeSpawners();

            _logger.Log(LoggerType.Environment, "Game objects created successfully. Preparing game.", ToString());
        }

        private UniTask PrepareGame(CancellationToken cancellation)
        {
            // Set the camera target to the player's transform to ensure the camera follows the player character during gameplay
            _cameraTargetSingleton.TrackingTarget = _playerManager.PlayerCharacter.transform;
            _cinemachineCamera.Target.TrackingTarget = _cameraTargetSingleton.TrackingTarget;
            _cameraTargetSingleton.gameObject.SetActive(true);

            _logger.Log(LoggerType.Environment, "Game prepared successfully. Beginning game.", ToString());

            return UniTask.CompletedTask;
        }

        private UniTask BeginGame(CancellationToken cancellation)
        {
            // Additional game start logic can be added here if needed

            // Activate the loaded scene to ensure all objects are active and ready for gameplay
            Scene battlegroundScene = SceneManager.GetSceneByName("Battleground_Level");

            foreach (var rootObject in battlegroundScene.GetRootGameObjects())
            {
                // Let VContainer locate and construct all properties natively before executing unity messages.
                _objectResolver.InjectGameObject(rootObject);
                rootObject.SetActive(true);
            }

            _logger.Log(LoggerType.Environment, "Game initialization complete. Starting the game.", ToString());

            return UniTask.CompletedTask;
        }

        public static new string ToString()
        {
            return $"{nameof(GameInitiator)}";
        }
    }
}
