namespace Comharte.Utils.Azure.ServiceBus;

internal class AzureServiceBusInitializer : IInitializableComponent
{
    private readonly object _initializationLock = new();

    private readonly IFactoryCache<AzureServiceBusClient, string> _clients;

    private readonly IFactoryCache<AzureServiceBusSender, string> _senders;

    private readonly IFactoryCache<AzureServiceBusProcessor, string> _processors;

    private readonly AzureServiceBusConfiguration _configuration;

    private bool _initializationStarted;

    public AzureServiceBusInitializer(IFactoryCache<AzureServiceBusClient, string> clients,
        IFactoryCache<AzureServiceBusSender, string> senders,
        IFactoryCache<AzureServiceBusProcessor, string> processors,
        IOptions<AzureServiceBusConfiguration> configurationOptions)
    {
        _clients = clients;
        _senders = senders;
        _processors = processors;
        _configuration = configurationOptions.Value;
        _initializationStarted = false;
    }

    public async Task Initialize(CancellationToken cancellation)
    {
        lock (_initializationLock)
        {
            if (_initializationStarted)
            {
                return;
            }

            _initializationStarted = true;
        }

        _clients.Obtain(_configuration.GetHosts());
        _senders.Obtain(_configuration.Senders.Keys);
        var processors = _processors.Obtain(_configuration.Processors.Keys);
        var processorsInitTasks = processors.Select(p => p.StartProcessingAsync(cancellation));

        await Task.WhenAll(processorsInitTasks);
    }
}