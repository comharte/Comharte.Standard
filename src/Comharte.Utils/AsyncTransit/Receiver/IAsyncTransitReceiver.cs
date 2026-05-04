namespace Comharte.Utils.AsyncTransit.Receiver;

public interface IAsyncTransitReceiver
{
    public Task Receive(AsyncTransitMetadata metadata, BinaryData payload, CancellationToken cancellationToken);
}