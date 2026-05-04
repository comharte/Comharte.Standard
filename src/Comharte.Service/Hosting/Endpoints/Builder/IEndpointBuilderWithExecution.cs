namespace Comharte.Service.Hosting.Endpoints.Builder;

public interface IEndpointBuilderWithExecution<TApplicationRequest, TApplicationResult>
    where TApplicationRequest : class, IRequest<TApplicationResult>
    where TApplicationResult : class, IRequestResult
{
    EndpointBuilder<TApplicationRequest, TApplicationResult> WithExecution(EndpointExecutionContextWithApplicationBinding<TApplicationResult> context);

    EndpointBuilder<TApplicationRequest, TApplicationResult> WithExecution<TEndpointRequest>(EndpointExecutionContextWithEndpointBinding<TEndpointRequest, TApplicationRequest, TApplicationResult> context) where TEndpointRequest : class;
}