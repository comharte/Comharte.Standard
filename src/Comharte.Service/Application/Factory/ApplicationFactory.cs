namespace Comharte.Service.Application.Factory;

internal class ApplicationFactory : IApplicationFactory
{
    private readonly IServiceScopeFactory _scopeFactory;

    public ApplicationFactory(IServiceScopeFactory scopeFactory)
    {
        _scopeFactory = scopeFactory;
    }

    public IApplicationDisposable Create(Action<IExecutionContextProvider> configureExecutionContext, Action<IIdentityProvider> configureIdentity)
    {
        var application = new ApplicationDisposable(_scopeFactory, dependencies =>
        {
            configureExecutionContext(dependencies.ExecutionContext);
            configureIdentity(dependencies.Identity);
        });

        return application;
    }

    public IApplicationDisposable CreateWithSystemIdentity(ExecutionContextInitialization executionContextInitialization)
        => Create(
            configureExecutionContext: executionContextProvider => executionContextProvider.Initialize(executionContextInitialization),
            configureIdentity: identityProvider => identityProvider.AuthenticateSystem()
        );
}