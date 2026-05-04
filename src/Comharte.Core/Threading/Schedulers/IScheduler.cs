namespace Comharte.Core.Threading.Schedulers;

public interface IScheduler
{
    public bool ActiveScheduling { get; }

    public Task Delay(CancellationToken cancellationToken);

    public Task DelayOnException(Exception exception, CancellationToken cancellationToken);
}