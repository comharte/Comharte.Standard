namespace Comharte.Service.Application.Factory;

internal class ApplicationDependencies : IApplicationDependencies
{
    private readonly IExecutionContextProvider _executionContext;

    private readonly IIdentityProvider _identity;

    public ApplicationDependencies(IExecutionContextProvider executionContext, IIdentityProvider identity)
    {
        _executionContext = executionContext;
        _identity = identity;
    }

    public IExecutionContextProvider ExecutionContext => _executionContext;

    public IIdentityProvider Identity => _identity;

    public void Validate()
    {
        _executionContext.GetContext();
        _identity.GetIdentity();
    }
}