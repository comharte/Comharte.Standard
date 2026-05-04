namespace Comharte.Utils.ExecutionContext;

public class ExecutionContextProvider : IExecutionContextProvider
{
    private readonly object _initializationLock = new();

    private IExecutionContext? _currentContext;

    public IExecutionContext GetContext()
        => _currentContext ?? throw new InternalServiceCriticalException("Execution context is not initialized");

    public void Initialize(ExecutionContextInitialization initialization)
    {
        lock (_initializationLock)
        {
            if (_currentContext != null)
            {
                throw new InternalServiceCriticalException("Execution context is already initialized");
            }

            _currentContext = new ExecutionContext(initialization);
        }
    }
}