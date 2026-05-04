namespace Comharte.Core.Time;

internal class TimeService : ITimeService
{
    private readonly TimeProvider _timeProvider;

    public TimeService(TimeProvider timeProvider)
    {
        _timeProvider = timeProvider;
    }

    public DateTime SystemDate()
        => _timeProvider.SystemDate();
}