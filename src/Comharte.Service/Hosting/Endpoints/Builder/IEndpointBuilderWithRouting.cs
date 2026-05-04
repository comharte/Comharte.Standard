namespace Comharte.Service.Hosting.Endpoints.Builder;

public interface IEndpointBuilderWithRouting<TApplicationRequest, TApplicationResult>
    where TApplicationRequest : class, IRequest<TApplicationResult>
    where TApplicationResult : class, IRequestResult
{
    EndpointBuilder<TApplicationRequest, TApplicationResult> WithRouting(IEnumerable<string>? additionalMethods = null);
}