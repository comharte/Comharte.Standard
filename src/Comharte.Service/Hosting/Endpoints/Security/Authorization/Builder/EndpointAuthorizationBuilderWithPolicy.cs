namespace Comharte.Service.Hosting.Endpoints.Security.Authorization.Builder;

public class EndpointAuthorizationBuilderWithPolicy : IEndpointAuthorizationBuilder
{
    private readonly AuthorizationPolicy _policy;

    public EndpointAuthorizationBuilderWithPolicy(AuthorizationPolicy policy)
    {
        _policy = policy;
    }

    public TBuilder AddAuthorization<TBuilder>(TBuilder endpointBuilder)
        where TBuilder : IEndpointConventionBuilder
    {
        endpointBuilder.RequireAuthorization(_policy);
        return endpointBuilder;
    }
}