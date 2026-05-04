namespace Comharte.Tests.Unit.Comharte.Core.Threading;

public class TaskHandlerFactoryTests
{
    [Fact]
    public async Task CreateFireAndForget_CreatesTaskHandler()
    {
        // Arrange
        var mockLogger = new Mock<ILogger>();
        var cancellationToken = CancellationToken.None;
        var factory = new TaskHandlerFactory(cancellationToken, mockLogger.Object);
        var actionExecuted = false;

        // Act
        var taskHandler = factory.CreateFireAndForget(_ =>
        {
            actionExecuted = true;
            return Task.CompletedTask;
        });

        await Task.Delay(100);

        // Assert
        Assert.NotNull(taskHandler);
        Assert.True(actionExecuted);
    }

    [Fact]
    public async Task CreateWorkerInterval_CreatesTaskHandlerWithInterval()
    {
        // Arrange
        var mockLogger = new Mock<ILogger>();
        var cancellationToken = CancellationToken.None;
        var factory = new TaskHandlerFactory(cancellationToken, mockLogger.Object);
        var actionExecutedCount = 0;

        // Act
        var taskHandler = factory.CreateWorkerInterval(_ =>
        {
            actionExecutedCount++;
            return Task.CompletedTask;
        }, TimeSpan.FromMilliseconds(100));

        await Task.Delay(1000);
        taskHandler.Stop();

        // Assert
        Assert.NotNull(taskHandler);
        Assert.True(actionExecutedCount >= 2);
    }

    [Fact]
    public void Exists_ReturnsTrue_WhenTaskHandlerExists()
    {
        // Arrange
        var mockLogger = new Mock<ILogger>();
        var cancellationToken = CancellationToken.None;
        var factory = new TaskHandlerFactory(cancellationToken, mockLogger.Object);
        var uniqueIdentifier = "TestTask";

        factory.CreateWorkerInterval(_ => Task.CompletedTask, TimeSpan.FromSeconds(1), options =>
        {
            options.StartImmediately = false;
            options.UniqueIdentifier = uniqueIdentifier;
        });

        // Act
        var exists = factory.Exists(uniqueIdentifier);

        // Assert
        Assert.True(exists);
    }

    [Fact]
    public void Exists_ReturnsFalse_WhenTaskHandlerDoesNotExist()
    {
        // Arrange
        var mockLogger = new Mock<ILogger>();
        var cancellationToken = CancellationToken.None;
        var factory = new TaskHandlerFactory(cancellationToken, mockLogger.Object);
        var uniqueIdentifier = "TestTask";

        factory.CreateWorkerInterval(_ => Task.CompletedTask, TimeSpan.FromSeconds(1), optionsBuilder => optionsBuilder.StartImmediately = false);

        // Act
        var exists = factory.Exists($"DoNotExisits{uniqueIdentifier}");

        // Assert
        Assert.False(exists);
    }

    [Fact]
    public void Create_ThrowsException_WhenTaskHandlerWithSameNameExists()
    {
        // Arrange
        var mockLogger = new Mock<ILogger>();
        var cancellationToken = CancellationToken.None;
        var factory = new TaskHandlerFactory(cancellationToken, mockLogger.Object);
        var uniqueIdentifier = "TestTask";

        factory.CreateWorkerInterval(_ => Task.CompletedTask, TimeSpan.FromSeconds(1), optionsBuilder =>
        {
            optionsBuilder.StartImmediately = false;
            optionsBuilder.UniqueIdentifier = uniqueIdentifier;
        });

        // Act & Assert
        Assert.Throws<InvalidOperationException>(() =>
             factory.CreateWorkerInterval(_ => Task.CompletedTask, TimeSpan.FromSeconds(1), optionsBuilder =>
             {
                 optionsBuilder.StartImmediately = false;
                 optionsBuilder.UniqueIdentifier = uniqueIdentifier;
             }));
    }

    [Fact]
    public async Task TaskHandlerExecutionCompletedCallback_RemovesTaskHandlerFromActiveHandlers()
    {
        // Arrange
        var mockLogger = new Mock<ILogger>();
        var cancellationToken = CancellationToken.None;
        var factory = new TaskHandlerFactory(cancellationToken, mockLogger.Object);
        var uniqueIdentifier = "TestTask";

        var taskHandler = factory.CreateFireAndForget(_ => Task.CompletedTask, options => options.UniqueIdentifier = uniqueIdentifier);
        
        // Act
        await Task.Delay(100); // Allow time for the task to complete
        var exists = factory.Exists(uniqueIdentifier);

        // Assert
        Assert.False(exists);
    }

    [Fact]
    public async Task CleanUp_DisposesCompletedTaskHandlers()
    {
        // Arrange
        var mockLogger = new Mock<ILogger<TaskHandlerFactoryContext.Threading>>();
        var cancellationTokenSource = new CancellationTokenSource();
        var mockHostLifetime = new Mock<IHostApplicationLifetime>();
        mockHostLifetime.Setup(x => x.ApplicationStopping).Returns(cancellationTokenSource.Token);
        var context = new TaskHandlerFactoryContext(mockHostLifetime.Object, mockLogger.Object)
        {
            CleanUpTaskInterval = TimeSpan.FromMilliseconds(100)
        };

        var factory = new TaskHandlerFactory(context);
        var uniqueIdentifier = "TestTask";

        var taskHandler = factory.CreateFireAndForget(_ => Task.CompletedTask, options => options.UniqueIdentifier = uniqueIdentifier);

        // Act
        await Task.Delay(500); // Allow time for the task to complete

        // Assert
        Assert.False(factory.Exists(uniqueIdentifier));
    }
}