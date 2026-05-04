namespace Comharte.Utils.Azure.ServiceBus.Processor;

internal interface IAzureServiceBusProcessorErrorHandler
{
    public Task Handle(AzureServiceBusProcessor processor, ProcessErrorEventArgs error);
}
