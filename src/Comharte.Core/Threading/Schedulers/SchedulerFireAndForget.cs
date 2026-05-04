
namespace Comharte.Core.Threading.Schedulers;

public class SchedulerFireAndForget : IScheduler
{
    private bool _activeScheduling;

    public SchedulerFireAndForget()
    {
        _activeScheduling = true;
    }
    
    public bool ActiveScheduling => _activeScheduling;

    private Task Complete()
    {
        _activeScheduling = false;
        return Task.CompletedTask;
    }

    public Task Delay(CancellationToken cancellationToken) => Complete();

    public Task DelayOnException(Exception exception, CancellationToken cancellationToken) => Complete();
}