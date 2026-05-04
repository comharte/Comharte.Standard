namespace Comharte.Utils.AsyncTransit.Dispatcher;

internal class AsyncTransitDispatcherPartitions<TKey, TAsyncRequest> : Dictionary<IAsyncTransitDispatcherAdapter, Dictionary<AsyncTransitRoutePath, Queue<TAsyncRequest>>>
    where TKey : notnull
    where TAsyncRequest : IAsyncTransitRequest<TKey>
{
    private readonly AsyncTransitRouteMapping _routeMapping;
    private readonly IEnumerable<IAsyncTransitDispatcherAdapter> _adapters;
    private readonly List<TKey> _mappingNotFound;
    private readonly List<TKey> _adapterNotFound;

    public AsyncTransitDispatcherPartitions(Queue<TAsyncRequest> requestes, AsyncTransitRouteMapping routeMapping, IEnumerable<IAsyncTransitDispatcherAdapter> adapters)
    {
        _mappingNotFound = [];
        _adapterNotFound = [];

        _routeMapping = routeMapping;
        _adapters = adapters;

        Build(requestes);
    }

    public IReadOnlyCollection<TKey> MappingNotFound => _mappingNotFound;

    public IReadOnlyCollection<TKey> AdapterNotFound => _adapterNotFound;

    private void Build(Queue<TAsyncRequest> requestes)
    {
        while (requestes.TryDequeue(out var request))
        {
            Build(request);
        }
    }

    private void Build(TAsyncRequest request)
    {
        var mappings = _routeMapping.GetRoutePaths(request.Metadata.RequestType);

        if (!mappings.Any())
        {
            _mappingNotFound.Add(request.Key);
        }

        foreach (var path in mappings)
        {
            Build(request, path);
        }
    }

    private void Build(TAsyncRequest request, AsyncTransitRoutePath path)
    {
        var adapters = _adapters.Where(a => a.CanHandle(path));

        if (!adapters.Any())
        {
            _adapterNotFound.Add(request.Key);
        }

        foreach (var qualifiedAdapter in adapters)
        {
            Add(request, path, qualifiedAdapter);
        }
    }

    private void Add(TAsyncRequest request, AsyncTransitRoutePath path, IAsyncTransitDispatcherAdapter qualifiedAdapter)
    {
        if (!TryGetValue(qualifiedAdapter, out var adapterPartition))
        {
            adapterPartition = [];
            Add(qualifiedAdapter, adapterPartition);
        }

        if (!adapterPartition.TryGetValue(path, out var routePartition))
        {
            routePartition = new Queue<TAsyncRequest>();
            adapterPartition.Add(path, routePartition);
        }

        routePartition.Enqueue(request);
    }
}