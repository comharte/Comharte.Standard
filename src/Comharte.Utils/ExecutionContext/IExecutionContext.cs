namespace Comharte.Utils.ExecutionContext;

public interface IExecutionContext
{
    public CancellationToken CancellationToken { get; }

    public void CancelExecution();

    public ExecutionContextProperties Properties { get; }
}