namespace Comharte.Service.Application.Factory;

internal class ApplicationDisposable : IApplicationDisposable
{
    private readonly IServiceScope _serviceScope;

    private readonly IApplication _application;

    private readonly IApplicationDependencies _dependencies;

    public ApplicationDisposable(IServiceScopeFactory scopeFactory, Action<IApplicationDependencies> configureDependencies)
    {
        _serviceScope = scopeFactory.CreateScope();

        _dependencies = _serviceScope.ServiceProvider.GetRequiredService<IApplicationDependencies>();
        configureDependencies(_dependencies);

        _application = _serviceScope.ServiceProvider.GetRequiredService<IApplication>();
    }

    public IApplicationDependencies Dependencies => _dependencies;

    public void Dispose()
    {
        _serviceScope.Dispose();
    }

    public async Task<TResult> Execute<TRequest, TResult>(TRequest request, ApplicationExecutionContext context)
        where TRequest : IRequest<TResult>
        where TResult : IRequestResult
        => await _application.Execute<TRequest, TResult>(request, context);

    public async Task Execute<TNotification>(TNotification notification, ApplicationExecutionContext context) where TNotification : INotification
        => await _application.Execute(notification, context);

    public async Task Execute(string notificationKey, string notification, ApplicationExecutionContext context)
        => await _application.Execute(notificationKey, notification, context);
}