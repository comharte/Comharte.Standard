namespace Comharte.Service.Hosting.Endpoints.Security.Authorization.Policies;

public interface IAuthorizationPolicyDefinitionWithContext
{
    public string PolicyName { get; }

    public bool Authorize(AuthorizationHandlerContext context);
}