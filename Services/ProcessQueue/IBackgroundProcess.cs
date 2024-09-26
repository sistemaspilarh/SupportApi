namespace SupportApi.Services.ProcessQueue
{
    public interface IBackgroundProcess
    {
        void EnqueueTask(Func<CancellationToken, Task> workItem);
        Task<Func<CancellationToken, Task>> DequeueAsync(CancellationToken cancellationToken);
    }
}
