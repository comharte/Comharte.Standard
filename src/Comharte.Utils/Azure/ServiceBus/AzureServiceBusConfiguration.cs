namespace Comharte.Utils.Azure.ServiceBus;

public class AzureServiceBusConfiguration
{
    public static Dictionary<string, Func<AzureServiceBusConfiguration, bool>> GetValidators()
        => new()
        {
            { "SENDER_KEY_EMPTY", config => config.Senders.All(c => !string.IsNullOrEmpty(c.Key))},
            { "PROCESSOR_KEY_EMPTY", config => config.Processors.All(c => !string.IsNullOrEmpty(c.Key))},
            { "SENDER_EMPTY_HOST", config => config.Senders.All(c => !string.IsNullOrEmpty(c.Value.HostName)) },
            { "SENDER_EMPTY_ENTITY_PATH", config => config.Senders.All(c => !string.IsNullOrEmpty(c.Value.EntityPath)) },
            { "PROCESSOR_EMPTY_HOST", config => config.Processors.All(c => !string.IsNullOrEmpty(c.Value.HostName)) },
            { "PROCESSOR_EMPTY_ENTITY_PATH", config => config.Processors.All(c => !string.IsNullOrEmpty(c.Value.EntityPath)) },
            { "SENDER_INVALID_SUBSCRIPTION", config => config.Senders.All(c => string.IsNullOrEmpty(c.Value.SubscriptionName)) }
        };

    public class EntityModel
    {
        public string HostName { get; set; } = string.Empty;

        public string EntityPath { get; set; } = string.Empty;

        public string SubscriptionName { get; set; } = string.Empty;
    }

    public Dictionary<string, EntityModel> Senders { get; set; } = [];

    public Dictionary<string, EntityModel> Processors { get; set; } = [];

    public IEnumerable<string> GetHosts()
        => Senders.Values.Select(s => s.HostName)
            .Union(Processors.Values.Select(p => p.HostName))
            .Distinct();

    public EntityModel GetSenderEntity(string key)
        => Senders.SingleOrDefault(s => s.Key.Equals(key)).Value
        ?? throw new ConfigurationException($"Sender with key '{key}' not found.");

    public EntityModel GetProcessorEntity(string key)
        => Processors.SingleOrDefault(p => p.Key.Equals(key)).Value
        ?? throw new ConfigurationException($"Processor with key '{key}' not found.");
}