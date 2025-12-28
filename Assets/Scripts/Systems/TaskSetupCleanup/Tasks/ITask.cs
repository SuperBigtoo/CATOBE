namespace Assets.Scripts.Systems.TaskSetupCleanup.Tasks
{
    public interface ITask
    {
        void SetNext(ITask nextTaskHandler);
        void Execute();
    }
}
