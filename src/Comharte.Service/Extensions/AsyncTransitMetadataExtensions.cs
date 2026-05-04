namespace Comharte.Service.Extensions;

public static class AsyncTransitMetadataExtensions
{
    public static AsyncTransitMetadata ToAsyncTransitMetadata(this IExecutionContext context, string requestType)
        => new()
        {
            TransitId = Guid.NewGuid().ToString(),
            CorrelationId = context.Properties.CorrelationId,
            RequestType = requestType,
            SourceRequestId = context.Properties.RequestId,
        };

    public static AsyncTransitMetadata ToAsyncTransitMetadata(this IExecutionContext context, object request)
        => context.ToAsyncTransitMetadata(request.GetType().FullName ?? throw new InternalServiceCriticalException($"Cannot calculate request type based on request object for type: {request.GetType().Name}"));
}