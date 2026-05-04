namespace Comharte.Utils.AsyncTransit.Routes;

public interface IAsyncTransitRouteMappingBuilder
{
    public IReadOnlyCollection<AsyncTransitRoute> Build();
}

public abstract class AsyncTransitRouteMappingBuilder : IAsyncTransitRouteMappingBuilder
{
    private readonly List<AsyncTransitRoute> _routes = [];

    private bool _sealed = false;

    public IReadOnlyCollection<AsyncTransitRoute> Build()
    {
        _sealed = true;
        return _routes.AsReadOnly();
    }

    private void AddRouteIfNotSealed(AsyncTransitRoute route)
    {
        if (_sealed)
        {
            throw new InternalServiceCriticalException("Route mapping has been built and it's sealed");
        }
        _routes.Add(route);
    }

    public void Add(AsyncTransitRoute route)
        => AddRouteIfNotSealed(route);

    public void Add(string requestType, AsyncTransitRouteType type, string transitPath, bool isOptional = false)
        => AddRouteIfNotSealed(new AsyncTransitRoute(requestType, new AsyncTransitRoutePath(type, isOptional, transitPath)));

    public void Add(string requestType, AsyncTransitRouteType type, AsyncTransitWellKnownPath knownPath, bool isOptional = false)
        => AddRouteIfNotSealed(new AsyncTransitRoute(requestType, new AsyncTransitRoutePath(type, isOptional, knownPath)));

    public void Add<TRequestType>(AsyncTransitRouteType type, string transitPath, bool isOptional = false)
        => AddRouteIfNotSealed(new AsyncTransitRoute<TRequestType>(new AsyncTransitRoutePath(type, isOptional, transitPath)));

    public void Add<TRequestType>(AsyncTransitRouteType type, AsyncTransitWellKnownPath knownPath, bool isOptional = false)
        => AddRouteIfNotSealed(new AsyncTransitRoute<TRequestType>(new AsyncTransitRoutePath(type, isOptional, knownPath)));
}