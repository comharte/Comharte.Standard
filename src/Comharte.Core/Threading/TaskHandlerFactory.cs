namespace Comharte.Core.Threading;

internal class TaskHandlerFactory : ITaskHandlerFactory
{
    private readonly object _activeTaskHandlersLock;

    private readonly ConcurrentDictionary<string, TaskHandler> _activeTaskHandlers;

    private readonly ConcurrentQueue<TaskHandler> _cleanUpQueue;

    private readonly Task _cleanUpTask;

    private readonly int _cleanUpTaskInterval;

    private readonly CancellationToken _cancellationToken;

    private readonly ILogger _logger;

    public TaskHandlerFactory(CancellationToken cancellationToken, ILogger logger)
    {
        _activeTaskHandlersLock = new();
        _activeTaskHandlers = [];
        _cleanUpQueue = [];
        _cancellationToken = cancellationToken;
        _logger = logger;

        _cleanUpTaskInterval = 30000;
        _cleanUpTask = new Task(CleanUp, _cancellationToken, TaskCreationOptions.LongRunning);
        _cleanUpTask.Start();
    }

    public TaskHandlerFactory(TaskHandlerFactoryContext context)
        : this(context.CancellationToken, context.Logger)
    {
        if (context.CleanUpTaskInterval.HasValue)
        {
            _cleanUpTaskInterval = (int)context.CleanUpTaskInterval.Value.TotalMilliseconds;
        }
    }

    private ITaskHandler CreateFireAndForget(Func<CancellationToken, Task> action, TaskHandlerFactoryOptions options)
        => Create(action, options, new SchedulerFireAndForget());

    public ITaskHandler CreateFireAndForget(Func<CancellationToken, Task> action, Action<TaskHandlerFactoryOptions>? optionsBuilder = null)
        => CreateFireAndForget(action, new TaskHandlerFactoryOptions(optionsBuilder));

    public ITaskHandler CreateFireAndForgetIfNotExists(Func<CancellationToken, Task> action, Action<TaskHandlerFactoryOptions>? optionsBuilder = null)
    {
        lock (_activeTaskHandlersLock)
        {
            var options = new TaskHandlerFactoryOptions(optionsBuilder);

            if (Exists(options.UniqueIdentifier))
            {
                return _activeTaskHandlers[options.UniqueIdentifier];
            }

            return CreateFireAndForget(action, options);
        }
    }

    public ITaskHandler CreateWorkerInterval(Func<CancellationToken, Task> action, TimeSpan interval, Action<TaskHandlerFactoryOptions>? optionsBuilder = null)
        => Create(action, new TaskHandlerFactoryOptions(optionsBuilder), new SchedulerInterval(interval));

    public bool Exists(string uniqueIdentifier)
        => _activeTaskHandlers.ContainsKey(uniqueIdentifier);

    public ITaskHandler Create(Func<CancellationToken, Task> action, TaskHandlerFactoryOptions options, IScheduler scheduler)
    {
        lock (_activeTaskHandlersLock)
        {
            ThrowIfActiveTaskExists(options.UniqueIdentifier);

            var task = new TaskHandler(
                action,
                _cancellationToken,
                scheduler,
                TaskHandlerExecutionCompletedCallback,
                _logger,
                options.UniqueIdentifier);

            if (options.StartImmediately)
            {
                task.Start();
            }

            return _activeTaskHandlers[options.UniqueIdentifier] = task;
        }
    }

    private void TaskHandlerExecutionCompletedCallback(TaskHandler handler)
    {
        _activeTaskHandlers.TryRemove(handler.Id, out _);
        _cleanUpQueue.Enqueue(handler);
    }

    private async void CleanUp()
    {
        while (!_cancellationToken.IsCancellationRequested)
        {
            try
            {
                while (!_cleanUpQueue.IsEmpty &&
                    _cleanUpQueue.TryDequeue(out var handler))
                {
                    handler.Dispose();
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during TaskHandler cleanup.");
            }

            await Task.Delay(30000, _cancellationToken);
        }
    }

    private void ThrowIfActiveTaskExists(string uniqueIdentifier)
    {
        if (Exists(uniqueIdentifier))
        {
            throw new InvalidOperationException($"A TaskHandler with the name '{uniqueIdentifier}' already exists.");
        }
    }
}