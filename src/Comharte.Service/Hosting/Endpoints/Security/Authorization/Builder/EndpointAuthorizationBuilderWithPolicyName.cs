namespace Comharte.Service.Hosting.Endpoints.Security.Authorization.Builder;

public class EndpointAuthorizationBuilderWithPolicyName : IEndpointAuthorizationBuilder
{
    private readonly string[] _policies;

    public EndpointAuthorizationBuilderWithPolicyName(params string[] policies)
    {
        _policies = policies;
    }

    public TBuilder AddAuthorization<TBuilder>(TBuilder endpointBuilder)
        where TBuilder : IEndpointConventionBuilder
    {
        endpointBuilder.RequireAuthorization(_policies);
        return endpointBuilder;
    }
}

internal class EndpointAuthorizationBuilderWithPolicyName<TRequest> : EndpointAuthorizationBuilderWithPolicyName
{
    public EndpointAuthorizationBuilderWithPolicyName() : base(typeof(TRequest).Name)
    {
    }
}