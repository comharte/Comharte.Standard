namespace Comharte.Utils.Azure.ServiceBus.Processor;

internal class AzureServiceBusProcessorErrorHandler : IAzureServiceBusProcessorErrorHandler
{
    private sealed class SuspensionTask
    {
        private const string SUSPENSION_TASK_KEY_PREFIX = "AzureServiceBusProcessorErrorHandler_Suspend";

        private readonly AzureServiceBusProcessor _processor;

        private readonly TimeSpan _supensionTime;

        private readonly string _suspensionTaskKey;

        private readonly ILogger _logger;

        public SuspensionTask(AzureServiceBusProcessor processor, TimeSpan supensionTime, ILogger logger)
        {
            _processor = processor;
            _supensionTime = supensionTime;
            _logger = logger;

            _suspensionTaskKey = $"{SUSPENSION_TASK_KEY_PREFIX}:{processor.GetHashCode()}";
        }

        public string SuspensionTaskKey => _suspensionTaskKey;

        public async Task Suspend(CancellationToken cancellation)
        {
            _logger.LogWarning("{Processor} processor: suspending processing for {suspensionTime} seconds.", _processor.Identifier, _supensionTime.TotalSeconds);
            await _processor.StopProcessingAsync(cancellation);

            _logger.LogWarning("{Processor} processor: suspended.", _processor.Identifier);
            await Task.Delay(_supensionTime, cancellation);

            _logger.LogWarning("{Processor} processor: resuming processing.", _processor.Identifier);
            await _processor.StartProcessingAsync(cancellation);

            _logger.LogWarning("{Processor} processor: resumed.", _processor.Identifier);
        }
    }

    private static readonly ServiceBusFailureReason[] _criticalServiceBusFailureReason =
    [
        ServiceBusFailureReason.MessagingEntityNotFound,
        ServiceBusFailureReason.MessagingEntityDisabled,
        ServiceBusFailureReason.ServiceCommunicationProblem
    ];

    private readonly ILogger<AzureServiceBusProcessorErrorHandler> _logger;

    private readonly ITaskHandlerFactory _taskHandlerFactory;

    public AzureServiceBusProcessorErrorHandler(ILogger<AzureServiceBusProcessorErrorHandler> logger, ITaskHandlerFactory taskHandlerFactory)
    {
        _logger = logger;
        _taskHandlerFactory = taskHandlerFactory;
    }

    public async Task Handle(AzureServiceBusProcessor processor, ProcessErrorEventArgs error)
    {
        if (IsExceptionCritical(error.Exception))
        {
            _logger.LogCritical(error.Exception, "Azure Service Bus Processor critical exception");

            SuspendProcessor(processor);
        }
        else
        {
            _logger.LogError(error.Exception, "Azure Service Bus Processor exception");
        }
    }

    private void SuspendProcessor(AzureServiceBusProcessor processor)
    {
        var suspensionTask = new SuspensionTask(processor, TimeSpan.FromMinutes(3), _logger);

        _taskHandlerFactory.CreateFireAndForgetIfNotExists(suspensionTask.Suspend, options =>
        {
            options.UniqueIdentifier = suspensionTask.SuspensionTaskKey;
            options.StartImmediately = true;
        });
    }

    public static bool IsExceptionCritical(Exception ex)
        => ex is TimeoutException
            || ex is WebSocketException
            || ex is UnauthorizedAccessException
            || (ex is ServiceBusException sbe && _criticalServiceBusFailureReason.Contains(sbe.Reason));
}