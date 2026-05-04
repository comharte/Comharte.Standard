namespace Comharte.Service.Application.Handlers.Adapters;

internal class TypedNotificationHandlerExecutionAdapter<TNotification> : IApplicationExecution<NotificationResult>
    where TNotification : INotification
{
    private readonly IServiceProvider _serviceProvider;

    private readonly TNotification _notification;

    public TypedNotificationHandlerExecutionAdapter(IServiceProvider serviceProvider, TNotification notification)
    {
        _serviceProvider = serviceProvider;
        _notification = notification;
    }

    public async Task<NotificationResult> Execute()
    {
        var handler = _serviceProvider.GetRequiredService<INotificationHandler<TNotification>>();
        await handler.Handle(_notification);
        return NotificationResult.Success;
    }

    public async Task Validate()
    {
        var validators = _serviceProvider.GetServices<INotificationValidator<TNotification>>();
        await Task.WhenAll(validators.Select(v => v.Validate(_notification)));
    }
}