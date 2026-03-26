using Assets.Scripts.Services;
using Assets.Scripts.Systems.TaskSetupCleanup.TaskHandlers;
using UnityEngine;
using VContainer;

namespace Assets.Scripts.Systems.PathFinding.DOTS_PathFinding
{
    /// <summary>
    /// Initializes and configures pathfinding components when the Unity scene starts.
    /// </summary>
    /// <remarks>Attach this component to a GameObject to ensure that pathfinding setup is performed
    /// automatically during the scene's initialization phase. This class is intended to be used within Unity projects
    /// that require pathfinding functionality.</remarks>
    public class PathfindingInitiator : MonoBehaviour
    {
        private ITaskHandler _pathfindingSetupHandler;

        // DI logger reference
        private ILoggerService _logger;
        private TilemapInitiator _tilemapInitiator;

        void Awake()
        {
            _pathfindingSetupHandler = new TaskHandler();
        }

        [Inject]
        public void Construct(ILoggerService logger, TilemapInitiator tilemapInitiator)
        {
            _logger = logger;
            _tilemapInitiator = tilemapInitiator;
        }

        public void Initialize()
        {
            _pathfindingSetupHandler.SetNext(new PathfindingSetupHandler(_tilemapInitiator));
            _pathfindingSetupHandler.Handle();

            _logger.Log(LoggerType.System, "PathfindingInitiator: Pathfinding setup completed.", this);
        }
    }
}
