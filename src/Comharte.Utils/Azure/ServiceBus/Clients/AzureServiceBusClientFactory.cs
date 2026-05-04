namespace Comharte.Utils.Azure.ServiceBus.Clients;

internal class AzureServiceBusClientFactory : IFactoryCacheComponentBuilder<AzureServiceBusClient, string>
{
    private readonly IAzureIdentity _identity;

    public AzureServiceBusClientFactory(IAzureIdentity identity)
    {
        _identity = identity;
    }

    public bool IsValid(AzureServiceBusClient component)
        => !component.IsClosed;

    public AzureServiceBusClient Create(string key)
        => new(key, _identity.Credentials, new ServiceBusClientOptions());
}