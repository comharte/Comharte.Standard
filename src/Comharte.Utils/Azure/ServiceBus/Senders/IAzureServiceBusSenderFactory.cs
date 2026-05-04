namespace Comharte.Utils.Azure.ServiceBus.Senders;

public interface IAzureServiceBusSenderFactory
{
    IAzureServiceBusSender CreateSender(string key);
}