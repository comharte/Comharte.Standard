namespace Comharte.Service.Hosting.Endpoints.Execution;

public interface IApplicationRequestFactory<TEndpointRequest, TApplicationRequest>
{
    TApplicationRequest CreateRequest(TEndpointRequest endpointRequest);
}

public class ApplicationRequestFactory<TEndpointRequest, TApplicationRequest>
    : IApplicationRequestFactory<TEndpointRequest, TApplicationRequest>
{
    private readonly Func<TEndpointRequest, TApplicationRequest> _factory;

    public ApplicationRequestFactory(Func<TEndpointRequest, TApplicationRequest> factory)
    {
        _factory = factory;
    }

    public TApplicationRequest CreateRequest(TEndpointRequest endpointRequest)
        => _factory(endpointRequest);
}