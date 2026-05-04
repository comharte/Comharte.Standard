namespace Comharte.Core.Cache.InMemory.FactoryCache;

internal class FactoryCacheDisposer<TComponent>
{
    private static Task Dispose(object component)
    {
        ((IDisposable)component).Dispose();
        return Task.CompletedTask;
    }

    private static async Task DisposeAsync(object component)
    {
        await ((IAsyncDisposable)component).DisposeAsync();
    }

    private static Task DisposeEmpty(object component)
    {
        return Task.CompletedTask;
    }

    private readonly ConcurrentQueue<TComponent> _componentsToDispose = [];

    private Func<object, Task> _dispoer;

    private Task _disposerTask;

    private readonly TimeSpan _disposeInterval;

    private readonly CancellationToken _cancellationToken;

    public FactoryCacheDisposer(TimeSpan disposeInterval, CancellationToken cancellationToken)
    {
        _disposeInterval = disposeInterval;
        _cancellationToken = cancellationToken;

        if (typeof(IAsyncDisposable).IsAssignableFrom(typeof(TComponent)))
        {
            _dispoer = DisposeAsync;
        }
        else if (typeof(IDisposable).IsAssignableFrom(typeof(TComponent)))
        {
            _dispoer = Dispose;
        }
        else
        {
            _dispoer = DisposeEmpty;
        }

        _disposerTask = new Task(async () => await Dispose(), cancellationToken, TaskCreationOptions.LongRunning);
        _disposerTask.Start();
    }

    public int ComponentCount => _componentsToDispose.Count;

    public void Add(TComponent component)
    {
        lock (_componentsToDispose)
        {
            _componentsToDispose.Enqueue(component);
        }
    }

    private async Task Dispose()
    {
        while (!_cancellationToken.IsCancellationRequested)
        {
            while (_componentsToDispose.TryDequeue(out var component)
                && component != null)
            {
                await _dispoer(component);
            }

            await DisposeDelay();
        }
    }

    private async Task DisposeDelay()
    {
        try
        {
            await Task.Delay(_disposeInterval, _cancellationToken);
        }
        catch (TaskCanceledException)
        {
            // Ignore cancellation
        }
    }
}