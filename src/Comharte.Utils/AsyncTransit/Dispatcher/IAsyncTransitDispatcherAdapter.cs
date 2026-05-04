namespace Comharte.Utils.AsyncTransit.Dispatcher;

public interface IAsyncTransitDispatcherAdapter
{
    public bool CanHandle(AsyncTransitRoutePath routePath);

    public Task Dispatch<TKey, TAsyncRequest>(AsyncTransitRoutePath routePath, Queue<TAsyncRequest> requestes, AsyncTransitDispatcherResultBuilder<TKey> resultBuilder, CancellationToken cancellationToken)
        where TKey : notnull
        where TAsyncRequest : IAsyncTransitRequest<TKey>;
}