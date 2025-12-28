namespace Assets.Scripts.Systems.TaskSetupCleanup.TaskHandlers
{
    public interface ITaskHandler
    {
        void SetNext(ITaskHandler nextStartupHandler);
        void Handle();
    }
}
