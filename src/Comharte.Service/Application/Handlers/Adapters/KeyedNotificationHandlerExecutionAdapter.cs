namespace Comharte.Service.Application.Handlers.Adapters;

internal interface IKeyedNotificationHandlerExecutionAdapter
{
    public void Initialize(string notificationPayload);

    public Task Validate();

    public Task<NotificationResult> Execute();
}

internal class KeyedNotificationHandlerExecutionAdapter<TNotification> : IKeyedNotificationHandlerExecutionAdapter
    where TNotification : INotification
{
    private readonly INotificationHandler<TNotification> _handler;

    private readonly IEnumerable<INotificationValidator<TNotification>> _validators;

    private Func<TNotification> _notificationProvider;

    public KeyedNotificationHandlerExecutionAdapter(INotificationHandler<TNotification> handler,
        IEnumerable<INotificationValidator<TNotification>> validators)
    {
        _notificationProvider = () => throw new InternalServiceCriticalException("Keyed notificaiton handler uninitialized.");
        _handler = handler;
        _validators = validators;
    }

    public async Task<NotificationResult> Execute()
    {
        await _handler.Handle(_notificationProvider());
        return NotificationResult.Success;
    }

    public void Initialize(string notificationPayload)
    {
        var notification = JsonSerializer.Deserialize<TNotification>(notificationPayload)
            ?? throw new InvalidRequestException($"Could not deserialize notification for {typeof(TNotification).Name}");

        _notificationProvider = () => notification;
    }

    public async Task Validate()
    {
        await Task.WhenAll(_validators.Select(v => v.Validate(_notificationProvider())));
    }
}

internal class KeyedNotificationHandlerExecutionAdapter : IApplicationExecution<NotificationResult>
{
    private readonly IKeyedNotificationHandlerExecutionAdapter _adapter;

    public KeyedNotificationHandlerExecutionAdapter(IServiceProvider serviceProvider, string key, string notificationPayload)
    {
        _adapter = serviceProvider.GetRequiredKeyedService<IKeyedNotificationHandlerExecutionAdapter>(key);
        _adapter.Initialize(notificationPayload);
    }

    public async Task<NotificationResult> Execute()
        => await _adapter.Execute();

    public async Task Validate()
        => await _adapter.Validate();
}