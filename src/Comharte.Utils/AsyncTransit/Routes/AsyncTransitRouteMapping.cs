namespace Comharte.Utils.AsyncTransit.Routes;

internal class AsyncTransitRouteMapping
{
    private readonly ImmutableDictionary<string, ImmutableArray<AsyncTransitRoutePath>> _routePaths;

    public AsyncTransitRouteMapping(IEnumerable<IAsyncTransitRouteMappingBuilder> builders)
    {
        _routePaths = builders.SelectMany(b => b.Build())
            .GroupBy(r => r.RequestType)
            .ToImmutableDictionary(g => g.Key, g => g.Select(r => r.Path).ToImmutableArray());
    }

    public IEnumerable<AsyncTransitRoutePath> GetRoutePaths(string requestType)
        => _routePaths.TryGetValue(requestType, out var paths)
        ? paths
        : [];

    public IEnumerable<AsyncTransitRoutePath> GetRoutePaths<TRequestType>()
        => GetRoutePaths(AsyncTransitRoute<TRequestType>.GetRequestType());

    public IEnumerable<AsyncTransitRoutePath> GetRoutePaths(object request)
        => GetRoutePaths(AsyncTransitRoute.GetRequestType(request));

    public IEnumerable<AsyncTransitRoutePath> GetRoutePaths(Type requestType)
        => GetRoutePaths(AsyncTransitRoute.GetRequestType(requestType));
}