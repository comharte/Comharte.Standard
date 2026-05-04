namespace Comharte.Service.Application.Handlers;

public interface IRequestValidator<in TRequest>
    where TRequest : IRequest
{
    public Task Validate(TRequest request);
}