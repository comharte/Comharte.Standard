namespace Comharte.Utils.AsyncTransit;

public class AsyncTransitMetadata
{
    public required string TransitId { get; init; }
    public required string CorrelationId { get; init; }
    public required string RequestType { get; init; }
    public string? TransitType { get; init; }
    public string? SourceRequestId { get; init; }
}