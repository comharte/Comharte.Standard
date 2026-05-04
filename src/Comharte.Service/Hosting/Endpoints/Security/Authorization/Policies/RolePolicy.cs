namespace Comharte.Service.Hosting.Endpoints.Security.Authorization.Policies;

public class RolePolicy : IAuthorizationPolicyDefinitionWithBuilder
{
    private readonly string[] _roles;

    private readonly string _policyName;

    public RolePolicy(params string[] roles)
    {
        _roles = roles;
        _policyName = $"{this.GetType().FullName!}:{string.Join(",", roles)}";
    }

    public string PolicyName => _policyName;

    public void Build(AuthorizationPolicyBuilder builder)
    {
        builder.RequireAuthenticatedUser()
            .RequireRole(_roles);
    }

    public override bool Equals(object? obj)
         => obj is RolePolicy other && other._policyName.Equals(_policyName);

    public override int GetHashCode()
        => _policyName.GetHashCode();
}