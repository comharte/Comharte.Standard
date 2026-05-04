namespace Comharte.Utils.ExecutionContext;

public class ExecutionContextInitialization
{
    public string RequestId { get; init; } = null!;
    public string CorrelationId { get; init; } = null!;
    public string TransitType { get; init; } = null!;
    public TimeSpan? Timeout { get; init; }
    public CancellationToken CancellationToken { get; init; }

    public void ThrowIfInvalid()
    {
        if (string.IsNullOrEmpty(RequestId))
        {
            throw new InternalServiceCriticalException("RequestId cannot be null or empty");
        }
        if (string.IsNullOrEmpty(CorrelationId))
        {
            throw new InternalServiceCriticalException("CorrelationId cannot be null or empty");
        }
        if (string.IsNullOrEmpty(TransitType))
        {
            throw new InternalServiceCriticalException("TransitType cannot be null or empty");
        }
        if (CancellationToken == default)
        {
            throw new InternalServiceCriticalException("CancellationToken cannot be none");
        }
    }
}