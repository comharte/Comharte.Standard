namespace Comharte.Tests.Unit.Comharte.Core.Threading;

public class TaskHandlerTests
{
    private sealed class TestTaskContext
    {
        public CancellationTokenSource CancellationTokenSource { get; } = new CancellationTokenSource();

        public int ExecutionCount { get; private set; } = 0;

        public int CallbackCount { get; private set; } = 0;

        public Task ExecuteAsync(CancellationToken cancellationToken)
        {
            ExecutionCount++;
            return Task.CompletedTask;
        }

        public void ExecutionCompletedCallback(TaskHandler taskHandler)
        {
            CallbackCount++;
        }
    }

    private (TaskHandler, TestTaskContext) CreateHandlerWithContext(TimeSpan? interval = null, string? name = null)
    {
        var context = new TestTaskContext();

        var handler = new TaskHandler(
            context.ExecuteAsync,
            context.CancellationTokenSource.Token,
            interval.HasValue
                ? new SchedulerInterval(interval.Value)
                : new SchedulerFireAndForget(),
            context.ExecutionCompletedCallback,
            new Mock<ILogger>().Object,
            name
        );

        return (handler, context);
    }


    [Fact]
    public void TaskHandler_InitializesWithCorrectProperties()
    {
        // Arrange
        var name = "testName";
        (var handler, var context) = CreateHandlerWithContext(name: name);

        // Act

        // Assert
        Assert.Equal(name, handler.Id);
    }

    [Fact]
    public async Task TaskHandler_Start_SingleExecution()
    {
        // Arrange
        (var handler, var context) = CreateHandlerWithContext();

        // Act
        handler.Start();
        await Task.Delay(1000);

        // Assert
        Assert.Equal(1, context.ExecutionCount);
        Assert.Equal(1, context.CallbackCount);
    }

    [Fact]
    public async Task TaskHandler_Start_MultipleExecutionAndStops()
    {
        // Arrange
        (var handler, var context) = CreateHandlerWithContext(interval: TimeSpan.FromMilliseconds(200));

        // Act
        handler.Start();
        await Task.Delay(1000);

        handler.Stop();
        var executionCountAfterStop = context.ExecutionCount;
        await Task.Delay(1000);

        // Assert
        Assert.Equal(1, context.CallbackCount);
        Assert.Equal(executionCountAfterStop, context.ExecutionCount);
    }
}