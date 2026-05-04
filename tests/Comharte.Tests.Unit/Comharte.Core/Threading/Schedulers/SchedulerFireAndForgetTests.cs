namespace Comharte.Tests.Unit.Comharte.Core.Threading.Schedulers;

public class SchedulerFireAndForgetTests
{

    [Fact]
    public void ActiveScheduling_IsTrue_Initially()
    {
        // Arrange
        var scheduler = new SchedulerFireAndForget();

        // Act
        var isActive = scheduler.ActiveScheduling;

        // Assert
        Assert.True(isActive);
    }

    [Fact]
    public async Task Delay_SetsActiveSchedulingToFalse()
    {
        // Arrange
        var scheduler = new SchedulerFireAndForget();
        var cancellationToken = CancellationToken.None;

        // Act
        await scheduler.Delay(cancellationToken);

        // Assert
        Assert.False(scheduler.ActiveScheduling);
    }

    [Fact]
    public async Task DelayOnException_SetsActiveSchedulingToFalse()
    {
        // Arrange
        var scheduler = new SchedulerFireAndForget();
        var cancellationToken = CancellationToken.None;
        var exception = new Exception("Test exception");

        // Act
        await scheduler.DelayOnException(exception, cancellationToken);

        // Assert
        Assert.False(scheduler.ActiveScheduling);
    }

    [Fact]
    public void Delay_CompletesTaskImmediately()
    {
        // Arrange
        var scheduler = new SchedulerFireAndForget();
        var cancellationToken = CancellationToken.None;

        // Act
        var delayTask = scheduler.Delay(cancellationToken);

        // Assert
        Assert.True(delayTask.IsCompleted);
    }

    [Fact]
    public void DelayOnException_CompletesTaskImmediately()
    {
        // Arrange
        var scheduler = new SchedulerFireAndForget();
        var cancellationToken = CancellationToken.None;
        var exception = new Exception("Test exception");

        // Act
        var delayTask = scheduler.DelayOnException(exception, cancellationToken);

        // Assert
        Assert.True(delayTask.IsCompleted);
    }
}
