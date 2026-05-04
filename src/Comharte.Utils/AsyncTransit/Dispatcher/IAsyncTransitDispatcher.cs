namespace Comharte.Utils.AsyncTransit.Dispatcher;

public interface IAsyncTransitDispatcher
{
    public Task<AsyncTransitDispatcherResult<TKey>> TrySend<TKey, TAsyncRequest>(Queue<TAsyncRequest> requestes, CancellationToken cancellationToken)
        where TAsyncRequest : IAsyncTransitRequest<TKey>
        where TKey : notnull;
}