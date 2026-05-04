namespace Comharte.Service.Hosting.Endpoints.Security.Authorization.Builder;

public interface IEndpointAuthorizationBuilder
{
    public TBuilder AddAuthorization<TBuilder>(TBuilder endpointBuilder)
        where TBuilder : IEndpointConventionBuilder;
}