namespace Comharte.Tests.Integration.Fixtures;

[Collection(IntegrationTestsCollection.NAME)]
public class IntegrationTestBase : IDisposable
{
    private readonly MatrixServerFactory _serverFactory;

    private readonly CancellationToken _cancellation;

    private readonly IServiceScope _serviceScope;

    public IntegrationTestBase(MatrixServerFactory serverFactory)
    {
        _serverFactory = serverFactory;
        _cancellation = _serverFactory.Services.GetRequiredService<IHostApplicationLifetime>().ApplicationStopping;
        _serviceScope = _serverFactory.Services.CreateScope();
    }

    public CancellationToken Cancellation => _cancellation;

    public IServiceProvider ScopedServices => _serviceScope.ServiceProvider;

    public HttpClient CreateClient() => _serverFactory.CreateClient();

    public void Dispose()
    {
        _serviceScope.Dispose();
        GC.SuppressFinalize(this);
    }
}