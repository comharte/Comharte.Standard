namespace Comharte.Utils.AsyncTransit.Adapters.ServiceBus;

internal class AzureServiceBusProcessorAdapter : IAzureServiceBusProcessorMessageHandler
{
    private readonly IAsyncTransitReceiver _receiver;

    public AzureServiceBusProcessorAdapter(IAsyncTransitReceiver receiver)
    {
        _receiver = receiver;
    }

    public async Task Handle(ProcessMessageEventArgs args)
    {
        var messageAdapter = new AzureServiceBusMessageAdapter(args);
        await _receiver.Receive(messageAdapter.Metadata, messageAdapter.Payload, args.CancellationToken);
    }
}