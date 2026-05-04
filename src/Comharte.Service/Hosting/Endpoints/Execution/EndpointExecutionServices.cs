namespace Comharte.Service.Hosting.Endpoints.Execution;

internal class EndpointExecutionServices
{
    private readonly IApplication _application;

    public EndpointExecutionServices(IApplication application)
    {
        _application = application;
    }

    public IApplication Application => _application;
}