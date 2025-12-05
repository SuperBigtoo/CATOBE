namespace Assets.Scripts.TaskSetupCleanup.TaskHandlers
{
    public interface ITaskHandler
    {
        void SetNext(ITaskHandler nextStartupHandler);
        void Handle();
    }
}
