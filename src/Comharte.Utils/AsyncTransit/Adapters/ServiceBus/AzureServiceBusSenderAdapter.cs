namespace Comharte.Utils.AsyncTransit.Adapters.ServiceBus;

internal class AzureServiceBusSenderAdapter : IAsyncTransitDispatcherAdapter
{
    private readonly IAzureServiceBusSenderFactory _senderFactory;

    private readonly ILogger<AzureServiceBusSenderAdapter> _logger;

    public AzureServiceBusSenderAdapter(IAzureServiceBusSenderFactory senderFactory, ILogger<AzureServiceBusSenderAdapter> logger)
    {
        _senderFactory = senderFactory;
        _logger = logger;
    }

    public bool CanHandle(AsyncTransitRoutePath routePath)
        => routePath.Type.Equals(AsyncTransitRouteType.AZURE_SERVICE_BUS);

    public async Task Dispatch<TKey, TAsyncRequest>(AsyncTransitRoutePath routePath, Queue<TAsyncRequest> requestes, AsyncTransitDispatcherResultBuilder<TKey> resultBuilder, CancellationToken cancellationToken)
        where TKey : notnull
        where TAsyncRequest : IAsyncTransitRequest<TKey>
    {
        var sender = _senderFactory.CreateSender(routePath.Path);

        if (requestes.Count == 1)
        {
            await DispatchFirst(sender, routePath, requestes, resultBuilder, cancellationToken);
        }

        while (requestes.Count > 0)
        {
            await DispatchBatch(sender, routePath, requestes, resultBuilder, cancellationToken);
        }
    }

    private async Task DispatchFirst<TKey, TAsyncRequest>(IAzureServiceBusSender sender, AsyncTransitRoutePath routePath, Queue<TAsyncRequest> requestes, AsyncTransitDispatcherResultBuilder<TKey> resultBuilder, CancellationToken cancellationToken)
        where TKey : notnull
        where TAsyncRequest : IAsyncTransitRequest<TKey>
    {
        var request = requestes.Dequeue();

        try
        {
            await sender.SendMessageAsync(new AzureServiceBusMessageAdapter(request), cancellationToken);
            resultBuilder.AddSuccess(request.Key);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to dispatch first message.");
            resultBuilder.AddFailure(request.Key, ex.Message, routePath);
        }
    }

    private async Task DispatchBatch<TKey, TAsyncRequest>(IAzureServiceBusSender sender, AsyncTransitRoutePath routePath, Queue<TAsyncRequest> requestes, AsyncTransitDispatcherResultBuilder<TKey> resultBuilder, CancellationToken cancellationToken)
        where TKey : notnull
        where TAsyncRequest : IAsyncTransitRequest<TKey>
    {
        var batchKeys = new List<TKey>();

        try
        {
            var batch = await sender.CreateMessageBatchAsync(cancellationToken);

            while (requestes.TryPeek(out var request))
            {
                if (!batch.TryAddMessage(new AzureServiceBusMessageAdapter(request)))
                {
                    break;
                }

                requestes.Dequeue();
                batchKeys.Add(request.Key);
            }

            await sender.SendMessagesAsync(batch, cancellationToken);
            resultBuilder.AddSuccessRange(batchKeys);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to dispatch first message.");
            resultBuilder.AddFailureRange(batchKeys, ex.Message, routePath);
        }
    }
}