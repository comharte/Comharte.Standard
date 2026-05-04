namespace Comharte.Utils.ExecutionContext;

public interface IExecutionContextProvider
{
    public IExecutionContext GetContext();

    public void Initialize(ExecutionContextInitialization initialization);
}