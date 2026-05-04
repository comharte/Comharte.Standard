namespace Comharte.Service.Hosting.Endpoints.Security.Authorization.Builder;

public class EndpointAuthorizationBuilderWithPolicyConfigure : IEndpointAuthorizationBuilder
{
    private readonly Action<AuthorizationPolicyBuilder> _configure;

    public EndpointAuthorizationBuilderWithPolicyConfigure(Action<AuthorizationPolicyBuilder> configure)
    {
        _configure = configure;
    }

    public TBuilder AddAuthorization<TBuilder>(TBuilder endpointBuilder)
        where TBuilder : IEndpointConventionBuilder
    {
        endpointBuilder.RequireAuthorization(_configure);
        return endpointBuilder;
    }
}