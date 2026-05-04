namespace Comharte.Utils.Azure.ServiceBus.Senders;

public interface IAzureServiceBusSender
{
    public bool IsClosed { get; }

    public Task SendMessageAsync(ServiceBusMessage message, CancellationToken cancellationToken);

    public Task SendMessagesAsync(ServiceBusMessageBatch message, CancellationToken cancellationToken);
    
    ValueTask<ServiceBusMessageBatch> CreateMessageBatchAsync(CancellationToken cancellationToken);
}