namespace Comharte.Service.Hosting.Endpoints.Builder;

public interface IEndpointBuilder
{
    public IEndpoint Build();
}

public interface IEndpointBuilder<TApplicationRequest, TApplicationResult>
    : IEndpointBuilder,
    IEndpointBuilderWithExecution<TApplicationRequest, TApplicationResult>,
    IEndpointBuilderWithRouting<TApplicationRequest, TApplicationResult>,
    IEndpointBuilderWithAuthorization
    where TApplicationRequest : class, IRequest<TApplicationResult>
    where TApplicationResult : class, IRequestResult;