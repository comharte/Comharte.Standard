namespace Comharte.Service.Hosting.Endpoints.Execution;

public record EndpointExecutionContext<TApplicationResult>
{
    public required bool SuppressTransaction { get; init; }

    public IEndpointResponseFactory<TApplicationResult>? ResponseFactory { get; init; }
}

public record EndpointExecutionContextWithApplicationBinding<TApplicationResult>
    : EndpointExecutionContext<TApplicationResult>
    where TApplicationResult : class, IRequestResult
{
    public required EndpointRequestBindingType RequestBindingType { get; init; }
}

public record EndpointExecutionContextWithEndpointBinding<TEndpointRequest, TApplicationRequest, TApplicationResult> : EndpointExecutionContext<TApplicationResult>
    where TApplicationResult : class, IRequestResult
    where TEndpointRequest : class
{
    public EndpointExecutionContextWithEndpointBinding()
    { }

    public EndpointExecutionContextWithEndpointBinding(Func<TEndpointRequest, TApplicationRequest> applicationRequestFactory)
    {
        ApplicationRequestFactory = new ApplicationRequestFactory<TEndpointRequest, TApplicationRequest>(applicationRequestFactory);
    }

    public required IApplicationRequestFactory<TEndpointRequest, TApplicationRequest> ApplicationRequestFactory { get; init; }
}