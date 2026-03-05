using Assets.Scripts.Services;
using Assets.Scripts.Systems.TaskSetupCleanup.TaskHandlers;
using UnityEngine;

namespace Assets.Scripts.PathFinding.DOTS_PathFinding
{
    /// <summary>
    /// Initializes and configures pathfinding components when the Unity scene starts.
    /// </summary>
    /// <remarks>Attach this component to a GameObject to ensure that pathfinding setup is performed
    /// automatically during the scene's initialization phase. This class is intended to be used within Unity projects
    /// that require pathfinding functionality.</remarks>
    public class PathfindingInitializer : MonoBehaviour
    {
        private ITaskHandler _pathfindingSetupHandler;

        void Awake()
        {
            _pathfindingSetupHandler = new TaskHandler();
        }

        void Start()
        {
            LoggerManager.Instance.LoggerSystem.Log("PathfindingInitializer: Starting pathfinding setup.", this);

            _pathfindingSetupHandler.SetNext(new PathfindingSetupHandler());
            _pathfindingSetupHandler.Handle();
        }
    }
}
