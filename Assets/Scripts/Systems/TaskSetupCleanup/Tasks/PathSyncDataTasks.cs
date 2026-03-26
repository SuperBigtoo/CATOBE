using Assets.Scripts.Systems.PathFinding.DOTS_PathFinding;

namespace Assets.Scripts.Systems.TaskSetupCleanup.Tasks
{
    public class InitializePathSyncDataTask : TaskRoot
    {
        public override void Execute()
        {
            // Initialize Path Sync Data Bridge after creating mobs that need pathfinding
            PathSyncDataBridge.Instance?.Initialze();

            // Call the next task
            base.Execute();
        }
    }

    public class DisposePathSyncDataTask : TaskRoot
    {
        public override void Execute()
        {
            // Dispose Path Sync Data Bridge to clean up resources
            PathSyncDataBridge.Instance?.Clear();

            // Call the next task
            base.Execute();
        }
    }
}
