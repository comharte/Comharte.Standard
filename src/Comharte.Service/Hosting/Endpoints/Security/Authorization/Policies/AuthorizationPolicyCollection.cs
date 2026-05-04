namespace Comharte.Service.Hosting.Endpoints.Security.Authorization.Policies;

public class AuthorizationPolicyCollection
{
    private class AuthorizationPolicyDefinitionWithBuilder : IAuthorizationPolicyDefinitionWithBuilder
    {
        private readonly string _policyName;

        private readonly Action<AuthorizationPolicyBuilder> _builder;

        public AuthorizationPolicyDefinitionWithBuilder(string policyName, Action<AuthorizationPolicyBuilder> builder)
        {
            _policyName = policyName;
            _builder = builder;
        }

        public string PolicyName => _policyName;

        public void Build(AuthorizationPolicyBuilder builder)
            => _builder(builder);
    }

    private class AuthorizationPolicyDefinitionWithContext : IAuthorizationPolicyDefinitionWithContext
    {
        private readonly string _policyName;
        private readonly Func<AuthorizationHandlerContext, bool> _authorization;

        public AuthorizationPolicyDefinitionWithContext(string policyName, Func<AuthorizationHandlerContext, bool> authorization)
        {
            _policyName = policyName;
            _authorization = authorization;
        }

        public string PolicyName => _policyName;

        public bool Authorize(AuthorizationHandlerContext context)
            => _authorization(context);
    }

    private readonly HashSet<IAuthorizationPolicyDefinitionWithBuilder> _policiesWithBuilder = [];

    private readonly HashSet<IAuthorizationPolicyDefinitionWithContext> _policiesWithContext = [];

    internal IReadOnlyCollection<IAuthorizationPolicyDefinitionWithBuilder> PoliciesWithBuilder => _policiesWithBuilder;

    internal IReadOnlyCollection<IAuthorizationPolicyDefinitionWithContext> PoliciesWithContext => _policiesWithContext;

    public void AddPolicy(IAuthorizationPolicyDefinitionWithBuilder policy)
        => _policiesWithBuilder.Add(policy);

    public void AddPolicy(IAuthorizationPolicyDefinitionWithContext policy)
        => _policiesWithContext.Add(policy);

    public void AddPolicy(string policyName, Action<AuthorizationPolicyBuilder> builder)
        => AddPolicy(new AuthorizationPolicyDefinitionWithBuilder(policyName, builder));

    public void AddPolicy(string policyName, Func<AuthorizationHandlerContext, bool> authorization)
        => AddPolicy(new AuthorizationPolicyDefinitionWithContext(policyName, authorization));
}