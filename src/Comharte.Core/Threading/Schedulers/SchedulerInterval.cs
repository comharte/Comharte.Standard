namespace Comharte.Core.Threading.Schedulers;

public class SchedulerInterval : IScheduler
{
    public const int MIN_INTERVAL_MS = 100;

    public const int MAX_INTERVAL_MS = 86_400_000; // 24 hours

    public const int MAX_EXCEPTION_DELAY = 43_200_000; // 12 hours

    public const int DEFAULT_EXCEPTION_DELAY_WEIGHT = 1000;

    private readonly TimeSpan _interval;

    private readonly int _exceptionDelayWeight;

    private int _consecutiveFailures;

    public SchedulerInterval(TimeSpan interval, int exceptionDelayWeight = DEFAULT_EXCEPTION_DELAY_WEIGHT)
    {
        if (interval.TotalMilliseconds < MIN_INTERVAL_MS || interval.TotalMilliseconds > MAX_INTERVAL_MS)
        {
            throw new ArgumentOutOfRangeException(nameof(interval), $"Interval must be between {MIN_INTERVAL_MS} ms and {MAX_INTERVAL_MS} ms.");
        }
        _consecutiveFailures = 0;
        _exceptionDelayWeight = exceptionDelayWeight;
        _interval = interval;
    }

    public SchedulerInterval(int intervalInMilliseconds, int exceptionDelayWeight = DEFAULT_EXCEPTION_DELAY_WEIGHT)
        : this(TimeSpan.FromMilliseconds(intervalInMilliseconds), exceptionDelayWeight)
    { }

    public bool ActiveScheduling => true;

    private static int GetFibonacci(int n)
        => (n <= 1)
            ? n
            : GetFibonacci(n - 1) + GetFibonacci(n - 2);

    public Task Delay(CancellationToken cancellationToken)
    {
        _consecutiveFailures = 0;
        return Task.Delay(GetNextDelay(), cancellationToken);
    }

    public Task DelayOnException(Exception exception, CancellationToken cancellationToken)
    {
        _consecutiveFailures++;
        return Task.Delay(GetNextDelay(), cancellationToken);
    }

    public TimeSpan GetNextDelay()
    {
        if (_consecutiveFailures == 0)
        {
            return _interval;
        }
        else
        {
            var delayMilliseconds = Math.Min(MAX_EXCEPTION_DELAY, GetFibonacci(_consecutiveFailures) * _exceptionDelayWeight);
            return _interval + TimeSpan.FromMilliseconds(delayMilliseconds);
        }
    }
}