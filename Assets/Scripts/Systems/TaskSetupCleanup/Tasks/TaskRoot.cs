namespace Assets.Scripts.Systems.TaskSetupCleanup.Tasks
{
    // the root task act as the starting point for the task chain
    public class TaskRoot : ITask
    {
        private ITask _nextTaskHandler;

        public void SetNext(ITask nextTaskHandler)
        {
            if (_nextTaskHandler != null)
                _nextTaskHandler.SetNext(nextTaskHandler);
            else
                _nextTaskHandler = nextTaskHandler;
        }
        public virtual void Execute()
        {
            _nextTaskHandler?.Execute();
        }
    }
}
