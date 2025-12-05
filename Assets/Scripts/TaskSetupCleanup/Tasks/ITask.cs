namespace Assets.Scripts.TaskSetupCleanup.Tasks
{
    public interface ITask
    {
        void SetNext(ITask nextTaskHandler);
        void Execute();
    }
}
