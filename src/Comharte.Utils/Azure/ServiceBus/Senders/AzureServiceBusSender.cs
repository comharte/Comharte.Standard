namespace Comharte.Utils.Azure.ServiceBus.Senders;

internal class AzureServiceBusSender : ServiceBusSender, IAzureServiceBusSender
{
    public AzureServiceBusSender(AzureServiceBusClient client,
        string queue,
        ServiceBusSenderOptions senderOptions)
        : base(client, queue, senderOptions)
    { }
}