namespace Comharte.Service.Hosting.AsyncTransit;

internal class AsyncTransitReceiver : IAsyncTransitReceiver
{
    private const string TransitType = "AsyncTransit";

    private readonly IApplicationFactory _applicationFactory;

    public AsyncTransitReceiver(IApplicationFactory applicationFactory)
    {
        _applicationFactory = applicationFactory;
    }

    public async Task Receive(AsyncTransitMetadata metadata, BinaryData payload, CancellationToken cancellationToken)
    {
        using var application = _applicationFactory.CreateWithSystemIdentity(new ExecutionContextInitialization()
        {
            CancellationToken = cancellationToken,
            CorrelationId = metadata.CorrelationId ?? Guid.NewGuid().ToString(),
            RequestId = metadata.TransitId ?? Guid.NewGuid().ToString(),
            TransitType = metadata.TransitType ?? TransitType
        });

        await application.Execute(metadata.RequestType, payload.ToString(), new ApplicationExecutionContext()
        {
            SuppressTransaction = false
        });
    }
}