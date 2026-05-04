namespace Comharte.Utils.AsyncTransit.Dispatcher;

internal class AsyncTransitDispatcher : IAsyncTransitDispatcher
{
    private readonly IEnumerable<IAsyncTransitDispatcherAdapter> _adapters;

    private readonly AsyncTransitRouteMapping _routeMapping;

    public AsyncTransitDispatcher(IEnumerable<IAsyncTransitDispatcherAdapter> adapters, AsyncTransitRouteMapping routeMapping)
    {
        _adapters = adapters;
        _routeMapping = routeMapping;
    }

    public async Task<AsyncTransitDispatcherResult<TKey>> TrySend<TKey, TAsyncRequest>(Queue<TAsyncRequest> requestes, CancellationToken cancellationToken)
        where TKey : notnull
        where TAsyncRequest : IAsyncTransitRequest<TKey>
    {
        var adaptersPartitions = new AsyncTransitDispatcherPartitions<TKey, TAsyncRequest>(requestes, _routeMapping, _adapters);

        var resultBuilder = new AsyncTransitDispatcherResultBuilder<TKey>(requestes.Select(r => r.Key))
            .AddFailureTransitPathNotFound(adaptersPartitions.MappingNotFound)
            .AddFailureTransitAdapterNotFound(adaptersPartitions.AdapterNotFound);

        var dispatchTasks = adaptersPartitions.SelectMany(adp => adp.Value.Select(partition => adp.Key.Dispatch(partition.Key, partition.Value, resultBuilder, cancellationToken)));

        await Task.WhenAll(dispatchTasks);

        return resultBuilder.Build();
    }
}