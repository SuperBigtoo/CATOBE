namespace Assets.Scripts.Systems.TaskSetupCleanup.TaskHandlers
{
    // Base Task Handler act as the root handler for the handler chain
    public class TaskHandler : ITaskHandler
    {
        private ITaskHandler _nextSetupHandler;

        public void SetNext(ITaskHandler nextStartupHandler)
        {
            if (_nextSetupHandler != null)
                _nextSetupHandler.SetNext(nextStartupHandler);
            else
                _nextSetupHandler = nextStartupHandler;
        }

        public virtual void Handle()
        {
            _nextSetupHandler?.Handle();
        }
    }
}
