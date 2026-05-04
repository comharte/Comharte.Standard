namespace Comharte.Utils.Azure.ServiceBus.Senders;

internal class AzureServiceBusSenderFactory :
    IAzureServiceBusSenderFactory,
    IFactoryCacheComponentBuilder<AzureServiceBusSender, string>

{
    private readonly AzureServiceBusConfiguration _configuration;

    private readonly IFactoryCache<AzureServiceBusClient, string> _clientFactory;

    public AzureServiceBusSenderFactory(IOptions<AzureServiceBusConfiguration> configurationOptions,
        IFactoryCache<AzureServiceBusClient, string> clientFactory)
    {
        _configuration = configurationOptions.Value;
        _clientFactory = clientFactory;
    }

    public AzureServiceBusSender Create(string key)
    {
        var senderEntity = _configuration.GetSenderEntity(key);
        var client = _clientFactory.Obtain(senderEntity.HostName);

        return new AzureServiceBusSender(client, senderEntity.EntityPath, new ServiceBusSenderOptions());
    }

    public IAzureServiceBusSender CreateSender(string key)
        => Create(key);

    public bool IsValid(AzureServiceBusSender component)
        => !component.IsClosed;
}