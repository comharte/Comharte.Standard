namespace Comharte.Service.Hosting.Endpoints.Builder;

public interface IEndpointBuilderWithAuthorization
{
    public void WithAuthorization(Action<AuthorizationPolicyBuilder> configure);

    public void WithAuthorization(AuthorizationPolicy policy);

    public void WithAuthorization(params string[] policies);

    public void WithAuthorization<TRequest>();
}