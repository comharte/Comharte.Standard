namespace Comharte.Service.Application;

internal class Application : IApplication
{
    private readonly ILogger<Application> _logger;

    private readonly IServiceProvider _serviceProvider;

    private readonly ApplicationOrchestration _orchestration;

    private readonly IApplicationDependencies _dependencies;

    public Application(ILogger<Application> logger,
        IServiceProvider serviceProvider,
        ApplicationOrchestration orchestration,
        IApplicationDependencies dependencies)
    {
        _logger = logger;
        _serviceProvider = serviceProvider;
        _orchestration = orchestration;
        _dependencies = dependencies;
    }

    public async Task<TResult> Execute<TRequest, TResult>(TRequest request, ApplicationExecutionContext context)
        where TRequest : IRequest<TResult>
        where TResult : IRequestResult
    {
        return await PipelineExecution(new RequestHandlerExecutionAdapter<TRequest, TResult>(_serviceProvider, request), context);
    }

    public async Task Execute<TNotification>(TNotification notification, ApplicationExecutionContext context) where TNotification : INotification
    {
        await PipelineExecution(new TypedNotificationHandlerExecutionAdapter<TNotification>(_serviceProvider, notification), context);
    }

    public async Task Execute(string notificationKey, string notification, ApplicationExecutionContext context)
    {
        await PipelineExecution(new KeyedNotificationHandlerExecutionAdapter(_serviceProvider, notificationKey, notification), context);
    }

    public async Task<TResult> PipelineExecution<TResult>(IApplicationExecution<TResult> execution, ApplicationExecutionContext context)
    {
        try
        {
            _dependencies.Validate();

            if (_orchestration.Idempotency.Check<TResult>(out var result))
            {
                return result;
            }

            await execution.Validate();

            await _orchestration.Transaction.InitializeTransaction(context.SuppressTransaction);

            result = await execution.Execute();

            _orchestration.DomainCallback.OnTransactionCommit();

            _orchestration.Messaging.SaveEvents(true);

            await _orchestration.Transaction.CompleteTransaction();

            _orchestration.Idempotency.Save(result);

            await _orchestration.Messaging.PublishEvents();

            return result;
        }
        catch (ServiceException)
        {
            await _orchestration.Transaction.CompleteTransaction();
            throw;
        }
        catch (Exception ex)
        {
            await _orchestration.Transaction.CompleteTransaction(ex);
            _logger.LogError(ex, InternalServiceException.GENERIC_MESSAGE);
            throw new InternalServiceException();
        }
    }
}