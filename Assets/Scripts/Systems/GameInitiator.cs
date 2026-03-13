using Assets.Scripts.CameraScripts;
using Assets.Scripts.Entities.Player;
using Assets.Scripts.PathFinding.DOTS_PathFinding;
using Assets.Scripts.Services;
using Assets.Scripts.Systems.Spawners;
using Cysharp.Threading.Tasks;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.SceneManagement;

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
    public class GameInitiator : MonoBehaviour
    {
        [Header("Camera References")]
        // Camera and Cinemachine references for initialization
        [SerializeField] private Camera _mainCamera;
        [SerializeField] private CinemachineCamera _cinemachineCamera;
        [SerializeField] private CameraTargetSingleton _cameraTargetSingleton;

        [Header("Initiators & Managers")]
        // Pathfinding and tilemap initiators for setup
        [SerializeField] private TilemapInitiator _tilemapInitiator;
        [SerializeField] private bool _isInitializeTestTileNode = false;
        [SerializeField] private PathfindingInitiator _pathFindingInitiator;

        // Managers for spawners, players, and logging
        [SerializeField] private SpawnerManager _spawnerManager;
        [SerializeField] private PlayerManager _playerManager;

        async void Start()
        {
            BindObjects();

            await SceneManager.LoadSceneAsync("Battleground_Level", LoadSceneMode.Additive);
            LoggerManager.Instance.LoggerEnvironment.Log("Scene loaded successfully. Starting game initialization.", this);

            await InitializeObjects();
            LoggerManager.Instance.LoggerEnvironment.Log("Objects initialized successfully. Creating game objects.", this);

            await CreateObjects();
            LoggerManager.Instance.LoggerEnvironment.Log("Game objects created successfully. Preparing game.", this);

            await PrepareGame();
            LoggerManager.Instance.LoggerEnvironment.Log("Game prepared successfully. Beginning game.", this);

            await BeginGame();
        }

        void OnDisable()
        {
            _playerManager.DisableGameInputReader();
        }

        private void BindObjects()
        {
            _mainCamera = Instantiate(_mainCamera);
            _cinemachineCamera = Instantiate(_cinemachineCamera);
            _tilemapInitiator = Instantiate(_tilemapInitiator);
            _pathFindingInitiator = Instantiate(_pathFindingInitiator);
            _spawnerManager = Instantiate(_spawnerManager);
            _playerManager = Instantiate(_playerManager);
        }

        private async UniTask InitializeObjects()
        {
            _tilemapInitiator.Initialize(_isInitializeTestTileNode);
            _pathFindingInitiator.Initialize();
            _playerManager.EnableGameInputReader();

            await UniTask.Yield();
        }

        private async UniTask CreateObjects()
        {
            _playerManager.InitializePlayer();
            _spawnerManager.InitializeSpawners();

            await UniTask.Yield();
        }

        private async UniTask PrepareGame()
        {
            _cameraTargetSingleton = Instantiate(_cameraTargetSingleton);
            _cameraTargetSingleton.TrackingTarget = _playerManager.PlayerCharacter.transform;
            _cinemachineCamera.Target.TrackingTarget = _cameraTargetSingleton.TrackingTarget;

            await UniTask.Yield();
        }

        private async UniTask BeginGame()
        {
            // Additional game start logic can be added here if needed
            LoggerManager.Instance.LoggerEnvironment.Log("Game initialization complete. Starting the game.", this);

            await UniTask.Yield();
        }
    }
}
