namespace Comharte.Service.Hosting.Endpoints.Security.Authorization.Policies;

public class BasicRolePolicy
{
    private static readonly RolePolicy _baseRolePolicy = new(SecurityConstants.WellKnownRoles.BASIC, SecurityConstants.WellKnownRoles.TRUSTED_SERVICE);

    public static string NAME => _baseRolePolicy.PolicyName;

    internal static IAuthorizationPolicyDefinitionWithBuilder CreateAssertation()
        => new RolePolicy(SecurityConstants.WellKnownRoles.BASIC, SecurityConstants.WellKnownRoles.TRUSTED_SERVICE);
}