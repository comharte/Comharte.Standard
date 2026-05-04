namespace Comharte.Service.Hosting.Endpoints.Security.Authorization.Policies;

public interface IAuthorizationPolicyDefinitionWithBuilder
{
    public string PolicyName { get; }

    public void Build(AuthorizationPolicyBuilder builder);
}