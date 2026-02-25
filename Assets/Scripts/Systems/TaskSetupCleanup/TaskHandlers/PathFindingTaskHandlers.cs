using Assets.Scripts.Systems.TaskSetupCleanup.Tasks;

namespace Assets.Scripts.Systems.TaskSetupCleanup.TaskHandlers
{
    public class PathfindingSetupHandler : TaskHandler
    {
        private ITask _pathFindingSetupTask;

        public override void Handle()
        {
            // Initialize the pathfinding setup tasks
            _pathFindingSetupTask = new TaskRoot();
            _pathFindingSetupTask.SetNext(new CreateTilemapBlobAssetTask());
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
