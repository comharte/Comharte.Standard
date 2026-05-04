namespace Comharte.Utils.AsyncTransit.Dispatcher;

public interface IAsyncTransitRequest
{
    public AsyncTransitMetadata Metadata { get; }

    public BinaryData Payload { get; }
}

public interface IAsyncTransitRequest<TKey> : IAsyncTransitRequest
{
    public TKey Key { get; }
}