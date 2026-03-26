using Assets.Scripts.Systems.PathFinding.DOTS_PathFinding;
using Assets.Scripts.Systems.TaskSetupCleanup.Tasks;

namespace Assets.Scripts.Systems.TaskSetupCleanup.TaskHandlers
{
    public class PathfindingSetupHandler : TaskHandler
    {
        private ITask _pathFindingSetupTask;

        private TilemapInitiator _tilemapInitiator;

        public PathfindingSetupHandler(TilemapInitiator tilemapInitiator)
        {
            _tilemapInitiator = tilemapInitiator;
        }

        public override void Handle()
        {
            // Initialize the pathfinding setup tasks
            _pathFindingSetupTask = new TaskRoot();
            _pathFindingSetupTask.SetNext(new CreateTilemapBlobAssetTask(_tilemapInitiator));
            _pathFindingSetupTask.SetNext(new InitializePathSyncDataTask());
            _pathFindingSetupTask.Execute();

            // Call the next handler in the chain
            base.Handle();
        }
    }

    public class PathfindingCleanupHandler : TaskHandler
    {
        private ITask _pathFindingDisposeTask;
        public override void Handle()
        {
            // Initialize the pathfinding dispose tasks
            _pathFindingDisposeTask = new TaskRoot();
            _pathFindingDisposeTask.SetNext(new DisposeTilemapBlobAssetTask());
            _pathFindingDisposeTask.SetNext(new DisposePathSyncDataTask());
            _pathFindingDisposeTask.Execute();

            // Call the next handler in the chain
            base.Handle();
        }
    }
}
