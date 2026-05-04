namespace Comharte.Service.Application.Factory;

public interface IApplicationDependencies
{
    public IExecutionContextProvider ExecutionContext { get; }

    public IIdentityProvider Identity { get; }

    public void Validate();
}