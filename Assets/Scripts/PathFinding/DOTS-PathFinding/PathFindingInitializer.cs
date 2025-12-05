using Assets.Scripts.TaskSetupCleanup.TaskHandlers;
using UnityEngine;

namespace Assets.Scripts.PathFinding.DOTS_PathFinding
{
    public class PathFindingInitializer : MonoBehaviour
    {
        private ITaskHandler _pathFindingSetupHandler;

        void Awake()
        {
            _pathFindingSetupHandler = new TaskHandler();
        }

        void Start()
        {
            _pathFindingSetupHandler.SetNext(new PathFindingSetupHandler());
            _pathFindingSetupHandler.Handle();
        }
    }
}
