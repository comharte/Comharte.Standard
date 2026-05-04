namespace Comharte.Service.Application.Factory;

public interface IApplicationFactory
{
    IApplicationDisposable Create(Action<IExecutionContextProvider> configureExecutionContext, Action<IIdentityProvider> configureIdentity);

    IApplicationDisposable CreateWithSystemIdentity(ExecutionContextInitialization executionContextInitialization);
}