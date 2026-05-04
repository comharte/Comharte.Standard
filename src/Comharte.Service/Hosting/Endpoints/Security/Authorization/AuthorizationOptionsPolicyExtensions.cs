namespace Comharte.Service.Hosting.Endpoints.Security.Authorization;

internal static class AuthorizationOptionsPolicyExtensions
{
    public static AuthorizationOptions AddDefaultPolicy(this AuthorizationOptions authorizationOptions, IEnumerable<string> authenticationSchemas)
    {
        authorizationOptions.DefaultPolicy =
            new AuthorizationPolicyBuilder()
                .RequireAuthenticatedUser()
                .AddAuthenticationSchemes([.. authenticationSchemas])
                .Build();

        return authorizationOptions;
    }

    public static AuthorizationOptions AddFallbackPolicy(this AuthorizationOptions authorizationOptions, IEnumerable<string> authenticationSchemas)
    {
        authorizationOptions.FallbackPolicy =
            new AuthorizationPolicyBuilder()
                .RequireAuthenticatedUser()
                .AddAuthenticationSchemes([.. authenticationSchemas])
                .Build();

        return authorizationOptions;
    }

    internal static AuthorizationOptions AddAnonymousPolicy(this AuthorizationOptions authorizationOptions, IEnumerable<string> authenticationSchemas)
    {
        authorizationOptions.AddPolicy(AnonymousPolicy.NAME, policyBuilder => policyBuilder
                .AddAuthenticationSchemes([.. authenticationSchemas])
                .RequireAssertion(_ => true)
            );
        return authorizationOptions;
    }

    internal static AuthorizationOptions AddBasicAuthenticationPolicy(this AuthorizationOptions authorizationOptions, IEnumerable<string> authenticationSchemas)
    {
        authorizationOptions.AddPolicy(BasicAuthenticationPolicy.NAME, policyBuilder => policyBuilder
                .RequireAuthenticatedUser()
                .AddAuthenticationSchemes([.. authenticationSchemas])
            );
        return authorizationOptions;
    }

    public static AuthorizationOptions AddPolicy(this AuthorizationOptions authorizationOptions, IEnumerable<string> authenticationSchemas, IEnumerable<IAuthorizationPolicyDefinitionWithBuilder> policyDefinitions)
    {
        foreach (var policyDefinition in policyDefinitions)
        {
            authorizationOptions.AddPolicy(policyDefinition.PolicyName, policyBuilder =>
            {
                policyBuilder.AddAuthenticationSchemes([.. authenticationSchemas]);
                policyDefinition.Build(policyBuilder);
            });
        }

        return authorizationOptions;
    }

    public static AuthorizationOptions AddPolicy(this AuthorizationOptions authorizationOptions, IEnumerable<string> authenticationSchemas, IEnumerable<IAuthorizationPolicyDefinitionWithContext> policyDefinitions)
    {
        foreach (var policyDefinition in policyDefinitions)
        {
            authorizationOptions.AddPolicy(policyDefinition.PolicyName, policyBuilder => policyBuilder
                .RequireAuthenticatedUser()
                .AddAuthenticationSchemes([.. authenticationSchemas])
                .RequireAssertion(policyDefinition.Authorize)
            );
        }

        return authorizationOptions;
    }

    internal static AuthorizationOptions AddBasicRoleAuthorizationPolicy(this AuthorizationOptions authorizationOptions, IEnumerable<string> authenticationSchemas)
        => authorizationOptions.AddPolicy(authenticationSchemas, [BasicRolePolicy.CreateAssertation()]);
}