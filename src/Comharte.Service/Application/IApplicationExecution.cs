namespace Comharte.Service.Application;

public interface IApplicationExecution<TResult>
{
    public Task Validate();

    public Task<TResult> Execute();
}