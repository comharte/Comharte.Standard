namespace Comharte.Service.Application;

public interface IApplication
{
    public Task<TResult> Execute<TRequest, TResult>(TRequest request, ApplicationExecutionContext context)
        where TResult : IRequestResult
        where TRequest : IRequest<TResult>;

    public Task Execute<TNotification>(TNotification notification, ApplicationExecutionContext context)
        where TNotification : INotification;

    public Task Execute(string notificationKey, string notification, ApplicationExecutionContext context);
}

public interface IApplicationDisposable : IApplication, IDisposable;

public record ApplicationExecutionContext
{
    public bool SuppressTransaction { get; init; }
}