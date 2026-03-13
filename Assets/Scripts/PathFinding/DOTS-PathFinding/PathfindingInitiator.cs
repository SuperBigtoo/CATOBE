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
    public class PathfindingInitiator : MonoBehaviour
    {
        private ITaskHandler _pathfindingSetupHandler;

        void Awake()
        {
            _pathfindingSetupHandler = new TaskHandler();
        }

        public void Initialize()
        {
            _pathfindingSetupHandler.SetNext(new PathfindingSetupHandler());
            _pathfindingSetupHandler.Handle();

            LoggerManager.Instance.LoggerSystem.Log("PathfindingInitiator: Pathfinding setup completed.", this);
        }
    }
}
