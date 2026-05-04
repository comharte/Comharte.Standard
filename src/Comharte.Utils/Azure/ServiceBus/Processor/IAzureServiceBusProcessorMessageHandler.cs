namespace Comharte.Utils.Azure.ServiceBus.Processor;

public interface IAzureServiceBusProcessorMessageHandler
{
    public Task Handle(ProcessMessageEventArgs args);
}
