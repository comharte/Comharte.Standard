namespace Comharte.Service.Hosting.Endpoints;

public class EndpointsCollection
{
    private readonly HashSet<IEndpoint> _endpoints = [];

    private readonly HashSet<IEndpointBuilder> _endpointBuilders = [];

    private readonly IEndpointAuthorizationBuilder? _defaultAuthorizationBuilder;

    public EndpointsCollection(string defaultPolicyName)
        : this(new EndpointAuthorizationBuilderWithPolicyName(defaultPolicyName))
    { }

    public EndpointsCollection(IEndpointAuthorizationBuilder? defaultAuthorizationBuilder = null)
    {
        _defaultAuthorizationBuilder = defaultAuthorizationBuilder;
    }

    internal IReadOnlyCollection<IEndpoint> GetAll()
        => [.. _endpoints, .. _endpointBuilders.Select(eb => eb.Build())];

    public EndpointsCollection AddEndpoint(IEndpoint endpoint)
    {
        _endpoints.Add(endpoint);
        return this;
    }

    public EndpointsCollection AddEndpoints(EndpointsCollection partialCollection)
    {
        foreach (var endpoint in partialCollection.GetAll())
        {
            AddEndpoint(endpoint);
        }

        return this;
    }

    public EndpointBuilder<TRequest, TResult> AddEndpointBuilder<TRequest, TResult>(EndpointBuilder<TRequest, TResult> builder)
        where TResult : class, IRequestResult
        where TRequest : class, IRequest<TResult>
    {
        _endpointBuilders.Add(builder);
        return builder;
    }

    public EndpointBuilder<TRequest, TResult> AddEndpointBuilder<TRequest, TResult>(Action<IEndpointBuilderWithRouting<TRequest, TResult>> builderWithRouting,
        Action<IEndpointBuilderWithAuthorization>? builderWithAuthorization,
        Action<IEndpointBuilderWithExecution<TRequest, TResult>> builderWithExecution)
    where TResult : class, IRequestResult
    where TRequest : class, IRequest<TResult>
    {
        var builder = new EndpointBuilder<TRequest, TResult>(_defaultAuthorizationBuilder);
        builderWithRouting(builder);
        builderWithExecution(builder);
        builderWithAuthorization?.Invoke(builder);

        return AddEndpointBuilder(builder);
    }

    public EndpointsCollection AddEndpointConditionaly(IEndpoint endpoint, bool condition)
        => condition ? AddEndpoint(endpoint) : this;

    public EndpointBuilder<TCommand, CommandResult> AddEndpointCommandBuilder<TCommand>(
        Action<IEndpointBuilderWithRouting<TCommand, CommandResult>> routingBuilder,
        Action<IEndpointBuilderWithAuthorization>? authorizationBuilder)
        where TCommand : class, ICommand
        => AddEndpointBuilder(
                routingBuilder,
                authorizationBuilder,
                executionBuilder => executionBuilder.WithExecution(new EndpointExecutionContextWithApplicationBinding<CommandResult>()
                {
                    RequestBindingType = EndpointRequestBindingType.FromBody,
                    SuppressTransaction = false
                })
            );

    public EndpointBuilder<TCommand, CommandResult> AddEndpointCommandBuilder<TCommand>(
        Action<IEndpointBuilderWithRouting<TCommand, CommandResult>> routingBuilder)
        where TCommand : class, ICommand
        => AddEndpointCommandBuilder(
                routingBuilder,
                authorizationBuilder => authorizationBuilder.WithAuthorization<TCommand>()
            );

    public EndpointBuilder<TCommand, CommandResult> AddEndpointCommandBuilder<TCommand>(
        Action<IEndpointBuilderWithAuthorization> authorizationBuilder)
        where TCommand : class, ICommand
        => AddEndpointCommandBuilder<TCommand>(
                routingBuilder => routingBuilder.WithRouting(),
                authorizationBuilder
            );

    public EndpointBuilder<TCommand, CommandResult> AddEndpointCommandBuilder<TCommand>()
        where TCommand : class, ICommand
        => AddEndpointCommandBuilder<TCommand>(
                routingBuilder => routingBuilder.WithRouting(),
                null
            );

    public EndpointBuilder<TCommand, CommandResult> AddEndpointCommandBuilderWithDedicatedAuthorization<TCommand>()
        where TCommand : class, ICommand
        => AddEndpointCommandBuilder<TCommand>(
                routingBuilder => routingBuilder.WithRouting(),
                authorizationBuilder => authorizationBuilder.WithAuthorization<TCommand>()
            );

    public EndpointBuilder<TQuery, TQueryResult> AddEndpointQueryBuilder<TQuery, TQueryResult>(
        Action<IEndpointBuilderWithRouting<TQuery, TQueryResult>> routingBuilder,
        Action<IEndpointBuilderWithAuthorization>? authorizationBuilder)
        where TQuery : class, IQuery<TQueryResult>
        where TQueryResult : class, IQueryResult
        => AddEndpointBuilder(
                routingBuilder,
                authorizationBuilder,
                executionBuilder => executionBuilder.WithExecution(new EndpointExecutionContextWithApplicationBinding<TQueryResult>()
                {
                    RequestBindingType = EndpointRequestBindingType.AsParameters,
                    SuppressTransaction = true
                })
            );

    public EndpointBuilder<TQuery, TQueryResult> AddEndpointQueryBuilder<TQuery, TQueryResult>(
        Action<IEndpointBuilderWithAuthorization> authorizationBuilder)
        where TQuery : class, IQuery<TQueryResult>
        where TQueryResult : class, IQueryResult
        => AddEndpointQueryBuilder<TQuery, TQueryResult>(
                routingBuilder => routingBuilder.WithRouting(),
                authorizationBuilder
            );

    public EndpointBuilder<TQuery, TQueryResult> AddEndpointQueryBuilder<TQuery, TQueryResult>(
        Action<IEndpointBuilderWithRouting<TQuery, TQueryResult>> routingBuilder)
        where TQuery : class, IQuery<TQueryResult>
        where TQueryResult : class, IQueryResult
        => AddEndpointQueryBuilder(
                routingBuilder,
                authorizationBuilder => authorizationBuilder.WithAuthorization<TQuery>()
            );

    public EndpointBuilder<TQuery, TQueryResult> AddEndpointQueryBuilder<TQuery, TQueryResult>()
        where TQuery : class, IQuery<TQueryResult>
        where TQueryResult : class, IQueryResult
        => AddEndpointQueryBuilder<TQuery, TQueryResult>(
                routingBuilder => routingBuilder.WithRouting(),
                null
            );

    public EndpointBuilder<TQuery, TQueryResult> AddEndpointQueryBuilderWithDedicatedAuthorization<TQuery, TQueryResult>()
        where TQuery : class, IQuery<TQueryResult>
        where TQueryResult : class, IQueryResult
        => AddEndpointQueryBuilder<TQuery, TQueryResult>(
                routingBuilder => routingBuilder.WithRouting(),
                authorizationBuilder => authorizationBuilder.WithAuthorization<TQuery>()
            );
}