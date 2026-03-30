using Assets.Scripts.CameraScripts;
using Assets.Scripts.Entities.Player;
using Assets.Scripts.ScriptableObjects;
using Assets.Scripts.Services;
using Assets.Scripts.Systems.PathFinding.DOTS_PathFinding;
using Assets.Scripts.Systems.Spawners;
using Cysharp.Threading.Tasks;
using System;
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
        // Scene name constant for loading the battleground level
        private readonly string _sceneName;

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
            string sceneName,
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
            _sceneName = sceneName;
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
            await SceneManager.LoadSceneAsync(_sceneName, LoadSceneMode.Additive).WithCancellation(cancellation);
            _logger.Log(LoggerType.GameManager, "Scene loaded successfully. Starting game initialization.", ToString());

            // Initialize core systems and managers in the correct order to ensure all dependencies are properly set up before gameplay begins
            await InitializeObjects(cancellation);

            // Create necessary game objects like the player character and spawners after core systems are initialized
            // to ensure they have access to required services and configurations
            await CreateObjects(cancellation);

            // Prepare the game by setting up the camera target and any additional configurations needed before starting gameplay
            await PrepareGame(cancellation);

            // Finally, activate all scene objects and enable player input to begin the game
            await BeginGame(cancellation);
        }

        public void Dispose()
        {
            // Clean up any resources or handlers when the GameInitiator is disposed, such as when the game is closed or restarted
        }

        private async UniTask InitializeObjects(CancellationToken cancellation)
        {
            // Initialize core systems and managers in the correct order to ensure all dependencies are properly set up before gameplay begins
            //

            // Inject dependencies into None-GameObject classes like PathSyncDataBridge to ensure they have access to required services and configurations
            _objectResolver.Inject(PathSyncDataBridge.Instance);

            // Initialize the tilemap system first to ensure that any subsequent systems that rely on tilemap data (like pathfinding) have access to it during their initialization
            _tilemapInitiator.Initialize(_gameConfig.IsInitializeTestTileNode);

            // Inject dependencies into all GameObjects in the loaded scene to ensure they are properly configured before any Unity messages (like OnEnable or Start) are called
            InjectDependencyInScenceObjects();

            await UniTask.Yield(PlayerLoopTiming.PreUpdate, cancellation);

            // Initialize the pathfinding system after the tilemap is set up to ensure it has access to the necessary tilemap data for path calculations
            _pathFindingInitiator.Initialize();

            _logger.Log(LoggerType.GameManager, "Objects initialized successfully. Creating game objects.", ToString());
        }

        private UniTask CreateObjects(CancellationToken cancellation)
        {
            //await UniTask.Yield(PlayerLoopTiming.PreUpdate, cancellation);

            _playerManager.InitializePlayer();
            _spawnerManager.InitializeSpawners();

            _logger.Log(LoggerType.GameManager, "Game objects created successfully. Preparing game.", ToString());
            return UniTask.CompletedTask;
        }

        private UniTask PrepareGame(CancellationToken cancellation)
        {
            // Set the camera target to the player's transform to ensure the camera follows the player character during gameplay
            _cameraTargetSingleton.TrackingTarget = _playerManager.PlayerCharacter.transform;
            _cinemachineCamera.Target.TrackingTarget = _cameraTargetSingleton.TrackingTarget;
            _cameraTargetSingleton.gameObject.SetActive(true);

            _logger.Log(LoggerType.GameManager, "Game prepared successfully. Beginning game.", ToString());
            return UniTask.CompletedTask;
        }

        private UniTask BeginGame(CancellationToken cancellation)
        {
            // Additional game start logic can be added here if needed

            // activate all scene objects
            ActivateSceneObjects();

            // Enable player input and subscribe to input events
            _playerManager.EnableGameInputReader();
            _playerManager.SubcribeGameInputEvent();

            _logger.Log(LoggerType.GameManager, "Game initialization complete. Starting the game.", ToString());
            return UniTask.CompletedTask;
        }

        private void InjectDependencyInScenceObjects()
        {
            var scene = SceneManager.GetSceneByName(_sceneName);

            foreach (var rootObject in scene.GetRootGameObjects())
            {
                // Let VContainer locate and construct all properties natively before executing unity messages.
                _objectResolver.InjectGameObject(rootObject);
                rootObject.SetActive(false);
            }
        }

        private void ActivateSceneObjects()
        {
            var scene = SceneManager.GetSceneByName(_sceneName);

            foreach (var rootObject in scene.GetRootGameObjects())
            {
                rootObject.SetActive(true);
            }
        }

        public static new string ToString()
        {
            return $"{nameof(GameInitiator)}";
        }
    }
}
