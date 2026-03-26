using Assets.Scripts.CameraScripts;
using Assets.Scripts.Entities.Player;
using Assets.Scripts.ScriptableObjects;
using Assets.Scripts.Services;
using Assets.Scripts.Systems.PathFinding.DOTS_PathFinding;
using Assets.Scripts.Systems.Spawners;
using Unity.Cinemachine;
using UnityEngine;
using VContainer;
using VContainer.Unity;

namespace Assets.Scripts.Systems
{
    /// <summary>
    /// GameLifetimeScope serves as the root lifetime scope for the game's dependency injection (DI) container, responsible for registering
    /// </summary>
    /// <remarks>This class is responsible for setting up scoped dependencies required during the game's
    /// execution, including camera systems, tilemap and pathfinding initiators, and player and spawner managers.
    /// Components are registered to ensure they are instantiated per game lifetime scope. Use this class as the root
    /// scope for game-specific dependency resolution.</remarks>
    public class GameLifetimeScope : LifetimeScope
    {
        [Header("Configuration")]
        [SerializeField] private string _sceneName;
        [SerializeField] private GameConfigSO _gameConfig;
        [SerializeField] private LoggerServiceConfigSO _loggerConfig;

        [Header("Camera References")]
        [SerializeField] private Camera _mainCameraPrefab;
        [SerializeField] private CinemachineCamera _cinemachineCameraPrefab;
        [SerializeField] private CameraTargetSingleton _cameraTargetPrefab;

        [Header("Initiators & Managers")]
        // Pathfinding and tilemap initiators for setup
        [SerializeField] private TilemapInitiator _tilemapInitiatorPrefab;
        [SerializeField] private PathfindingInitiator _pathFindingInitiatorPrefab;
        // Managers for spawners, players
        [SerializeField] private SpawnerManager _spawnerManagerPrefab;
        [SerializeField] private PlayerManager _playerManagerPrefab;

        protected override void Configure(IContainerBuilder builder)
        {
            // Register the GameConfigSO as a singleton to be shared across the entire game
            builder.RegisterInstance(_gameConfig);
            builder.RegisterInstance(_loggerConfig);

            // Register prefabs as scoped components to ensure they are instantiated for each lifetime scope
            builder.RegisterComponentInNewPrefab(_mainCameraPrefab, Lifetime.Scoped);
            builder.RegisterComponentInNewPrefab(_cinemachineCameraPrefab, Lifetime.Scoped);
            builder.RegisterComponentInNewPrefab(_cameraTargetPrefab, Lifetime.Scoped);

            builder.RegisterComponentInNewPrefab(_tilemapInitiatorPrefab, Lifetime.Scoped);
            builder.RegisterComponentInNewPrefab(_pathFindingInitiatorPrefab, Lifetime.Scoped);

            builder.RegisterComponentInNewPrefab(_spawnerManagerPrefab, Lifetime.Scoped);
            builder.RegisterComponentInNewPrefab(_playerManagerPrefab, Lifetime.Scoped);

            // Register LoggerService as a singleton to be shared across the entire game
            builder.Register<LoggerService>(Lifetime.Singleton).AsImplementedInterfaces();

            // Register async Entry Point
            builder.RegisterEntryPoint<GameInitiator>().WithParameter("sceneName", _sceneName);
        }
    }
}
