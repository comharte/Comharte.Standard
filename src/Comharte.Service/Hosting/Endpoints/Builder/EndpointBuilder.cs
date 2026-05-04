namespace Comharte.Service.Hosting.Endpoints.Builder;

public class EndpointBuilder<TApplicationRequest, TApplicationResult> :
    IEndpointBuilder<TApplicationRequest, TApplicationResult> where TApplicationResult : class, IRequestResult
    where TApplicationRequest : class, IRequest<TApplicationResult>
{
    private IEndpointExecution? _execution;

    private IEndpointRouting? _routing;

    private IEndpointAuthorizationBuilder? _authorizationBuilder;

    private readonly IEndpointAuthorizationBuilder? _defaultAuthorizationBuilder;

    public EndpointBuilder(IEndpointAuthorizationBuilder? defaultAuthorizationBuilder = null)
    {
        _defaultAuthorizationBuilder = defaultAuthorizationBuilder;
    }

    private IEndpointAuthorizationBuilder? AuthorizationBuilder => _authorizationBuilder ?? _defaultAuthorizationBuilder;

    public IEndpoint Build()
    {
        if (_execution == null)
        {
            throw new InternalServiceCriticalException("Execution not set.");
        }

        if (_routing == null)
        {
            throw new InternalServiceCriticalException("Routing not set.");
        }

        if (AuthorizationBuilder == null)
        {
            throw new InternalServiceCriticalException("Authorization not set.");
        }

        return new Endpoint(_execution, _routing, AuthorizationBuilder);
    }

    private EndpointBuilder<TApplicationRequest, TApplicationResult> SetPart<TBuilderPart>(ref TBuilderPart part, TBuilderPart newPart)
    {
        if (part != null)
        {
            throw new InternalServiceCriticalException($"{typeof(TBuilderPart).Name} already set.");
        }

        part = newPart;
        return this;
    }

    private EndpointBuilder<TApplicationRequest, TApplicationResult> SetExecution(IEndpointExecution execution)
        => SetPart(ref _execution, execution);

    private EndpointBuilder<TApplicationRequest, TApplicationResult> SetRouting(IEndpointRouting routing)
        => SetPart(ref _routing, routing);

    private EndpointBuilder<TApplicationRequest, TApplicationResult> SetAuthorization(IEndpointAuthorizationBuilder authorizationBuilder)
        => SetPart(ref _authorizationBuilder, authorizationBuilder);

    // Execution
    public EndpointBuilder<TApplicationRequest, TApplicationResult> WithExecution(IEndpointExecution endpoint)
        => SetExecution(endpoint);

    public EndpointBuilder<TApplicationRequest, TApplicationResult> WithExecution(EndpointExecutionContextWithApplicationBinding<TApplicationResult> context)
        => WithExecution(new EndpointExecution<TApplicationRequest, TApplicationResult>(context));

    public EndpointBuilder<TApplicationRequest, TApplicationResult> WithExecution<TEndpointRequest>(EndpointExecutionContextWithEndpointBinding<TEndpointRequest, TApplicationRequest, TApplicationResult> context)
        where TEndpointRequest : class
        => WithExecution(new EndpointExecution<TEndpointRequest, TApplicationRequest, TApplicationResult>(context));

    // Routing
    public EndpointBuilder<TApplicationRequest, TApplicationResult> WithRouting(IEndpointRouting routing)
        => SetRouting(routing);

    public EndpointBuilder<TApplicationRequest, TApplicationResult> WithRouting(IEnumerable<string>? additionalMethods = null)
        => WithRouting(new EndpointRouting<TApplicationRequest>(additionalMethods));

    // Authorization
    public void WithAuthorization(IEndpointAuthorizationBuilder authorizationBuilder)
        => SetAuthorization(authorizationBuilder);

    public void WithAuthorization(params string[] policies)
        => WithAuthorization(new EndpointAuthorizationBuilderWithPolicyName(policies));

    public void WithAuthorization<TRequest>()
        => WithAuthorization(new EndpointAuthorizationBuilderWithPolicyName<TRequest>());

    public void WithAuthorization(AuthorizationPolicy policy)
        => WithAuthorization(new EndpointAuthorizationBuilderWithPolicy(policy));

    public void WithAuthorization(Action<AuthorizationPolicyBuilder> configure)
        => WithAuthorization(new EndpointAuthorizationBuilderWithPolicyConfigure(configure));
}