namespace Comharte.Utils.Azure.ServiceBus.Processor;

internal class AzureServiceBusProcessorFactory
    : IFactoryCacheComponentBuilder<AzureServiceBusProcessor, string>
{
    private readonly AzureServiceBusConfiguration _configuration;

    private readonly IFactoryCache<AzureServiceBusClient, string> _clientFactory;

    private readonly IAzureServiceBusProcessorMessageHandler _messageHandler;

    private readonly IAzureServiceBusProcessorErrorHandler _errorHandler;

    public AzureServiceBusProcessorFactory(IOptions<AzureServiceBusConfiguration> configurationOptions,
         IFactoryCache<AzureServiceBusClient, string> clientFactory,
         IAzureServiceBusProcessorMessageHandler messageHandler,
         IAzureServiceBusProcessorErrorHandler errorHandler)
    {
        _configuration = configurationOptions.Value;
        _clientFactory = clientFactory;
        _messageHandler = messageHandler;
        _errorHandler = errorHandler;
    }

    public AzureServiceBusProcessor Create(string key)
    {
        var processorEntity = _configuration.GetProcessorEntity(key);
        var client = _clientFactory.Obtain(processorEntity.HostName);

        return new AzureServiceBusProcessor(client,
            processorEntity.EntityPath,
            processorEntity.SubscriptionName,
            new ServiceBusProcessorOptions(),
            _messageHandler,
            _errorHandler);
    }

    public bool IsValid(AzureServiceBusProcessor component)
        => !component.IsClosed;
}