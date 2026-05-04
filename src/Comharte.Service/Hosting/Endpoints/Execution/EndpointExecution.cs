namespace Comharte.Service.Hosting.Endpoints.Execution;

internal abstract partial class EndpointExecutionBase<TApplicationRequest, TApplicationResult> : IEndpointExecution
    where TApplicationResult : class, IRequestResult
    where TApplicationRequest : class, IRequest<TApplicationResult>
{
    private sealed class DefaultResponseFactory : IEndpointResponseFactory<TApplicationResult>
    {
        public static readonly DefaultResponseFactory Instance = new();

        public IResult CreateResponse(TApplicationResult result)
            => Results.Ok(result);
    }

    private readonly bool _suppressTransaction;

    private readonly IEndpointResponseFactory<TApplicationResult> _responseFactory;

    protected EndpointExecutionBase(EndpointExecutionContext<TApplicationResult> context)
    {
        _suppressTransaction = context.SuppressTransaction;
        _responseFactory = context.ResponseFactory ?? DefaultResponseFactory.Instance;
    }

    public abstract Delegate Handler { get; }

    protected async Task<IResult> Execute(TApplicationRequest request, EndpointExecutionServices services)
    {
        var applicationExecutionResult = await services.Application.Execute<TApplicationRequest, TApplicationResult>(request, new ApplicationExecutionContext()
        {
            SuppressTransaction = _suppressTransaction,
        });

        return _responseFactory.CreateResponse(applicationExecutionResult);
    }
}

internal class EndpointExecution<TApplicationRequest, TApplicationResult> : EndpointExecutionBase<TApplicationRequest, TApplicationResult>
    where TApplicationResult : class, IRequestResult
    where TApplicationRequest : class, IRequest<TApplicationResult>

{
    private readonly Delegate _executionDelegate;

    public EndpointExecution(EndpointExecutionContextWithApplicationBinding<TApplicationResult> context)
        : base(context)
    {
        _executionDelegate = context.RequestBindingType switch
        {
            EndpointRequestBindingType.FromBody => ExecuteFromBody,
            EndpointRequestBindingType.AsParameters => ExecuteAsParameters,
            EndpointRequestBindingType.Custom => ExecuteCustom,
            _ => throw new InternalServiceCriticalException($"Unsupported request binding type: {context.RequestBindingType}")
        };
    }

    public override Delegate Handler => _executionDelegate;

    private async Task<IResult> ExecuteFromBody([FromBody] TApplicationRequest request, EndpointExecutionServices services)
        => await Execute(request, services);

    private async Task<IResult> ExecuteAsParameters([AsParameters] TApplicationRequest request, EndpointExecutionServices services)
        => await Execute(request, services);

    private async Task<IResult> ExecuteCustom(TApplicationRequest request, EndpointExecutionServices services)
        => await Execute(request, services);
}

internal class EndpointExecution<TEndpointRequest, TApplicationRequest, TApplicationResult> : EndpointExecutionBase<TApplicationRequest, TApplicationResult>
    where TEndpointRequest : class
    where TApplicationResult : class, IRequestResult
    where TApplicationRequest : class, IRequest<TApplicationResult>

{
    private readonly Delegate _executionDelegate;

    private readonly IApplicationRequestFactory<TEndpointRequest, TApplicationRequest> _applicationRequestFactory;

    public EndpointExecution(EndpointExecutionContextWithEndpointBinding<TEndpointRequest, TApplicationRequest, TApplicationResult> context)
        : base(context)
    {
        _applicationRequestFactory = context.ApplicationRequestFactory;
        _executionDelegate = ExecuteCustom;
    }

    public override Delegate Handler => _executionDelegate;

    private async Task<IResult> ExecuteCustom(TEndpointRequest request, EndpointExecutionServices services)
        => await Execute(_applicationRequestFactory.CreateRequest(request), services);
}