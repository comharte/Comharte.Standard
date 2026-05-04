namespace Comharte.Service.Hosting.Endpoints.Execution;

public interface IEndpointResponseFactory<T>
{
    IResult CreateResponse(T result);
}