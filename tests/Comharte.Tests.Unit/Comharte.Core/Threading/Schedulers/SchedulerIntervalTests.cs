namespace Comharte.Tests.Unit.Comharte.Core.Threading.Schedulers;

public class SchedulerIntervalTests
{
    private static SchedulerInterval CreateSchedulerInterval(TimeSpan interval, int exceptionDelayWeight, int initConsecutiveFailures)
    {
        var scheduler = new SchedulerInterval(interval, exceptionDelayWeight);
        var consecutiveFailuresField = typeof(SchedulerInterval).GetField("_consecutiveFailures", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
        consecutiveFailuresField!.SetValue(scheduler, initConsecutiveFailures);
        return scheduler;
    }

    [Fact]
    public void GetNextDelay_ReturnsInterval_WhenNoFailures()
    {
        var interval = TimeSpan.FromSeconds(10);
        var scheduler = CreateSchedulerInterval(interval, 1000, 0);

        var delay = scheduler.GetNextDelay();

        Assert.Equal(interval, delay);
    }

    [Theory]
    [InlineData(1, 1000, 1000)]   // Fibonacci(1) = 1
    [InlineData(2, 1000, 1000)]   // Fibonacci(2) = 1
    [InlineData(3, 1000, 2000)]   // Fibonacci(3) = 2
    [InlineData(5, 500, 2500)]    // Fibonacci(5) = 5
    public void GetNextDelay_ReturnsIntervalPlusWeightedFibonacci(int failures, int weight, int expectedMs)
    {
        var interval = TimeSpan.FromSeconds(5);
        var scheduler = CreateSchedulerInterval(interval, weight, failures);

        var delay = scheduler.GetNextDelay();

        var expectedDelay = interval + TimeSpan.FromMilliseconds(expectedMs);
        Assert.Equal(expectedDelay, delay);
    }

    [Fact]
    public void GetNextDelay_CapsExceptionDelayAtMax()
    {
        var interval = TimeSpan.FromSeconds(1);
        var scheduler = CreateSchedulerInterval(interval, 10_000_000, 10); // Large weight, high failures

        var delay = scheduler.GetNextDelay();

        var cappedDelay = interval + TimeSpan.FromMilliseconds(SchedulerInterval.MAX_EXCEPTION_DELAY);
        Assert.Equal(cappedDelay, delay);
    }
}
