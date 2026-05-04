namespace Comharte.Utils.ExecutionContext;

public class ExecutionContext : IExecutionContext
{
    private readonly CancellationTokenSource _cancellationTokenSource;

    private readonly ExecutionContextProperties _properties;

    public ExecutionContext(ExecutionContextInitialization initialization)
    {
        initialization.ThrowIfInvalid();

        _properties = new ExecutionContextProperties(initialization.RequestId, initialization.CorrelationId, initialization.TransitType);

        _cancellationTokenSource = CancellationTokenSource.CreateLinkedTokenSource(initialization.CancellationToken);
        if (initialization.Timeout.HasValue)
        {
            _cancellationTokenSource.CancelAfter(initialization.Timeout.Value);
        }
    }

    public CancellationToken CancellationToken => _cancellationTokenSource.Token;

    public ExecutionContextProperties Properties => _properties;

    public void CancelExecution()
        => _cancellationTokenSource.Cancel();
}