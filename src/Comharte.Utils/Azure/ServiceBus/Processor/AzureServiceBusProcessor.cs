namespace Comharte.Utils.Azure.ServiceBus.Processor;

internal class AzureServiceBusProcessor : ServiceBusProcessor
{
    private readonly IAzureServiceBusProcessorMessageHandler _messageHandler;

    private readonly IAzureServiceBusProcessorErrorHandler _errorHandler;

    public AzureServiceBusProcessor(AzureServiceBusClient client,
        string queue,
        string subscription,
        ServiceBusProcessorOptions options,
        IAzureServiceBusProcessorMessageHandler messageHandler,
        IAzureServiceBusProcessorErrorHandler exceptionHandler)
        : base(client, queue, subscription, options)
    {
        _messageHandler = messageHandler;
        _errorHandler = exceptionHandler;

        base.ProcessMessageAsync += _messageHandler.Handle;
        base.ProcessErrorAsync += (args) => _errorHandler.Handle(this, args);
    }

}