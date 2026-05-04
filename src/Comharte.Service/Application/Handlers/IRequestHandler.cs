namespace Comharte.Service.Application.Handlers;

public interface IRequestHandler<in TRequest, TResponse>
    where TRequest : IRequest<TResponse>
    where TResponse : IRequestResult
{
    public Task<TResponse> Handle(TRequest request);
}
