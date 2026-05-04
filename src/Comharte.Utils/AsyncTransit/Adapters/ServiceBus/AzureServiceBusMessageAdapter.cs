namespace Comharte.Utils.AsyncTransit.Adapters.ServiceBus;

internal class AzureServiceBusMessageAdapter : ServiceBusMessage
{
    private const string TransitType = "AzureServiceBus";

    private readonly AsyncTransitMetadata _metadata;

    private readonly BinaryData _payload;

    public AzureServiceBusMessageAdapter(IAsyncTransitRequest transitRequest)
        : base(transitRequest.Payload)
    {
        _metadata = transitRequest.Metadata;
        _payload = transitRequest.Payload;

        MessageId = _metadata.TransitId.ToString();
        CorrelationId = _metadata.CorrelationId;
        Subject = _metadata.RequestType;

        BuildProperties(_metadata);
    }

    public AzureServiceBusMessageAdapter(ProcessMessageEventArgs receivedEvent)
        : base(receivedEvent.Message)
    {
        _payload = base.Body;
        _metadata = new AsyncTransitMetadata()
        {
            TransitId = base.MessageId,
            CorrelationId = base.CorrelationId,
            RequestType = base.Subject,
            SourceRequestId = ReadProperty(nameof(AsyncTransitMetadata.SourceRequestId)),
            TransitType = TransitType,
        };
    }

    public AsyncTransitMetadata Metadata => _metadata;

    public BinaryData Payload => _payload;

    private void BuildProperties(AsyncTransitMetadata metadata)
    {
        AddPropertyIfNotEmpty(nameof(metadata.SourceRequestId), metadata.SourceRequestId);
    }

    private void AddPropertyIfNotEmpty(string key, string? value)
    {
        if (!string.IsNullOrWhiteSpace(key))
        {
            ApplicationProperties.Add(key.ToLower(), value);
        }
    }

    private string? ReadProperty(string key)
        => ApplicationProperties.TryGetValue(key.ToLower(), out var value)
           ? value.ToString()
           : null;
}