namespace Comharte.Service.Hosting.Endpoints;

public interface IEndpoint
{
    void AddEndpoint(IEndpointRouteBuilder builder);
}

internal class Endpoint : IEndpoint
{
    private readonly IEndpointExecution _execution;

    private readonly IEndpointRouting _routing;

    private readonly IEndpointAuthorizationBuilder _authorizationBuilder;

    public Endpoint(IEndpointExecution execution,
        IEndpointRouting routing,
        IEndpointAuthorizationBuilder authorizationBuilder)
    {
        _execution = execution;
        _routing = routing;
        _authorizationBuilder = authorizationBuilder;
    }

    public void AddEndpoint(IEndpointRouteBuilder builder)
    {
        var routeHandlerBuilder = builder.MapMethods(_routing.Path, _routing.Methods, _execution.Handler);

        _authorizationBuilder.AddAuthorization(routeHandlerBuilder);
    }
}