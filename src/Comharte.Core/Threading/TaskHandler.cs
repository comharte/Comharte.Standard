namespace Comharte.Core.Threading;

internal class TaskHandler : ITaskHandler
{
    private readonly string _id;

    private readonly Func<CancellationToken, Task> _delegatedTask;

    private readonly CancellationTokenSource _cancellationTokenSource;

    private readonly IScheduler _scheduler;

    private readonly ILogger _logger;

    private readonly Action<TaskHandler> _executionCompletedCallback;

    private readonly Task _handlerExecution;

    public TaskHandler(Func<CancellationToken, Task> delegatedTask,
        CancellationToken cancellationToken,
        IScheduler scheduler,
        Action<TaskHandler> executionCompletedCallback,
        ILogger logger,
        string? id = null)
    {
        _id = id ?? Guid.NewGuid().ToString();
        _delegatedTask = delegatedTask;
        _cancellationTokenSource = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        _scheduler = scheduler;
        _executionCompletedCallback = executionCompletedCallback;
        _logger = logger;
        _handlerExecution = new Task(Execution, _cancellationTokenSource.Token, TaskCreationOptions.LongRunning);
    }

    public string Id => _id;

    public void Dispose()
    {
        _cancellationTokenSource.Dispose();
        _handlerExecution.Dispose();
    }

    public void Start()
    {
        _handlerExecution.Start();
    }

    public void Stop()
    {
        _cancellationTokenSource.Cancel();
    }

    private async void Execution()
    {
        try
        {
            while (!_cancellationTokenSource.Token.IsCancellationRequested
                && _scheduler.ActiveScheduling)
            {
                try
                {
                    await _delegatedTask(_cancellationTokenSource.Token);

                    await _scheduler.Delay(_cancellationTokenSource.Token);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "An error occurred in TaskHandler: {TaskHandlerName}", _id);

                    await _scheduler.DelayOnException(ex, _cancellationTokenSource.Token);
                }
            }
        }
        catch (TaskCanceledException)
        {
            // Ignore cancellation exceptions
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An unexpected error occurred in TaskHandler: {TaskHandlerName}", _id);
        }

        _logger.LogInformation("TaskHandler {TaskHandlerName} has completed execution.", _id);
        _executionCompletedCallback(this);
    }
}